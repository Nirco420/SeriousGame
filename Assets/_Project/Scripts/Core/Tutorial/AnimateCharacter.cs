using System.Collections;
using UnityEngine;

public class AnimateCharacter : MonoBehaviour
{
    [SerializeField] private float moveDuration = 1f;

    public Coroutine StartFadeIn(RectTransform character, string direction)
    {
        return StartCoroutine(Slide(character, direction, true));
    }

    public Coroutine StartFadeOut(RectTransform character, string direction)
    {
        return StartCoroutine(Slide(character, direction, false));
    }

    private IEnumerator Slide(RectTransform character, string direction, bool entering)
    {
        character.gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();

        Vector2 home = character.anchoredPosition;
        RectTransform parent = (RectTransform)character.parent;
        Vector2 side = direction == "left" ? Vector2.left : Vector2.right;
        Vector2 outside = home + side * (parent.rect.width + character.rect.width) * 0.5f;
        Vector2 start = entering ? outside : home;
        Vector2 end = entering ? home : outside;

        for (float elapsed = 0f; elapsed < moveDuration; elapsed += Time.unscaledDeltaTime)
        {
            character.anchoredPosition = Vector2.Lerp(start, end, elapsed / moveDuration);
            yield return null;
        }

        if (!entering) character.gameObject.SetActive(false);
        character.anchoredPosition = home;
    }
}
