using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UiHighlight : MonoBehaviour
{
    [SerializeField] private GameObject darkPanel;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] private float duration;
    [SerializeField] private float range;
    [SerializeField] private float distance = 5f;

    private class Highlight
    {
        public RectTransform arrow;
        public Canvas canvas;
        public bool canvasAdded;
        public bool oldOverrideSorting;
        public int oldSortingOrder;
        public GraphicRaycaster addedRaycaster;
        public GraphicRaycaster disabledRaycaster;
    }

    private List<Highlight> highlights = new List<Highlight>();

    public void HighlightUI(string highlightTarget, string direction, bool allowClick = true)
    {
        foreach (RectTransform element in parentCanvas.GetComponentsInChildren<RectTransform>(true))
        {
            if (element.name == highlightTarget)
            {
                HighlightUI(element, direction, allowClick);
                return;
            }
        }
    }

    // Bei mehrfach vorhandenen Buttons direkt die Referenz verwenden.
    public void HighlightUI(RectTransform element, string direction, bool allowClick = true, RectTransform arrowTarget = null)
    {
        RectTransform currentUIElement = arrowTarget != null ? arrowTarget : element;
        Highlight highlight = BringToFront(element.gameObject, allowClick);
        darkPanel.SetActive(true);

        switch (direction)
        {
            case "left":
                highlight.arrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 90f)), currentUIElement);
                SetArrowPosition(highlight.arrow, Vector2.left);
                highlight.arrow.DOAnchorPosX(highlight.arrow.anchoredPosition.x - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(highlight.arrow.gameObject);
                break;

            case "right":
                highlight.arrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, -90f)), currentUIElement);
                SetArrowPosition(highlight.arrow, Vector2.right);
                highlight.arrow.DOAnchorPosX(highlight.arrow.anchoredPosition.x + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(highlight.arrow.gameObject);
                break;

            case "up":
                highlight.arrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 0f)), currentUIElement);
                SetArrowPosition(highlight.arrow, Vector2.up);
                highlight.arrow.DOAnchorPosY(highlight.arrow.anchoredPosition.y + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(highlight.arrow.gameObject);
                break;

            case "down":
                highlight.arrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 180f)), currentUIElement);
                SetArrowPosition(highlight.arrow, Vector2.down);
                highlight.arrow.DOAnchorPosY(highlight.arrow.anchoredPosition.y - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(highlight.arrow.gameObject);
                break;
        }
    }

    // Platzierungsbuttons ohne Pfeil und ohne Abdunklung freigeben.
    public void AllowPanel(GameObject panel)
    {
        BringToFront(panel, true);
    }

    private Highlight BringToFront(GameObject element, bool allowClick)
    {
        Highlight highlight = new Highlight();
        highlight.canvas = element.GetComponent<Canvas>();

        if (highlight.canvas == null)
        {
            highlight.canvas = element.AddComponent<Canvas>();
            highlight.canvasAdded = true;
        }
        else
        {
            highlight.oldOverrideSorting = highlight.canvas.overrideSorting;
            highlight.oldSortingOrder = highlight.canvas.sortingOrder;
        }

        GraphicRaycaster raycaster = element.GetComponent<GraphicRaycaster>();
        if (allowClick && raycaster == null)
        {
            highlight.addedRaycaster = element.AddComponent<GraphicRaycaster>();
        }
        else if (!allowClick && raycaster != null && raycaster.enabled)
        {
            highlight.disabledRaycaster = raycaster;
            raycaster.enabled = false;
        }

        highlight.canvas.overrideSorting = true;
        highlight.canvas.sortingOrder = 100;
        highlights.Add(highlight);
        return highlight;
    }

    private void SetArrowPosition(RectTransform highlightingArrow, Vector2 direction)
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
        // Rückwärts aufräumen, falls dasselbe Element mehrfach markiert wurde.
        for (int i = highlights.Count - 1; i >= 0; i--)
        {
            Highlight highlight = highlights[i];

            if (highlight.arrow != null)
            {
                highlight.arrow.DOKill();
                Destroy(highlight.arrow.gameObject);
            }

            if (highlight.addedRaycaster != null)
            {
                highlight.addedRaycaster.enabled = false;
                Destroy(highlight.addedRaycaster);
            }

            if (highlight.disabledRaycaster != null)
            {
                highlight.disabledRaycaster.enabled = true;
            }

            if (highlight.canvasAdded)
            {
                Destroy(highlight.canvas);
            }
            else if (highlight.canvas != null)
            {
                highlight.canvas.overrideSorting = highlight.oldOverrideSorting;
                highlight.canvas.sortingOrder = highlight.oldSortingOrder;
            }
        }

        highlights.Clear();
        darkPanel.SetActive(false);
    }
}
