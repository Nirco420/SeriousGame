using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine;

public class WorldHighlight : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] private float duration;
    [SerializeField] private float range;

    private readonly List<RectTransform> arrows = new();

    public void HighlightingWorldObject(Transform targetObject)
    {
        HighlightingWorldObject(targetObject.position);
    }

    public void HighlightingWorldObject(Vector3 position)
    {
        RemoveHighlight();
        AddScreenArrow(mainCamera.WorldToScreenPoint(position));
    }

    public void AddHighlight(Transform targetObject)
    {
        AddScreenArrow(mainCamera.WorldToScreenPoint(targetObject.position));
    }

    public void HighlightBuilding(Transform building)
    {
        RemoveHighlight();

        // Die projizierten Ecken aller Modellteile ergeben die Oberkante im Kamerabild.
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        foreach (MeshRenderer mesh in building.GetComponentsInChildren<MeshRenderer>())
        {
            if (!mesh.enabled) continue;

            Bounds bounds = mesh.localBounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3(
                    (i & 1) == 0 ? bounds.min.x : bounds.max.x,
                    (i & 2) == 0 ? bounds.min.y : bounds.max.y,
                    (i & 4) == 0 ? bounds.min.z : bounds.max.z);
                Vector2 point = mainCamera.WorldToScreenPoint(mesh.transform.TransformPoint(corner));
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
        }

        if (float.IsPositiveInfinity(min.x))
        {
            AddHighlight(building);
            return;
        }

        AddScreenArrow(new Vector2((min.x + max.x) * 0.5f, max.y));
    }

    private void AddScreenArrow(Vector2 pos)
    {
        RectTransform highlightingArrow = Instantiate(highlightingArrowPrefab, parentCanvas);
        arrows.Add(highlightingArrow);
        foreach (Graphic graphic in highlightingArrow.GetComponentsInChildren<Graphic>())
            graphic.raycastTarget = false;

        highlightingArrow.anchorMin = new Vector2(0.5f, 0.5f);
        highlightingArrow.anchorMax = new Vector2(0.5f, 0.5f);
        highlightingArrow.pivot = new Vector2(0.5f, 0.095f);
        highlightingArrow.sizeDelta = new Vector2(164f, 150f);


        highlightingArrow.position = new Vector3(pos.x, pos.y, 0f);

        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y + range, duration).SetLink(highlightingArrow.gameObject).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    public void RemoveHighlight()
    {
        foreach (RectTransform arrow in arrows)
        {
            if (!arrow) continue;
            arrow.DOKill();
            Destroy(arrow.gameObject);
        }
        arrows.Clear();
    }
}
