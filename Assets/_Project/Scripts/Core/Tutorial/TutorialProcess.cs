using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialProcess : MonoBehaviour
{
    [SerializeField] List<string> dialogueTexts = new List<string>();

    [SerializeField] private TutorialBuildingRestriction restriction;

    [SerializeField] private TutorialBuildingArea wheedArea;
    [SerializeField] private TutorialBuildingArea woodArea;
    [SerializeField] private TutorialBuildingArea flachsArea;

    [SerializeField] private UiHighlight uiHighlight;
    [SerializeField] private WorldHighlight worldHighlight;
    [SerializeField] private AnimateCharacter animateCharacter;

    [SerializeField] private GameObject speechBubbleEuph;
    [SerializeField] private TextMeshPro speechBubbleEuphText;

    [SerializeField] private GameObject speechBubbleGen;
    [SerializeField] private TextMeshPro speechBubbleGenText;


    [SerializeField] private RectTransform euphemia;
    [SerializeField] private RectTransform General;

    [SerializeField] private Canvas parentCanvas;
    [SerializeField] private Button weiterButton;

    private bool onDialogueWasPressed;

    private TutorialSteps steps;

    private enum TutorialSteps 
    {
        FirstStep,
        SecondStep,
        ThirdStep,
        FourthStep,
        FifthStep,
        SixthStep,
        SeventhStep,
        EighthStep,
        NinthStep,
        TenthStep,
        EleventhStep,
        TwelfthStep,
        ThirteenthStep,
        FourteenthStep,
        FifteenthStep,
        SixteenthStep,
        SeventeenthStep,
        EighteenthStep,
        NineteenthStep,
        TwentiethStep,
        TwentyFirstStep,
        TwentySecondStep,
        TwentyThirdStep,
        TwentyFourthStep,
        TwentyFifthStep,
        TwentySixthStep,
        TwentySeventhStep,
        TwentyEighthStep,
        TwentyNinthStep,
        ThirtiethStep,
        ThirtyFirstStep,
        ThirtySecondStep,
        ThirtyThirdStep,
        ThirtyFourthStep,
        ThirtyFifthStep,
        ThirtySixthStep,
        ThirtySeventhStep,
        ThirtyEighthStep,
        ThirtyNinthStep,
        Finished
    }

    private void OnEnable()
    {
        
    }

    public void Start()
    {
        //StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        switch (steps)
        {
            case TutorialSteps.FirstStep:
                animateCharacter.StartFadeIn(euphemia, "left");
                yield return new WaitForSeconds(1f);

                speechBubbleEuph.SetActive(true);
                speechBubbleEuphText.text = dialogueTexts[0];

                //Tipp event 
                //in n‰chsten Step wechseln

                yield return null;
                break;

            case TutorialSteps.SecondStep:
                speechBubbleEuphText.text = "";
                yield return new WaitForSeconds(1f);
                speechBubbleEuphText.text = dialogueTexts[1];

                //Tipp event

                speechBubbleEuph.SetActive(false);
                animateCharacter.StartFadeOut(euphemia, "left");

                uiHighlight.HighlightUI("OverviewPanel", "down");
                yield return new WaitForSeconds(3f);
                uiHighlight.RemoveHighlight();

                //in n‰chsten Step wechseln

                break;

            case TutorialSteps.ThirdStep:
                animateCharacter.StartFadeIn(euphemia, "left");
                yield return new WaitForSeconds(1f);

                speechBubbleEuph.SetActive(true);
                speechBubbleEuphText.text = dialogueTexts[2];

                //Tipp event

                speechBubbleEuphText.text = "";

                // in n‰chsten Step wechseln

                break;

            case TutorialSteps.FourthStep:
                speechBubbleEuphText.text = dialogueTexts[3];

                //Tipp event

                speechBubbleEuph.SetActive(false);
                animateCharacter.StartFadeOut(euphemia, "left");

                yield return new WaitForSeconds(2f);
                //in n‰chsten Step wechseln

                break;

            case TutorialSteps.FifthStep:
                animateCharacter.StartFadeIn(General, "right");
                speechBubbleGen.SetActive(true);
                speechBubbleGenText.text = dialogueTexts[4];

                //Tipp Event 
                //General FadeOut 
                //Forderung erscheint groﬂ und dann klein unter den Button
                //Ui highlighten
                //Ui highlight wieder entfernen
                
                //Ui Forderungsbutton Highlighten
                //Event wenn dieser geklickt wurde

                //Ui Foderungen Overview Highlighten
                //Highlight wieder entfernen

                // in n‰chsten Step wechseln

                break;

            case TutorialSteps.SixthStep:
                animateCharacter.StartFadeIn(General, "right");
                yield return new WaitForSeconds(1f);

                speechBubbleGen.SetActive(true);
                speechBubbleGenText.text = dialogueTexts[5];

                //Tipp Event
                animateCharacter.StartFadeOut(General, "right");
                //in n‰chsten Step wechseln
                break;

            case TutorialSteps.SeventhStep:
                animateCharacter.StartFadeIn(euphemia, "left");
                speechBubbleEuph.SetActive(true);
                speechBubbleEuphText.text = dialogueTexts[6];

                //Tipp event

                uiHighlight.HighlightUI("Building Buttton", "up");
                uiHighlight.RemoveHighlight();

                yield return new WaitForSeconds(1f);

                uiHighlight.HighlightUI("Building2x2", "up");
                //Auf event von BuildingButton warten
                uiHighlight.RemoveHighlight();

                animateCharacter.StartFadeIn(euphemia, "left");
                speechBubbleEuph.SetActive(true);
                speechBubbleEuphText.text = dialogueTexts[7];

                //Tipp event

                speechBubbleEuph.SetActive(false);
                animateCharacter.StartFadeOut(euphemia, "left");

                restriction.RestrictBuilding(wheedArea);

                //Event das Geb‰ude gebaut wurde
                //Dann in n‰chsten Step wechseln

                break;

            case TutorialSteps.EighthStep:
                animateCharacter.StartFadeIn(euphemia, "left");
                speechBubbleEuph.SetActive(true);
                speechBubbleEuphText.text = dialogueTexts[8];

                //Tipp event 

                speechBubbleEuphText.text = dialogueTexts[9];

                uiHighlight.HighlightUI("Building Buttton", "up");
                //Auf event von BuildingButton warten
                uiHighlight.RemoveHighlight();

                

                uiHighlight.HighlightUI("Building1x1", "up");
                //Auf event von WegButton warten
                uiHighlight.RemoveHighlight();

                //in n‰chsten Step wechseln

                break;

            case TutorialSteps.NinthStep:


                break;

            case TutorialSteps.TenthStep:
                break;

            case TutorialSteps.EleventhStep:
                break;

            case TutorialSteps.TwelfthStep:
                break;

            case TutorialSteps.ThirteenthStep:
                break;

            case TutorialSteps.FourteenthStep:
                break;

            case TutorialSteps.FifteenthStep:
                break;

            case TutorialSteps.SixteenthStep:
                break;

            case TutorialSteps.SeventeenthStep:
                break;

            case TutorialSteps.EighteenthStep:
                break;

            case TutorialSteps.NineteenthStep:
                break;

            case TutorialSteps.TwentiethStep:
                break;

            case TutorialSteps.TwentyFirstStep:
                break;

            case TutorialSteps.TwentySecondStep:
                break;

            case TutorialSteps.TwentyThirdStep:
                break;

            case TutorialSteps.TwentyFourthStep:
                break;

            case TutorialSteps.TwentyFifthStep:
                break;

            case TutorialSteps.TwentySixthStep:
                break;

            case TutorialSteps.TwentySeventhStep:
                break;

            case TutorialSteps.TwentyEighthStep:
                break;

            case TutorialSteps.TwentyNinthStep:
                break;

            case TutorialSteps.ThirtyFirstStep:
                break;

            case TutorialSteps.ThirtySecondStep:
                break;

            case TutorialSteps.ThirtyThirdStep:
                break;

            case TutorialSteps.ThirtyFourthStep:
                break;

            case TutorialSteps.ThirtyFifthStep:
                break;

            case TutorialSteps.ThirtySixthStep:
                break;

            case TutorialSteps.ThirtySeventhStep:
                break;

            case TutorialSteps.ThirtyEighthStep:
                break;

            case TutorialSteps.ThirtyNinthStep:
                break;

            case TutorialSteps.Finished:
                break;
        }
    }

    private bool ContinueDialogue()
    {
        onDialogueWasPressed = true;
        return onDialogueWasPressed;
    }

    private void OnDisable()
    {
        
    }
}
