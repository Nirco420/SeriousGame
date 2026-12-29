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

    private IEnumerator Slide(RectTransform character, string direction, bool fadeIn)
    {
        if (fadeIn)
        {
            character.gameObject.SetActive(true);
        }

        Canvas.ForceUpdateCanvases();

        RectTransform parent = (RectTransform)character.parent;
        float distance = parent.rect.width + character.rect.width;
        Vector2 originalPos = character.anchoredPosition;
        Vector2 outsidePos = originalPos;

        if (direction == "left")
        {
            outsidePos.x -= distance;
        }
        else if (direction == "right")
        {
            outsidePos.x += distance;
        }

        Vector2 startPos = fadeIn ? outsidePos : originalPos;
        Vector2 targetPos = fadeIn ? originalPos : outsidePos;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            character.anchoredPosition = Vector2.Lerp(startPos, targetPos, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        character.anchoredPosition = targetPos;

        if (!fadeIn)
        {
            character.gameObject.SetActive(false);
            // Beim nächsten Einblenden soll die Figur wieder an derselben Stelle stehen.
            character.anchoredPosition = originalPos;
        }
    }
}
