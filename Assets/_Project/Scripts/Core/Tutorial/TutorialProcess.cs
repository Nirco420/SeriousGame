using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TutorialProcess : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] List<string> dialogueTexts = new List<string>();
    // Zusatzblasen am Ende der Liste, damit die bisherigen Indizes erhalten bleiben.
    private const int WheatToCity = 32;
    private const int ForestRoad = 33;
    private const int ReassignCart = 34;
    private const int CityDelivery = 35;
    private const int HalfWoodExplanation = 36;
    private const int AvailableCartsExplanation = 37;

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
    [SerializeField] private DemandData flaxDemand;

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

    [SerializeField] private Button endRoundButton;
    [SerializeField] private RectTransform availableCartsDisplay;
    [SerializeField] private SegmentStorageUI storageUI;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Button firstCart;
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

    [SerializeField] private bool showTutorialStep = true;
    private TextMeshProUGUI stepLabel;

    private enum DemandChoice { All, Half, Deferral }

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
        Finished
    }

    private void Start()
    {
        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        introActive = true;
        if (showTutorialStep) CreateStepLabel();
        inputBlocker.raycastTarget = true;
        inputManager.GameplayInputBlocked = true;
        weiterButton.onClick.AddListener(ContinueDialogue);
        weiterButtonGeneral.onClick.AddListener(ContinueDialogue);

        buildingUI.OnBuildingMenueOpened += MenuOpened;
        placement.OnBuildingPlaced += BuildingPlaced;
        roundManager.OnRoundEnded += RoundEnded;
        storageUI.OnStorageOpened += StorageOpened;

        // Jeder Schritt läuft bis zum Ende seiner Coroutine. Nach dem Abschied gibt EndIntro die Steuerung frei.
        while (steps != TutorialSteps.Finished)
        {
            if (stepLabel) stepLabel.text = $"Step {(int)steps + 1}";
            yield return RunStep();
            steps++;
        }

        EndIntro();
    }

    private IEnumerator ShowDialogue(GameObject bubble, TMP_Text label, int? textIndex = null)
    {
        onDialogueWasPressed = false;
        // Die Schrittnummer entspricht der Blasennummer. Die Liste beginnt bei Index 0.
        label.text = dialogueTexts[textIndex ?? (int)steps];
        bubble.SetActive(true);
        yield return new WaitUntil(() => onDialogueWasPressed);
    }

    private IEnumerator RunStep()
    {
        switch (steps)
        {
            // Reihe 1 – Ankunft und erste Forderung
            // Schritt 1 – Euphemia kommt von links und stellt sich vor. Nach „Weiter“ bleibt sie für Blase 2 im Bild.
            case TutorialSteps.FirstStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 2 – Euphemia erklärt die Vorräte. Nach „Weiter“ verschwindet sie und drei Pfeile zeigen kurz auf Flachs, Weizen und Holz.
            case TutorialSteps.SecondStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");

                uiHighlight.HighlightUI("Flachs", "down", 5f);
                uiHighlight.HighlightUI("Wheed", "down", 5f);
                uiHighlight.HighlightUI("Wood", "down", 5f);
                yield return new WaitForSecondsRealtime(previewSeconds);
                uiHighlight.RemoveHighlight();
                break;

            // Schritt 3 – Euphemia kehrt zurück und erklärt die Forderung der Franzosen nach Waren und 3.300 Gulden. „Weiter“ führt zu Blase 4.
            case TutorialSteps.ThirdStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 4 – Euphemia warnt vor den Folgen für die Stadt. Nach „Weiter“ verlässt sie das Bild.
            case TutorialSteps.FourthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                break;

            // Schritt 5 – Der Offizier fordert vier Säcke Weizen. Nach „Weiter“ erscheint die erste Forderung kurz als Popup und bleibt danach aktiv.
            case TutorialSteps.FifthStep:
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");

                yield return ShowDemand(firstDemand);
                break;

            // Schritt 6 – Der Offizier nennt die Frist von drei Runden. Nach „Weiter“ verschwindet er und der Bauabschnitt beginnt.
            case TutorialSteps.SixthStep:
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");
                break;

            // Reihe 2 – Weizenfeld, Weg und Holzfäller
            // Schritt 7 – Nach Euphemias Erklärung auf „Weiter“, dann auf den Hammer und das Weizenfeld tippen. Die Auswahl startet die Bauvorschau.
            case TutorialSteps.SeventhStep:
                yield return Explain();
                yield return ChooseBuilding(resourceButton, true);
                break;

            // Schritt 8 – Nach „Weiter“ das Feld auf Platz A ziehen, zum gelben Anschluss drehen und mit dem Haken bestätigen.
            // Das gebaute Feld wird als Ziel für den Weg und den Wagen gespeichert.
            case TutorialSteps.EighthStep:
                yield return Explain();
                yield return Build(wheedArea);
                wheatField = placedBuilding.GetComponent<TransportTarget>();
                break;

            // Schritt 9 – Euphemia erklärt, warum das Feld einen Weg braucht. „Weiter“ führt zur Bauanleitung.
            case TutorialSteps.NinthStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 10 – Nach „Weiter“ das Wegewerkzeug wählen und die beiden markierten Anschlüsse von Feld und Hof verbinden.
            // Weitere Wegstücke bauen, bis das Transportnetz das Feld erreicht.
            case TutorialSteps.TenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");

                yield return ConnectRoad(wheatField);
                break;

            // Schritt 11 – Euphemia erklärt den Holzverbrauch für Felder und Wege. „Weiter“ führt zum Wischhinweis.
            case TutorialSteps.EleventhStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 12 – Statt „Weiter“ erscheint ein Pfeil nach rechts. Erst wenn die Drehung zum Wald beendet ist, geht es weiter.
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

            // Schritt 13 – Nach „Weiter“ über den Hammer den Holzfäller wählen, auf der Waldfläche ausrichten und bestätigen.
            // Der Holzfäller wird als Ziel für den Weg und den Wagen gespeichert.
            case TutorialSteps.ThirteenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                yield return ChooseBuilding(resourceButton, true);
                yield return Build(woodArea);
                woodcutter = placedBuilding.GetComponent<TransportTarget>();
                break;

            // Reihe 3 – Wagen zuweisen und die ersten beiden Runden beenden
            // Schritt 14 – Nach „Weiter“ die beiden markierten Anschlüsse von Holzfäller und Hof verbinden. Sobald der Weg durchgängig ist, geht es weiter.
            case TutorialSteps.FourteenthStep:
                yield return Explain();
                yield return ConnectRoad(woodcutter);
                break;

            // Schritt 15 – Nach „Weiter“ den Waldhof öffnen, das erste Plus antippen und den Holzfäller als Ziel wählen.
            // Das Hoffenster schließt sich, sobald der Wagen dem Holzfäller zugewiesen ist.
            case TutorialSteps.FifteenthStep:
                yield return Explain();
                yield return AssignCart(woodcutter);
                break;

            // Schritt 16 – Nach links zum Weizen wischen. Nach der Drehung verschwindet Euphemia.
            // Den Weizenhof öffnen, das erste Plus antippen und den Wagen dem ersten Feld zuweisen.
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

                // Vor Schritt 17 die gesamte Wagenanzeige erklären. Euphemia bleibt für die nächste Blase stehen.
                uiHighlight.HighlightUI(availableCartsDisplay, Vector2.down, allowClick: false);
                uiHighlight.ShowDialogueAboveHighlight();
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText, AvailableCartsExplanation);
                uiHighlight.RemoveHighlight();
                break;

            // Schritt 17 – Nach „Weiter“ auf „Runde beenden“ tippen. Erst wird geerntet, dann fahren die Wagen.
            // Wenn alle Wagen zurück sind, folgt eine kurze Pause.
            case TutorialSteps.SeventeenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                yield return PlayRound();
                yield return new WaitForSecondsRealtime(1.7f);
                break;

            // Schritt 18 – Euphemia bestätigt die Lieferung von Weizen und Holz an die beiden Höfe. „Weiter“ führt zu Blase 19.
            case TutorialSteps.EighteenthStep:
                yield return animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 19 – Euphemia erklärt den Ertrag des Feldes. „Weiter“ führt direkt zu Blase 21.
            case TutorialSteps.NineteenthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                break;

            // Schritt 20 entfällt. Der freie Eintrag in dialogueTexts erhält die Nummern der folgenden Blasen.
            case TutorialSteps.TwentiethStep:
                break;

            // Schritt 21 – Weizenhof mit der Stadt verbinden und das zweite Plus für die Stadt nutzen.
            // Zum Wald wischen, den Weg bauen und den Holzfäller-Wagen zur Stadt umleiten.
            // Erst dann die zweite Runde beenden und auf die Rückkehr aller Wagen warten.
            case TutorialSteps.TwentyFirstStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");

                TransportTarget wheatCity = wheatField.ownerSegment.GetComponent<TransportNetwork>().CityTarget;
                yield return ConnectRoad(wheatCity);
                yield return Explain(WheatToCity);
                yield return AssignCart(wheatCity, 2);

                uiHighlight.ShowSwipe(1);
                inputManager.TutorialSwipeDirection = 1;
                yield return new WaitUntil(() => rotation.currentSegment.grid == woodArea.Grid && !rotation.isRotating);
                inputManager.TutorialSwipeDirection = 0;
                uiHighlight.RemoveHighlight();

                TransportTarget woodCity = woodcutter.ownerSegment.GetComponent<TransportNetwork>().CityTarget;
                yield return Explain(ForestRoad);
                yield return ConnectRoad(woodCity);
                yield return Explain(ReassignCart);
                yield return AssignCart(woodCity);
                yield return Explain(CityDelivery);
                yield return PlayRound();
                break;

            // Reihe 4 – Weizen abgeben und Pendel erklären
            // Schritt 22 – Erst den Forderungsbutton, dann „Alles geben“ markieren.
            // Nach dem Ausschlag bleibt das Pendel während beider Erklärungen hervorgehoben.
            case TutorialSteps.TwentySecondStep:
                yield return Explain();
                yield return ShowDemandOptions(DemandChoice.All);
                yield return new WaitUntil(() => !barometer.IsMoving);
                uiHighlight.HighlightUI(barometerTrack, Vector2.down, allowClick: false, arrowTarget: barometer.Indicator);
                uiHighlight.ShowDialogueAboveHighlight();
                break;

            // Schritt 23 – Euphemia erklärt, dass der abgegebene Weizen den Bürgern fehlt. „Weiter“ führt zur Erklärung des Pendels.
            case TutorialSteps.TwentyThirdStep:
                Coroutine entering = animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                yield return entering;
                break;

            // Schritt 24 – Euphemia erklärt das Gleichgewicht am Pendel. Nach „Weiter“ verschwindet sie. Die Spielsteuerung bleibt für Schritt 25 gesperrt.
            case TutorialSteps.TwentyFourthStep:
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText);
                uiHighlight.RemoveHighlight();
                speechBubbleEuph.SetActive(false);
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                break;

            // Reihe 5 – Holzforderung erfüllen
            // Schritt 25 – Nach der Rückkehr der Wagen in Runde 3 spricht der General.
            // Erst nach „Weiter“ und seinem Abgang erscheint die Holzforderung.
            case TutorialSteps.TwentyFifthStep:
                yield return PlayRound();
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");

                yield return ShowDemand(secondDemand);
                break;

            // Schritt 26 – Die Holzforderung öffnen und „Hälfte geben“ wählen.
            // Während das Pendel ausschlägt, erklärt Euphemia, warum wir Holz zurückbehalten.
            case TutorialSteps.TwentySixthStep:
                yield return Explain();
                yield return ShowDemandOptions(DemandChoice.Half);
                uiHighlight.HighlightUI(barometerTrack, Vector2.down, allowClick: false, arrowTarget: barometer.Indicator);
                uiHighlight.ShowDialogueAboveHighlight();
                Coroutine woodEntry = animateCharacter.StartFadeIn(euphemia, "left");
                yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText, HalfWoodExplanation);
                yield return woodEntry;
                speechBubbleEuph.SetActive(false);
                yield return new WaitUntil(() => !barometer.IsMoving);
                uiHighlight.RemoveHighlight();
                yield return animateCharacter.StartFadeOut(euphemia, "left");
                break;

            // Schritt 27 – Der General fordert vier Bündel Flachs. Nach „Weiter“ erscheint die Forderung.
            case TutorialSteps.TwentySeventhStep:
                yield return animateCharacter.StartFadeIn(General, "right");
                yield return ShowDialogue(speechBubbleGen, speechBubbleGenText);
                speechBubbleGen.SetActive(false);
                yield return animateCharacter.StartFadeOut(General, "right");
                yield return ShowDemand(flaxDemand);
                break;

            // Schritt 28 – Vom Wald nach rechts zum Flachs wischen.
            case TutorialSteps.TwentyEighthStep:
                yield return Explain();
                uiHighlight.ShowSwipe(1);
                inputManager.TutorialSwipeDirection = 1;
                yield return new WaitUntil(() => rotation.currentSegment.grid == flachsArea.Grid && !rotation.isRotating);
                inputManager.TutorialSwipeDirection = 0;
                uiHighlight.RemoveHighlight();
                break;

            // Schritt 29 – Über den Hammer das Flachsfeld wählen, ausrichten und bestätigen.
            case TutorialSteps.TwentyNinthStep:
                yield return Explain();
                yield return ChooseBuilding(resourceButton, true);
                yield return Build(flachsArea);
                break;

            // Schritt 30 – Erst Feld und Hof verbinden, dann Hof und Stadt. Keine Wagen zuweisen.
            case TutorialSteps.ThirtiethStep:
                TransportTarget flaxField = placedBuilding.GetComponent<TransportTarget>();
                yield return Explain();
                yield return ConnectRoad(flaxField);
                yield return ConnectRoad(flaxField.ownerSegment.GetComponent<TransportNetwork>().CityTarget);
                break;

            // Schritt 31 – Um Aufschub bitten. Die Flachsforderung bleibt für das freie Spiel offen.
            case TutorialSteps.ThirtyFirstStep:
                yield return Explain();
                yield return ShowDemandOptions(DemandChoice.Deferral);
                yield return new WaitUntil(() => !barometer.IsMoving);
                break;

            // Schritt 32 – Euphemia verabschiedet sich. „Weiter“ beendet das Tutorial.
            case TutorialSteps.ThirtySecondStep:
                yield return Explain();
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
        worldHighlight.HighlightBuilding(storage.transform);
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
            worldHighlight.AddHighlight(target.ownerSegment.segmentStorage.StartPoint);
            yield return Build(null);
            worldHighlight.RemoveHighlight();
        }
    }

    private IEnumerator AssignCart(TransportTarget target, int slot = 1)
    {
        SegmentStorage storage = target.ownerSegment.segmentStorage;
        yield return OpenFarm(storage);
        RectTransform button = (RectTransform)(slot == 2 ? storageUI.SecondCart : firstCart).transform;
        if (storage.HasAssignment(slot))
        {
            // Am Waldhof denselben Platz erst freigeben, dann über das Plus neu belegen.
            uiHighlight.HighlightUI(button, Vector2.up);
            yield return new WaitUntil(() => !storage.HasAssignment(slot));
            uiHighlight.RemoveHighlight();
            yield return null;
        }
        uiHighlight.HighlightUI(button, Vector2.up);
        yield return new WaitUntil(() => targetSelection.isSelecting);
        uiHighlight.RemoveHighlight();

        expectedTarget = target;
        if (target == target.ownerSegment.GetComponent<TransportNetwork>().CityTarget)
            worldHighlight.HighlightingWorldObject(targetSelection.CityTapPosition);
        else
            worldHighlight.HighlightBuilding(target.transform);
        yield return new WaitUntil(() => storage.TryGetAssignment(slot, out var assignment) && assignment.Target == target);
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

    private IEnumerator ShowDemandOptions(DemandChoice option)
    {
        RectTransform button = (RectTransform)demandButton.transform;
        uiHighlight.HighlightUI(button, Vector2.left);

        yield return new WaitUntil(() => demendUI.ActiveEntry && demendUI.ActiveEntry.gameObject.activeInHierarchy);
        uiHighlight.RemoveHighlight();

        DemandEntryUI entry = demendUI.ActiveEntry;
        Button choice = option switch
        {
            DemandChoice.Deferral => entry.DeferralButton,
            DemandChoice.Half => entry.GiveHalfButton,
            _ => entry.GiveAllButton
        };
        int remainingRounds = demendManger.GetRemainingRounds();
        uiHighlight.HighlightUI((RectTransform)choice.transform, Vector2.down);
        if (option == DemandChoice.Deferral)
            yield return new WaitUntil(() => demendManger.GetRemainingRounds() > remainingRounds);
        else
            yield return new WaitUntil(() => !demendManger.HasActiveDemand());
        uiHighlight.RemoveHighlight();
        demendUI.CloseDemandOverview();
    }

    private void RoundEnded(int round) => completedRound = round;

    private IEnumerator PlayRound()
    {
        int nextRound = roundManager.currentRound + 1;
        uiHighlight.HighlightUI((RectTransform)endRoundButton.transform, Vector2.up);
        yield return new WaitUntil(() => roundManager.currentRound >= nextRound);
        uiHighlight.RemoveHighlight();
        yield return new WaitUntil(() => completedRound >= nextRound);
    }

    private IEnumerator Explain(int? textIndex = null)
    {
        yield return animateCharacter.StartFadeIn(euphemia, "left");
        yield return ShowDialogue(speechBubbleEuph, speechBubbleEuphText, textIndex);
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
            while (placement.isPlacing) yield return null;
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

    // Temporäre Anzeige unter der Rundenzahl. Sie existiert nur während des Tutorials.
    private void CreateStepLabel()
    {
        Transform round = parentCanvas ? parentCanvas.transform.Find("SafeArea/OverviewUI/OverviewPanel/Round") : null;
        if (!round) return;

        var panel = new GameObject("TutorialStep", typeof(RectTransform), typeof(Canvas), typeof(Image));
        var rect = (RectTransform)panel.transform;
        rect.SetParent(round, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -4f);
        rect.sizeDelta = new Vector2(180f, 54f);

        var canvas = panel.GetComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = 110;
        var background = panel.GetComponent<Image>();
        background.color = new Color(0.12f, 0.08f, 0.05f, 0.9f);
        background.raycastTarget = false;

        stepLabel = Instantiate(round.GetComponentInChildren<TextMeshProUGUI>(), rect);
        stepLabel.rectTransform.anchoredPosition = Vector2.zero;
        stepLabel.rectTransform.sizeDelta = rect.sizeDelta;
        stepLabel.margin = Vector4.zero;
        stepLabel.alignment = TextAlignmentOptions.Center;
        stepLabel.fontSize = 32f;
        stepLabel.raycastTarget = false;
    }

    private void EndIntro()
    {
        introActive = false;
        if (stepLabel) Destroy(stepLabel.transform.parent.gameObject);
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
