using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class UiHighlight : MonoBehaviour
{
    [SerializeField] private GameObject darkPanel;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] float duration;
    [SerializeField] private float range;
    [SerializeField] private float distance = 5f;
    [SerializeField] private RectTransform swipeLeft;
    [SerializeField] private RectTransform swipeRight;

    private RectTransform currentUIElement;
    private Canvas highlightCanvas;
    private GraphicRaycaster highlightRayCaster;
    private RectTransform highlightingArrow;

    private RectTransform[] uiElements;
    private List <GameObject> arrows = new List<GameObject>();
    private List<Component> components = new List<Component>();

    public void HighlightUI(string highlightTarget, string direction)
    {
        uiElements = parentCanvas.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform element in uiElements)
        {
            if (element.gameObject.name == highlightTarget)
            {
                darkPanel.SetActive(true);
                currentUIElement = element;

                if(currentUIElement.GetComponent<Canvas>() == null)
                {
                    highlightCanvas = currentUIElement.gameObject.AddComponent<Canvas>();
                    components.Add(highlightCanvas);

                    if(currentUIElement.GetComponent<GraphicRaycaster>() == null)
                    {
                        highlightRayCaster = currentUIElement.gameObject.AddComponent<GraphicRaycaster>();
                        components.Add(highlightRayCaster);
                    }
                }

                switch (direction)
                {
                    case "left":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 90f)), currentUIElement);
                        SetArrowPosition(Vector2.left);
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        arrows.Add(highlightingArrow.gameObject);
                        break;

                    case "right":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, -90f)), currentUIElement);
                        SetArrowPosition(Vector2.right);
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        arrows.Add(highlightingArrow.gameObject);
                        break;

                    case "up":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 0f)), currentUIElement);
                        SetArrowPosition(Vector2.up);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        arrows.Add(highlightingArrow.gameObject);
                        break;

                    case "down":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 180f)), currentUIElement);
                        SetArrowPosition(Vector2.down);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        arrows.Add(highlightingArrow.gameObject);
                        break;
                }

                highlightCanvas.overrideSorting = true;
                highlightCanvas.sortingOrder = 100;
                break;
            }
        }
    }

    private void SetArrowPosition(Vector2 direction)
    {
        Vector2 anchor = new Vector2(0.5f, 0.5f) + direction * 0.5f;

        highlightingArrow.anchorMin = anchor;
        highlightingArrow.anchorMax = anchor;

        highlightingArrow.pivot = new Vector2(0.5f, 0.095f);
        highlightingArrow.sizeDelta = new Vector2(164f, 150f);

        highlightingArrow.anchoredPosition = direction * distance;
    }

    public void RemoveHighlight()
    {
        for (int i = components.Count - 1; i >= 0; i--)
        {
            Destroy(components[i]);
        }
        components.Clear();

        if (highlightingArrow != null)
        {
            foreach(GameObject arrow in arrows)
            {
                highlightingArrow.DOKill();
                Destroy(arrow);
            }
            arrows.Clear();
        }

        currentUIElement = null;
        darkPanel.SetActive(false);
    }

    public void SwipeAnimate(string direction)
    {
        if (direction == "left")
        {
            swipeLeft.gameObject.SetActive(true);
            swipeLeft.DOAnchorPosX(swipeLeft.anchoredPosition.x - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        }

        else if (direction == "right") 
        {
            swipeRight.gameObject.SetActive(true);
            swipeRight.DOAnchorPosX(swipeLeft.anchoredPosition.x + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        }
    }
}
