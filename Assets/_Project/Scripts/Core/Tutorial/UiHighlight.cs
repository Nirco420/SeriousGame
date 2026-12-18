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
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "right":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, -90f)), currentUIElement);
                        highlightingArrow.DOAnchorPosX(highlightingArrow.anchoredPosition.x + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "up":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 0f)), currentUIElement);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y + range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;

                    case "down":
                        highlightingArrow = Instantiate(highlightingArrowPrefab, currentUIElement.position, Quaternion.Euler(new Vector3(0f, 0f, 180f)), currentUIElement);
                        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y - range, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                        break;
                }

                highlightCanvas.overrideSorting = true;
                highlightCanvas.sortingOrder = 100;
                break;
            }
        }
    }

    public void RemoveHighlight()
    {
        Destroy(highlightRayCaster);
        Destroy(highlightCanvas);
        currentUIElement = null;
        darkPanel.SetActive(false);

    }
}
