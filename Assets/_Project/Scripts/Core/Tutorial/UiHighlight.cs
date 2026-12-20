using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UiHighlight : MonoBehaviour
{
    [SerializeField] private GameObject darkPanel;
    [SerializeField] private RectTransform parentCanvas;
    [SerializeField] private RectTransform highlightingArrowPrefab;
    [SerializeField] float duration;
    [SerializeField] private float range;
    [SerializeField] private float distance = 5f;

    private RectTransform currentUIElement;
    private Canvas highlightCanvas;
    private GraphicRaycaster highlightRayCaster;
    private RectTransform highlightingArrow;

    private RectTransform[] uiElements;


    public void Start()
    {
        HighlightUI("EndRoundButton", "up");
    }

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

                    if(currentUIElement.GetComponent<GraphicRaycaster>() == null)
                    {
                        highlightRayCaster = currentUIElement.gameObject.AddComponent<GraphicRaycaster>();
                    }
                }

                switch (direction)
                {
                    case "left":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 90f)), currentUIElement);
                        SetArrowPosition(Vector2.left);
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "right":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, -90f)), currentUIElement);
                        SetArrowPosition(Vector2.right);
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "up":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 0f)), currentUIElement);
                        SetArrowPosition(Vector2.up);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "down":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 180f)), currentUIElement);
                        SetArrowPosition(Vector2.down);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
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
        Destroy(highlightRayCaster);
        Destroy(highlightCanvas);
        currentUIElement = null;
        darkPanel.SetActive(false);

    }
}
