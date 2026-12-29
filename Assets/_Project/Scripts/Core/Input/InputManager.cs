using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;



public class InputManager : MonoBehaviour
{
    public event Action<Vector2> OnFingerMoved;
    public event Action<Vector2> OnFingerBegan;
    public event Action<Vector2> OnFingerEnded;
    public event Action<int> OnSwipe;
    public event Action<Vector2> OnTap;

    public bool GameplayInputBlocked { get; set; }
    public bool AllowBuilding { get; set; }
    public int TutorialSwipeDirection { get; set; }

    [SerializeField] private float swipeRange = 120f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameplayInputBlocked && !AllowBuilding && TutorialSwipeDirection == 0) return;

        foreach (var touch in Touch.activeTouches)
        {
            if (TutorialSwipeDirection != 0)
            {
                Vector2 delta = touch.screenPosition - touch.startScreenPosition;
                if (touch.phase == TouchPhase.Ended && delta.x * TutorialSwipeDirection >= swipeRange && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    OnSwipe?.Invoke(TutorialSwipeDirection);
                continue;
            }

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    OnFingerBegan?.Invoke(TrackFingerStartPosition(touch));
                    break;

                case TouchPhase.Moved:
                    OnFingerMoved?.Invoke(TrackFingerPosition(touch));
                    break;

                case TouchPhase.Ended:
                    OnFingerEnded?.Invoke(TrackFingerEndPosition(touch));

                    // Beim Bauen nur die Fingerbewegung weitergeben, keinen Tipp oder Wisch.
                    if (GameplayInputBlocked) break;

                    if (touch.isTap == true && IsPointerOverUI(touch.screenPosition) == false)
                    {
                        OnTap?.Invoke(touch.screenPosition);
                    }

                    Vector2 swipe = touch.screenPosition - touch.startScreenPosition;

                    if(Mathf.Abs(swipe.x) >=  swipeRange && Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                    {
                        OnSwipe?.Invoke(swipe.x > 0 ? 1 : -1);
                    } 
                    break;

                case TouchPhase.Canceled:
                    OnFingerEnded?.Invoke(TrackFingerEndPosition(touch)); 
                    break;
            }
        }
    }

    public Vector2 TrackFingerPosition(Touch touch)
    {
        return touch.screenPosition;
    }

    public Vector2 TrackFingerStartPosition(Touch touch)
    {
        return touch.startScreenPosition;
    }

    public Vector2 TrackFingerEndPosition(Touch touch)
    {
        return touch.screenPosition;
    }

    private bool IsPointerOverUI(Vector2 position)
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = position;

        List<RaycastResult> results = new List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            if (result.module is GraphicRaycaster)
            {
                return true;
            }
        }

        return false;
    }


    public void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }
}
