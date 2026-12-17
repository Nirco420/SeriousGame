using System.Collections;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class AnimateCharacter : MonoBehaviour
{
    [SerializeField] private RectTransform characterPanelEuphemia;
    [SerializeField] private RectTransform characterPanelGeneral;
    //[SerializeField] private GameObject speechBubble;
    [SerializeField] private float moveDuration;

    private string right = "right";
    private string left = "left";

    public void Start()
    {
        StartCoroutine(TestCharacterAnimation());
    }

    public void StartFadeIn(RectTransform character, string direction)
    {
        StartCoroutine(SlideIn(character, direction));
    }

    public void StartFadeOut(RectTransform character, string direction)
    {
        StartCoroutine(SlideOut(character, direction));
    }

    private IEnumerator SlideIn(RectTransform character, string direction)
    {
        //speechBubble.SetActive(false);

        Canvas.ForceUpdateCanvases();
        Vector2 targetPos = character.anchoredPosition;
        RectTransform parent = (RectTransform)character.parent;

        Vector2 startPos = Vector2.zero;

        if (direction == "left")
        {
            
            float distance = parent.rect.width + character.rect.width;
            startPos = targetPos - new Vector2(distance, 0f);
            character.anchoredPosition = startPos;
        }
        else if (direction == "right")
        {
            
            float distance = parent.rect.width + character.rect.width;
            startPos = targetPos + new Vector2(distance, 0f);
            character.anchoredPosition = startPos;
        }

        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            character.anchoredPosition = Vector2.Lerp(startPos, targetPos, elapsedTime / moveDuration);
            yield return null;  
        }

        character.anchoredPosition = targetPos;
        yield return new WaitForSeconds(0.5f);
        //Hier noch Sprechblase einfügen
    }

    private IEnumerator SlideOut(RectTransform character, string direction)
    {
        //speechBubble.SetActive(false);

        Canvas.ForceUpdateCanvases();
        Vector2 startPos = character.anchoredPosition;
        RectTransform parent = (RectTransform)character.parent;

        Vector2 targetPos = Vector2.zero;

        if (direction == "left")
        {
            float distance = parent.rect.width + character.rect.width;
            targetPos = startPos - new Vector2(distance, 0f);
            character.anchoredPosition = targetPos;
        }
        else if (direction == "right")
        {
            float distance = parent.rect.width + character.rect.width;
            targetPos = startPos + new Vector2(distance, 0f);
            character.anchoredPosition = targetPos;
        }

        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            character.anchoredPosition = Vector2.Lerp(startPos, targetPos, elapsedTime / moveDuration);
            yield return null;
        }

        character.anchoredPosition = targetPos;
        characterPanelEuphemia.gameObject.SetActive(false);
        characterPanelGeneral.gameObject.SetActive(false);
        yield return null;
    }

    public IEnumerator TestCharacterAnimation()
    {
        characterPanelEuphemia.gameObject.SetActive(true);
        StartFadeIn(characterPanelEuphemia, "left");

        yield return new WaitForSeconds(2f);

        StartFadeOut(characterPanelEuphemia, "left");

        yield return new WaitForSeconds(5f);

        characterPanelGeneral.gameObject.SetActive(true);
        StartFadeIn(characterPanelGeneral, "right");

        yield return new WaitForSeconds(2f);

        StartFadeOut(characterPanelGeneral, "right");
        
    }
}
