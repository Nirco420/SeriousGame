using System;
using UnityEngine;

public class TransportTargetSelection : MonoBehaviour
{
    public bool isSelecting {  get; private set; }
    private TransportNetwork currentNetwork;

    [SerializeField] private InputManager inputManager;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Collider cityCollider;
    public Vector3 CityTapPosition => cityCollider.bounds.center;

    public event Action<TransportTarget> OnTargetSelected;
    public event Action<SegmentStorage> OnTargetSelectionStarted;

    public int selectionEndFrame { get; private set; } = -1;
    public int selectionStartFrame {  get; private set; } = -1;

    private void OnEnable()
    {
        inputManager.OnTap += HandleTargetTap;
    }

    public bool StartTargetSelection(SegmentStorage storage)
    {
        if(isSelecting == true)
        {
            return false;
        }
        currentNetwork = storage.Segment.GetComponent<TransportNetwork>();

        if(currentNetwork.reachableTargets.Count == 0)
        {
            return false;
        }

        selectionStartFrame = Time.frameCount;
        isSelecting = true;
        SetTargetHighlights(true);
        OnTargetSelectionStarted?.Invoke(storage);

        return true;
    }

    private void SetTargetHighlights(bool active)
    {
        foreach (var target in currentNetwork.reachableTargets)
        {
            BuildingVisuals visuals = target.GetComponent<BuildingVisuals>();
            if (visuals != null)
            {
                visuals.SetHighlighted(active);
            }
        }
    }

    private void HandleTargetTap(Vector2 position) => HandleTargetTap(position, null);

    public void HandleTargetTap(Vector2 position, TransportTarget requiredTarget)
    {
        if (isSelecting == false || selectionStartFrame == Time.frameCount)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
        {
            TransportTarget target = null;

            if(hitInfo.collider == cityCollider)
            {
                target = currentNetwork.CityTarget;
            }
            else
            {
                target = hitInfo.collider.GetComponentInParent<TransportTarget>();
            }

            if (target == null || (requiredTarget && target != requiredTarget))
            {
                return;
            }

            if (currentNetwork.reachableTargets.Contains(target) == true)
            {
                OnTargetSelected?.Invoke(target);
            }
        }
    }

    public void EndTargetSelection()
    {
        SetTargetHighlights(false);

        selectionEndFrame = Time.frameCount;

        isSelecting = false;
        currentNetwork = null;
    }

    private void OnDisable()
    {
        inputManager.OnTap -= HandleTargetTap;
    }
}
