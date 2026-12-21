using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TutorialProcess : MonoBehaviour, IPointerClickHandler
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
    [SerializeField] private TMP_Text speechBubbleEuphText;

    [SerializeField] private GameObject speechBubbleGen;
    [SerializeField] private TMP_Text speechBubbleGenText;


    [SerializeField] private RectTransform euphemia;
    [SerializeField] private RectTransform General;

    [SerializeField] private Canvas parentCanvas;
    [SerializeField] private Button weiterButton;

    [SerializeField] private Button weiterButtonGeneral;
    [SerializeField] private Image inputBlocker;
    [SerializeField] private InputManager inputManager;

    [SerializeField] private DemendManger demendManger;
    [SerializeField] private DemendUI demendUI;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private DemandData firstDemand;
    [SerializeField] private DemandData secondDemand;

    [SerializeField, Min(0)] private float previewSeconds = 3f;

    private bool onDialogueWasPressed;
    private bool introActive;
    [Header("Bauen")]
    [SerializeField] private BuildingUI buildingUI;
    [SerializeField] private BuildingPlacement placement;
    [SerializeField] private SegmentRotation rotation;
    [SerializeField] private Button hammerButton;
    [SerializeField] private Button resourceButton;
    [SerializeField] private Button roadButton;
    [SerializeField] private GameObject placementPanel;
    [SerializeField] private Button confirmButton;

    [SerializeField] private Button endRoundButton;
    [SerializeField] private SegmentStorageUI storageUI;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Button firstCart;
    [SerializeField] private TutorialBuildingArea wheedAreaB;
    [SerializeField] private TransportTargetSelection targetSelection;
    [SerializeField] private Button demandButton;
    [SerializeField] private BarometerManager barometer;
    [SerializeField] private RectTransform barometerTrack;
    private SegmentStorage expectedStorage;
    private TransportTarget expectedTarget;
    private TransportTarget woodcutter;
    private int completedRound;
    private BuildingModel placedBuilding;
    private TransportTarget wheatField;
    private bool menuOpened;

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

    private void Start()
    {
        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        introActive = true;
        inputBlocker.raycastTarget = true;
        inputManager.GameplayInputBlocked = true;
        weiterButton.onClick.AddListener(ContinueDialogue);
        weiterButtonGeneral.onClick.AddListener(ContinueDialogue);

        buildingUI.OnBuildingMenueOpened += MenuOpened;
        placement.OnBuildingPlaced += BuildingPlaced;
        roundManager.OnRoundEnded += RoundEnded;
        storageUI.OnStorageOpened += StorageOpened;

        while (steps != TutorialSteps.TwentySeventhStep)
        {
            yield return RunStep();
            steps++;
        }

        EndIntro();
    }

    private IEnumerator ShowDialogue(GameObject bubble, TMP_Text label)
    {
        onDialogueWasPressed = false;
        label.text = dialogueTexts[(int)steps];
        bubble.SetActive(true);
        yield return new WaitUntil(() => onDialogueWasPressed);
    }

    private IEnumerator RunStep()
    {
        switch (steps)
        {
            case TutorialSteps.FirstStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.SecondStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");

                uiHighlight.HighlightUI("OverviewPanel", "down", 5f);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            case TutorialSteps.ThirdStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.FourthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                break;

            case TutorialSteps.FifthStep:
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");

                yield return ShowDemand(firstDemand);
                break;

            case TutorialSteps.SixthStep:
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");
                break;

            case TutorialSteps.SeventhStep:
                yield return Explain();
                yield return ChooseBuilding(resourceButton, true);
                break;

            case TutorialSteps.EighthStep:
                yield return Explain();
                yield return Build(wheedArea);
                wheatField = placedBuilding.GetComponent<TransportTarget>();
                break;

            case TutorialSteps.NinthStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.TenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");

                yield return ConnectRoad(wheatField);
                uiHighlight.HighlightUI("Wood", "down", 5f);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            case TutorialSteps.EleventhStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.TwelfthStep:
                weiterButton.gameObject.SetActive(false);
                speechBubbleEuphText.text = dialogueTexts[(int)steps];
                uiHighlight.ShowSwipe(1);
                inputManager.TutorialSwipeDirection = 1;
                yield return new WaitUntil(() => rotation.currentSegment.grid == woodArea.Grid && !rotation.isRotating);
                inputManager.TutorialSwipeDirection = 0;
                uiHighlight.RemoveHighlight();
                weiterButton.gameObject.SetActive(true);
                break;

            case TutorialSteps.ThirteenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                yield return ChooseBuilding(resourceButton, true);
                yield return Build(woodArea);
                woodcutter = placedBuilding.GetComponent<TransportTarget>();
                break;

            case TutorialSteps.FourteenthStep:
                yield return Explain();
                yield return ConnectRoad(woodcutter);
                break;

            case TutorialSteps.FifteenthStep:
                yield return Explain();
                yield return AssignCart(woodcutter);
                break;

            case TutorialSteps.SixteenthStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                speechBubbleEuphText.text = dialogueTexts[(int)steps];
                weiterButton.gameObject.SetActive(false);
                speechBubbleEuph.SetActive(true);
                uiHighlight.ShowSwipe(-1);
                inputManager.TutorialSwipeDirection = -1;
                yield return new WaitUntil(() => rotation.currentSegment.grid == wheedArea.Grid && !rotation.isRotating);
                inputManager.TutorialSwipeDirection = 0;
                uiHighlight.RemoveHighlight();
                speechBubbleEuph.SetActive(false);
                weiterButton.gameObject.SetActive(true);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                yield return AssignCart(wheatField);
                break;

            case TutorialSteps.SeventeenthStep:
                yield return Explain();
                yield return PlayRound();
                uiHighlight.HighlightUI("Wheed", "down", 5f);
                uiHighlight.HighlightUI("Wood", "down", 5f);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            case TutorialSteps.EighteenthStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.NineteenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.TwentiethStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                yield return ChooseBuilding(resourceButton, true);
                yield return Build(wheedAreaB);
                break;

            case TutorialSteps.TwentyFirstStep:
                yield return Explain();
                yield return PlayRound();
                break;

            case TutorialSteps.TwentySecondStep:
                yield return Explain();
                yield return ShowDemandOptions(previewAll: true);
                uiHighlight.HighlightUI(barometerTrack, Vector2.down, allowClick: false, arrowTarget: barometer.Indicator);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            case TutorialSteps.TwentyThirdStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            case TutorialSteps.TwentyFourthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                break;

            case TutorialSteps.TwentyFifthStep:
                yield return PlayRound(secondDemand);
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");

                uiHighlight.HighlightUI("Wood", "down", 5f);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            case TutorialSteps.TwentySixthStep:
                yield return Explain();
                yield return ShowDemandOptions(previewAll: false);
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

    public void OnPointerClick(PointerEventData pointer)
    {
        if (expectedTarget)
        {
            targetSelection.HandleTargetTap(pointer.position, expectedTarget);
            return;
        }
        if (!expectedStorage) return;
        Ray ray = mainCamera.ScreenPointToRay(pointer.position);
        if (Physics.Raycast(ray, out var hit) && hit.collider.GetComponentInParent<SegmentStorage>() == expectedStorage)
            storageUI.OpenUI(pointer.position);
    }

    private void StorageOpened(SegmentStorage storage)
    {
        if (storage == expectedStorage) expectedStorage = null;
    }

    private IEnumerator OpenFarm(SegmentStorage storage)
    {
        expectedStorage = storage;
        worldHighlight.HighlightingWorldObject(storage.transform);
        yield return new WaitUntil(() => !expectedStorage);
        worldHighlight.RemoveHighlight();
    }

    private IEnumerator ConnectRoad(TransportTarget target)
    {
        TransportNetwork network = target.ownerSegment.GetComponent<TransportNetwork>();
        while (!network.reachableTargets.Contains(target))
        {
            yield return ChooseBuilding(roadButton, false);
            worldHighlight.HighlightingWorldObject(target.AcessPoint);
            yield return Build(null);
            worldHighlight.RemoveHighlight();
        }
    }

    private IEnumerator AssignCart(TransportTarget target)
    {
        SegmentStorage storage = target.ownerSegment.segmentStorage;
        yield return OpenFarm(storage);
        uiHighlight.HighlightUI((RectTransform)firstCart.transform, Vector2.up);
        yield return new WaitUntil(() => targetSelection.isSelecting);
        uiHighlight.RemoveHighlight();

        expectedTarget = target;
        worldHighlight.HighlightingWorldObject(target.transform);
        yield return new WaitUntil(() => storage.TryGetAssignment(1, out var assignment) && assignment.Target == target);
        expectedTarget = null;
        worldHighlight.RemoveHighlight();
        storageUI.CloseUI();
    }

    private IEnumerator ShowDemand(DemandData demand)
    {
        if (demendManger.HasActiveDemand()) yield break;

        demendManger.TriggerDemand(demand, roundManager.currentRound);
        yield return new WaitForSecondsRealtime(previewSeconds);
        demendUI.ClosePopUp();
    }

    private IEnumerator ShowDemandOptions(bool previewAll)
    {
        uiHighlight.HighlightUI((RectTransform)demandButton.transform, Vector2.left);
        yield return new WaitUntil(() => demendUI.ActiveEntry && demendUI.ActiveEntry.gameObject.activeInHierarchy);
        uiHighlight.RemoveHighlight();

        if (previewAll)
        {
            foreach (Button option in demendUI.ActiveEntry.GetComponentsInChildren<Button>())
                uiHighlight.HighlightUI((RectTransform)option.transform, Vector2.down, allowClick: false);
            yield return new WaitForSecondsRealtime(previewSeconds);
            uiHighlight.RemoveHighlight();

            // Unity entfernt die drei temporaeren Canvas-Komponenten erst am Frame-Ende.
            yield return null;
        }

        Button giveAll = demendUI.ActiveEntry.GiveAllButton;
        uiHighlight.HighlightUI((RectTransform)giveAll.transform, Vector2.down);
        yield return new WaitUntil(() => !demendManger.HasActiveDemand());
        uiHighlight.RemoveHighlight();
        demendUI.CloseDemandOverview();
        yield return new WaitUntil(() => !barometer.IsMoving);
    }

    private void RoundEnded(int round) => completedRound = round;

    private IEnumerator PlayRound(DemandData demand = null)
    {
        int nextRound = roundManager.currentRound + 1;
        uiHighlight.HighlightUI((RectTransform)endRoundButton.transform, Vector2.up);
        yield return new WaitUntil(() => roundManager.currentRound >= nextRound);
        uiHighlight.RemoveHighlight();
        if (demand) yield return ShowDemand(demand);
        yield return new WaitUntil(() => completedRound >= nextRound);
    }

    private IEnumerator Explain()
    {
        yield return animateCharacter.StartFadeIn(euphemia, "left");
        yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
        speechBubbleEuph.SetActive(false);
        yield return animateCharacter.StartFadeOut(euphemia, "left");
    }

    private void MenuOpened() => menuOpened = true;
    private void BuildingPlaced(BuildingModel building) => placedBuilding = building;

    private IEnumerator ChooseBuilding(Button tool, bool showHammer)
    {
        if (showHammer)
        {
            menuOpened = false;
            uiHighlight.HighlightUI((RectTransform)hammerButton.transform, Vector2.up);
            yield return new WaitUntil(() => menuOpened);
            uiHighlight.RemoveHighlight();
        }
        else
        {
            buildingUI.OnBuildingButtonClicked();
        }

        uiHighlight.HighlightUI((RectTransform)tool.transform, Vector2.up);
        yield return new WaitUntil(() => placement.isPlacing);
        uiHighlight.RemoveHighlight();
        buildingUI.BuildingFinished();
    }

    private IEnumerator Build(TutorialBuildingArea area)
    {
        placedBuilding = null;
        if (area) restriction.RestrictBuilding(area);

        while (!placedBuilding)
        {
            uiHighlight.BringToFront((RectTransform)placementPanel.transform);
            inputManager.GameplayInputBlocked = false;
            bool arrowVisible = false;
            while (placement.isPlacing)
            {
                yield return null;
                if (!placement.isPlacing || arrowVisible == confirmButton.interactable) continue;

                arrowVisible = confirmButton.interactable;
                if (arrowVisible) uiHighlight.ShowArrow((RectTransform)confirmButton.transform, Vector2.up);
                else uiHighlight.RemoveArrow();
            }
            inputManager.GameplayInputBlocked = true;
            uiHighlight.RemoveHighlight();

            // Nach Abbruch dasselbe Werkzeug erneut anbieten.
            if (!placedBuilding) yield return ChooseBuilding(area ? resourceButton : roadButton, false);
        }
    }

    private void ContinueDialogue()
    {
        onDialogueWasPressed = true;
    }

    private void EndIntro()
    {
        introActive = false;
        expectedTarget = null;
        expectedStorage = null;
        buildingUI.OnBuildingMenueOpened -= MenuOpened;
        placement.OnBuildingPlaced -= BuildingPlaced;
        roundManager.OnRoundEnded -= RoundEnded;
        storageUI.OnStorageOpened -= StorageOpened;
        inputManager.TutorialSwipeDirection = 0;
        weiterButton.onClick.RemoveListener(ContinueDialogue);
        weiterButtonGeneral.onClick.RemoveListener(ContinueDialogue);
        inputBlocker.raycastTarget = false;
        inputManager.GameplayInputBlocked = false;
    }

    private void OnDisable()
    {
        if (!introActive) return;

        StopAllCoroutines();
        EndIntro();
        uiHighlight.RemoveHighlight();
        worldHighlight.RemoveHighlight();
        restriction.RemoveRestriction();
        weiterButton.gameObject.SetActive(true);
        speechBubbleEuph.SetActive(false);
        speechBubbleGen.SetActive(false);
        euphemia.gameObject.SetActive(false);
        General.gameObject.SetActive(false);
    }
}
