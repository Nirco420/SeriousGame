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

    private RectTransform highlightingArrow;

    public void HighlightingWorldObject(Transform targetObject)
    {
        Vector3 pos = mainCamera.WorldToScreenPoint(targetObject.position);

        RemoveHighlight();
        highlightingArrow = Instantiate(highlightingArrowPrefab, parentCanvas);
        foreach (Graphic graphic in highlightingArrow.GetComponentsInChildren<Graphic>())
            graphic.raycastTarget = false;

        highlightingArrow.anchorMin = new Vector2(0.5f, 0.5f);
        highlightingArrow.anchorMax = new Vector2(0.5f, 0.5f);
        highlightingArrow.pivot = new Vector2(0.5f, 0.095f);
        highlightingArrow.sizeDelta = new Vector2(164f, 150f);


        highlightingArrow.position = new Vector3(pos.x, pos.y, 0f);

        highlightingArrow.DOAnchorPosY(highlightingArrow.anchoredPosition.y + range, duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    public void RemoveHighlight()
    {
        if (!highlightingArrow) return;
        highlightingArrow.DOKill();
        Destroy(highlightingArrow.gameObject);
        highlightingArrow = null;
    }
}
