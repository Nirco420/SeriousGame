using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UiHighlight : MonoBehaviour
{
    [SerializeField] private GameObject darkPanel;
    private int previousDarkPanelIndex = -1;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] float duration;
    [SerializeField] private float range;
    [SerializeField] private float distance = 5f;

    private readonly List<(Canvas canvas, bool added, bool sorted, int order, GraphicRaycaster raycaster)> highlights = new();
    private readonly List<RectTransform> arrows = new();

    public void HighlightUI(string highlightTarget, string direction)
    {
        HighlightUI(highlightTarget, direction, distance);
    }

    public void HighlightUI(string highlightTarget, string direction, float arrowDistance)
    {
        foreach (RectTransform element in parentCanvas.GetComponentsInChildren<RectTransform>(true))
        {
            if (element.name != highlightTarget) continue;

            Vector2 side = direction switch
            {
                "down" => Vector2.down,
                "left" => Vector2.left,
                "right" => Vector2.right,
                _ => Vector2.up
            };
            HighlightUI(element, side, arrowDistance);
            return;
        }
    }

    public void HighlightUI(RectTransform target, Vector2 side, float arrowDistance = 5f, bool allowClick = true, RectTransform arrowTarget = null)
    {
        BringToFront(target, allowClick);
        darkPanel.SetActive(true);
        ShowArrow(arrowTarget ? arrowTarget : target, side, arrowDistance);
    }

    // Das CharactersPanel mit Figur, Sprechblase und Weiter-Button liegt neben der Abdunklung.
    public void ShowDialogueAboveHighlight()
    {
        if (previousDarkPanelIndex != -1) return;
        previousDarkPanelIndex = darkPanel.transform.GetSiblingIndex();
        darkPanel.transform.SetAsFirstSibling();
    }

    // Die Platzierungsbuttons bleiben vor dem Eingabeblocker bedienbar.
    public void BringToFront(RectTransform target, bool allowClick = true)
    {
        Canvas canvas = target.GetComponent<Canvas>();
        bool added = !canvas;
        if (added) canvas = target.gameObject.AddComponent<Canvas>();
        GraphicRaycaster raycaster = !allowClick || target.GetComponent<GraphicRaycaster>()
            ? null : target.gameObject.AddComponent<GraphicRaycaster>();
        highlights.Add((canvas, added, canvas.overrideSorting, canvas.sortingOrder, raycaster));
        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;
    }

    public RectTransform ShowArrow(RectTransform target, Vector2 side, float arrowDistance = 5f)
    {
        RectTransform highlightingArrow = Instantiate(highlightingArrowPrefab, target);
        arrows.Add(highlightingArrow);
        highlightingArrow.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, side));
        foreach (Graphic graphic in highlightingArrow.GetComponentsInChildren<Graphic>())
            graphic.raycastTarget = false;
        SetArrowPosition(highlightingArrow, side, arrowDistance);
        highlightingArrow.DOAnchorPos(highlightingArrow.anchoredPosition + side * range, duration)
            .SetLink(highlightingArrow.gameObject)
            .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        return highlightingArrow;
    }

    public void ShowSwipe(int direction)
    {
        RectTransform highlightingArrow = ShowArrow((RectTransform)transform, Vector2.left * direction);
        highlightingArrow.anchorMin = highlightingArrow.anchorMax = new Vector2(0.5f, 0.4f);
        highlightingArrow.anchoredPosition = new Vector2(-210f * direction, 0);
        highlightingArrow.DOKill();
        highlightingArrow.DOAnchorPosX(90f * direction, 1f).SetLoops(-1).SetEase(Ease.InOutSine);
    }

    private static void SetArrowPosition(RectTransform highlightingArrow, Vector2 direction, float arrowDistance)
    {
        Vector2 anchor = new Vector2(0.5f, 0.5f) + direction * 0.5f;

        highlightingArrow.anchorMin = anchor;
        highlightingArrow.anchorMax = anchor;

        highlightingArrow.pivot = new Vector2(0.5f, 0.095f);
        highlightingArrow.sizeDelta = new Vector2(164f, 150f);

        highlightingArrow.anchoredPosition = direction * arrowDistance;
    }

    public void RemoveArrow()
    {
        foreach (var arrow in arrows)
        {
            if (!arrow) continue;
            arrow.DOKill();
            Destroy(arrow.gameObject);
        }
        arrows.Clear();
    }

    public void RemoveHighlight()
    {
        RemoveArrow();
        foreach (var item in highlights)
        {
            if (item.raycaster) Destroy(item.raycaster);
            if (!item.canvas) continue;
            if (item.added) Destroy(item.canvas);
            else
            {
                item.canvas.overrideSorting = item.sorted;
                item.canvas.sortingOrder = item.order;
            }
        }
        highlights.Clear();
        darkPanel.SetActive(false);
        if (previousDarkPanelIndex != -1)
        {
            darkPanel.transform.SetSiblingIndex(previousDarkPanelIndex);
            previousDarkPanelIndex = -1;
        }
    }
}
