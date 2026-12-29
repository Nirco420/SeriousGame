using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class WorldHighlight : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] private float duration;
    [SerializeField] private float range;

    private List<RectTransform> highlightingArrows = new List<RectTransform>();

    public void HighlightingWorldObject(Vector3 arrowPosition)
    {
        // Die Weltposition des leeren GameObjects auf den Bildschirm übertragen.
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(arrowPosition);

        if (screenPosition.z <= 0f)
        {
            return;
        }

        RectTransform highlightingArrow = Instantiate(highlightingArrowPrefab, parentCanvas);
        highlightingArrows.Add(highlightingArrow);

        highlightingArrow.anchorMin = new Vector2(0.5f, 0.5f);
        highlightingArrow.anchorMax = highlightingArrow.anchorMin;
        highlightingArrow.pivot = new Vector2(0.5f, 0.095f);
        highlightingArrow.sizeDelta = new Vector2(164f, 150f);
        highlightingArrow.position = new Vector3(screenPosition.x, screenPosition.y, 0f);

        float targetY = highlightingArrow.anchoredPosition.y + range;
        highlightingArrow.DOAnchorPosY(targetY, duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(highlightingArrow.gameObject);
    }

    public void RemoveHighlight()
    {
        foreach (RectTransform arrow in highlightingArrows)
        {
            if (arrow != null)
            {
                arrow.DOKill();
                Destroy(arrow.gameObject);
            }
        }

        highlightingArrows.Clear();
    }
}
