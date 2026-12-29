using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPEffects.Components;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TutorialProcess : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private List<string> euphemiaTexts = new List<string>();
    [SerializeField] private List<string> generalTexts = new List<string>();

    [Header("Tutorial UI")]
    [SerializeField] private GameObject swipeLeft;
    [SerializeField] private GameObject swipeRight;
    [SerializeField] private Button hammerButton;
    [SerializeField] private Button resourceButton;
    [SerializeField] private Button roadButton;
    [SerializeField] private Button endRoundButton;
    [SerializeField] private RectTransform availableCartsDisplay;
    [SerializeField] private Button firstCart;
    [SerializeField] private Button demandButton;
    [SerializeField] private RectTransform barometerTrack;
    [SerializeField] private float previewSeconds = 3f;

    [Header("Bauflächen")]

    [SerializeField] private TutorialBuildingRestriction restriction;

    [SerializeField] private TutorialBuildingArea wheedArea;
    [SerializeField] private TutorialBuildingArea woodArea;
    [SerializeField] private TutorialBuildingArea flachsArea;

    [SerializeField] private UiHighlight uiHighlight;
    // uiHighlight.HighlightUI("Wood", "down"); // Hebt die Holzanzeige hervor und setzt den Pfeil darunter.
    // Weitere Aufrufe markieren weitere Elemente. Richtungen sind "left", "right", "up" und "down".
    // uiHighlight.RemoveHighlight(); // Entfernt alle UI-Pfeile und die Abdunklung.

    [SerializeField] private WorldHighlight worldHighlight;
    // wheatFarmPosition ist der Transform eines leeren GameObjects am Hof.
    // worldHighlight.HighlightingWorldObject(wheatFarmPosition.position); // Setzt einen Pfeil an die aktuelle Weltposition.
    // worldHighlight.RemoveHighlight(); // Entfernt alle Weltpfeile.

    [SerializeField] private AnimateCharacter animateCharacter;
    // yield return animateCharacter.StartFadeIn(euphemia, "left"); // Euphemia kommt von links ins Bild.
    // yield return animateCharacter.StartFadeOut(euphemia, "left"); // Euphemia geht nach links aus dem Bild.
    // animateCharacter.StartFadeIn(General, "right"); // Ohne yield return geht der Ablauf sofort weiter.

    [SerializeField] private GameObject speechBubbleEuph;
    [SerializeField] private TMP_Text speechBubbleEuphText;

    [SerializeField] private GameObject speechBubbleGen;
    [SerializeField] private TMP_Text speechBubbleGenText;


    [SerializeField] private RectTransform euphemia;
    [SerializeField] private RectTransform General;

    [SerializeField] private Canvas parentCanvas;
    [SerializeField] private Button weiterButton;
    [SerializeField] private Button weiterButtonGeneral;

    [Header("Eingabesperre")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Image inputBlocker;
    [SerializeField] private GameObject placementPanel;
    [SerializeField] private Camera mainCamera;

    private SegmentStorage allowedStorage;
    private TransportTarget allowedTarget;

    [Header("Tutorial-Forderungen")]
    [SerializeField] private DemandData firstDemand;
    [SerializeField] private DemandData secondDemand;
    [SerializeField] private DemandData flaxDemand;

    [Header("WorldHighlights - Weizensegment")]
    [SerializeField] private Transform wheatFieldPosition;
    [SerializeField] private Transform wheatFarmPosition;
    [SerializeField] private Transform wheatFieldConnection;
    [SerializeField] private Transform wheatFarmConnection;
    [SerializeField] private Transform wheatCityConnection;

    [Header("WorldHighlights - Holzsegment")]
    [SerializeField] private Transform woodcutterPosition;
    [SerializeField] private Transform woodFarmPosition;
    [SerializeField] private Transform woodcutterConnection;
    [SerializeField] private Transform woodFarmConnection;
    [SerializeField] private Transform woodCityConnection;

    [Header("WorldHighlights - Flachssegment")]
    [SerializeField] private Transform flaxFieldConnection;
    [SerializeField] private Transform flaxFarmConnection;
    [SerializeField] private Transform flaxCityConnection;

    [Header("WorldHighlights - Stadt")]
    [SerializeField] private Transform wheatCityPosition;
    [SerializeField] private Transform woodCityPosition;

    [Header("Events")]
    [SerializeField] private BuildingUI buildingUI;
    [SerializeField] private BuildingPlacement placement;
    [SerializeField] private SegmentRotation rotation;
    [SerializeField] private SegmentStorageUI storageUI;
    [SerializeField] private TransportTargetSelection targetSelection;
    [SerializeField] private CartManager cartManager;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private DemendUI demendUI;
    [SerializeField] private DemendManger demendManger;
    [SerializeField] private BarometerManager barometer;

    private bool buildingMenuOpened;
    private BuildingModel selectedBuilding;
    private BuildingModel placedBuilding;
    private bool buildingCancelled;
    private Segment rotatedSegment;
    private SegmentStorage openedStorage;
    private SegmentStorage selectionStorage;
    private CartAssignment cartAssignment;
    private SegmentStorage assignedStorage;
    private SegmentStorage changedStorage;
    private bool nextRoundPressed;
    private int completedRound;
    private bool demandClosed;
    private bool demandOverviewOpened;
    private bool demandCompleted;
    private bool demandDeferred;
    private bool barometerFinished;

    private bool onDialogueWasPressed;

    private void OnEnable()
    {
        weiterButton.onClick.AddListener(ContinueDialogue);
        weiterButtonGeneral.onClick.AddListener(ContinueDialogue);

        buildingUI.OnBuildingMenueOpened += BuildingMenuOpened;
        buildingUI.OnBuildingSelected += BuildingSelected;
        placement.OnBuildingPlaced += BuildingPlaced;
        placement.OnBreakUpBuilding += BuildingCancelled;
        rotation.OnSegmentRotated += SegmentRotated;
        storageUI.OnStorageOpened += StorageOpened;
        targetSelection.OnTargetSelectionStarted += TargetSelectionStarted;
        cartManager.OnCartAssigned += CartAssigned;
        cartManager.OnAssignmentChanged += AssignmentChanged;
        buildingUI.OnNextRoundPressed += NextRoundPressed;
        roundManager.OnRoundEnded += RoundEnded;
        demendUI.OnDemandClosed += DemandClosed;
        demendUI.OnDemandOverviewOpend += DemandOverviewOpened;
        demendManger.OnDemandCompleted += DemandCompleted;
        demendManger.OnDemandDeferred += DemandDeferred;
        barometer.OnBarometerFinished += BarometerFinished;
    }

    // Die auskommentierten Zeilen sind Beispiele für RunTutorial().
    // Vor der Spieleraktion den Wert zurücksetzen, dann mit WaitUntil auf die Meldung warten.
    // OnBuildingMenueOpened – Das Baumenü ist geöffnet.
    // buildingMenuOpened = false;
    // yield return new WaitUntil(() => buildingMenuOpened);
    private void BuildingMenuOpened()
    {
        buildingMenuOpened = true;
    }

    // OnBuildingSelected – Der Spieler hat ein Gebäude oder das Wegwerkzeug ausgewählt.
    // selectedBuilding = null;
    // yield return new WaitUntil(() => selectedBuilding != null);
    private void BuildingSelected(BuildingModel building)
    {
        selectedBuilding = building;
    }

    // OnBuildingPlaced – Das Gebäude oder Wegstück wurde platziert. Für eine fertige Straße zusätzlich die Verbindung prüfen.
    // placedBuilding = null;
    // yield return new WaitUntil(() => placedBuilding != null);
    private void BuildingPlaced(BuildingModel building)
    {
        placedBuilding = building;
    }

    // OnBreakUpBuilding – Der Spieler hat den Bau abgebrochen.
    // buildingCancelled = false;
    // yield return new WaitUntil(() => buildingCancelled);
    private void BuildingCancelled()
    {
        buildingCancelled = true;
    }

    // OnSegmentRotated – Die Drehung ist fertig. Das Beispiel wartet gezielt auf das Waldsegment.
    // rotatedSegment = null;
    // yield return new WaitUntil(() => rotatedSegment != null && rotatedSegment.grid == woodArea.Grid);
    private void SegmentRotated(Segment segment)
    {
        rotatedSegment = segment;
        // Schon im Event sperren, damit kein zweiter Wisch vor der Coroutine durchkommt.
        inputManager.TutorialSwipeDirection = 0;
    }

    // OnStorageOpened – Das Hoffenster wurde geöffnet. openedStorage enthält den angeklickten Hof.
    // openedStorage = null;
    // yield return new WaitUntil(() => openedStorage != null);
    private void StorageOpened(SegmentStorage storage)
    {
        openedStorage = storage;
    }

    // OnTargetSelectionStarted – Nach dem Tipp auf Plus kann der Spieler ein Ziel wählen.
    // selectionStorage enthält den Hof, für den die Auswahl gestartet wurde.
    // selectionStorage = null;
    // yield return new WaitUntil(() => selectionStorage != null);
    private void TargetSelectionStarted(SegmentStorage storage)
    {
        selectionStorage = storage;
    }

    // OnCartAssigned – Ein Wagen wurde zugewiesen. assignedStorage ist der Hof und cartAssignment.Target das Ziel.
    // cartAssignment = null;
    // yield return new WaitUntil(() => cartAssignment != null);
    private void CartAssigned(SegmentStorage storage, CartAssignment assignment)
    {
        assignedStorage = storage;
        cartAssignment = assignment;
    }

    // OnAssignmentChanged – Am Hof wurde ein Wagen zugewiesen, abgewählt oder zur Entfernung vorgemerkt.
    // changedStorage = null;
    // yield return new WaitUntil(() => changedStorage != null);
    private void AssignmentChanged(SegmentStorage storage)
    {
        changedStorage = storage;
    }

    // OnNextRoundPressed – Der Spieler hat auf „Runde beenden“ getippt. Die Wagen können noch unterwegs sein.
    // nextRoundPressed = false;
    // yield return new WaitUntil(() => nextRoundPressed);
    private void NextRoundPressed(bool pressed)
    {
        nextRoundPressed = pressed;
    }

    // OnRoundEnded – Alle Wagen sind zurück. Das Beispiel wartet auf die nächste abgeschlossene Runde.
    // int nextRound = roundManager.currentRound + 1;
    // yield return new WaitUntil(() => completedRound >= nextRound);
    private void RoundEnded(int round)
    {
        completedRound = round;
    }

    // OnDemandClosed – Das Forderungspopup wurde geschlossen. Die Forderung kann noch offen sein.
    // demandClosed = false;
    // yield return new WaitUntil(() => demandClosed);
    private void DemandClosed()
    {
        demandClosed = true;
    }

    // OnDemandOverviewOpend – Die Forderungsübersicht wurde geöffnet.
    // demandOverviewOpened = false;
    // yield return new WaitUntil(() => demandOverviewOpened);
    private void DemandOverviewOpened()
    {
        demandOverviewOpened = true;
    }

    // OnDemandCompleted – Die Forderung wurde erfüllt oder ist abgelaufen. Bei Aufschub wird dieses Event nicht ausgelöst.
    // demandCompleted = false;
    // yield return new WaitUntil(() => demandCompleted);
    private void DemandCompleted()
    {
        demandCompleted = true;
    }

    // OnDemandDeferred – Der Spieler hat um Aufschub gebeten. Die Frist wurde verlängert.
    // demandDeferred = false;
    // yield return new WaitUntil(() => demandDeferred);
    private void DemandDeferred()
    {
        demandDeferred = true;
    }

    // OnBarometerFinished – Das Pendel hat seine Endposition erreicht.
    // Vor der Aktion zurücksetzen, die das Pendel bewegt.
    // barometerFinished = false;
    // yield return new WaitUntil(() => barometerFinished);
    private void BarometerFinished()
    {
        barometerFinished = true;
    }

    // Am Anfang von RunTutorial() und nach jeder erlaubten Aktion wieder sperren.
    // BlockInput();
    // uiHighlight.HighlightUI("Building Buttton", "up"); // Der Hammer bleibt anklickbar.
    // uiHighlight.HighlightUI("Wood", "down", false);   // Holz nur anzeigen.
    private void BlockInput()
    {
        inputBlocker.raycastTarget = true;
        inputManager.GameplayInputBlocked = true;
        inputManager.AllowBuilding = false;
        inputManager.TutorialSwipeDirection = 0;
        allowedStorage = null;
        allowedTarget = null;
        uiHighlight.RemoveHighlight();
    }

    // Am Ende von RunTutorial() die normale Steuerung wieder freigeben.
    // UnblockInput();
    private void UnblockInput()
    {
        BlockInput();
        inputBlocker.raycastTarget = false;
        inputManager.GameplayInputBlocked = false;
    }

    // Nach der Auswahl eines Gebäudes oder des Wegwerkzeugs ziehen, drehen und bestätigen.
    // placedBuilding = null;
    // buildingCancelled = false;
    // AllowBuilding();
    // yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
    // BlockInput();
    private void AllowBuilding()
    {
        BlockInput();
        inputManager.AllowBuilding = true;
        uiHighlight.AllowPanel(placementPanel);
    }

    // Nur in eine Richtung wischen. 1 = rechts, -1 = links.
    // rotatedSegment = null;
    // AllowSwipe(1);
    // yield return new WaitUntil(() => rotatedSegment != null);
    // BlockInput();
    private void AllowSwipe(int direction)
    {
        BlockInput();
        inputManager.TutorialSwipeDirection = direction;
    }

    // Nur den Hof des aktuellen Segments öffnen.
    // openedStorage = null;
    // AllowWorldObject(rotation.currentSegment.segmentStorage);
    // yield return new WaitUntil(() => openedStorage != null);
    // BlockInput();
    private void AllowWorldObject(SegmentStorage storage)
    {
        BlockInput();
        allowedStorage = storage;
    }

    // Nach dem Plus nur das gewünschte Wagenziel erlauben, z.B. die Stadt.
    // cartAssignment = null;
    // AllowWorldObject(rotation.currentSegment.GetComponent<TransportNetwork>().CityTarget);
    // yield return new WaitUntil(() => cartAssignment != null);
    // BlockInput();
    private void AllowWorldObject(TransportTarget target)
    {
        BlockInput();
        allowedTarget = target;
    }

    // Nur Tipps auf die transparente Sperrfläche an das erlaubte Ziel weitergeben.
    public void OnPointerClick(PointerEventData pointer)
    {
        if (pointer.pointerCurrentRaycast.gameObject != inputBlocker.gameObject)
        {
            return;
        }

        if (allowedTarget != null)
        {
            targetSelection.HandleTargetTap(pointer.position, allowedTarget);
        }
        else if (allowedStorage != null)
        {
            Ray ray = mainCamera.ScreenPointToRay(pointer.position);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.GetComponentInParent<SegmentStorage>() == allowedStorage)
            {
                storageUI.OpenUI(pointer.position);
            }
        }
    }

    public void Start()
    {
        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        TransportTarget wheatField;
        TransportTarget woodcutter;
        TransportTarget wheatCity;
        TransportTarget woodCity;
        TransportTarget flaxField;

        // Step 1 – Euphemia begrüßt den Spieler.
        {
            demendManger.StartTutorial();
            BlockInput();
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[0];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
        }

        // Step 2 – Erst nach der Erklärung die drei Vorräte markieren.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[1];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            uiHighlight.HighlightUI("Wheed", "down", false);
            uiHighlight.HighlightUI("Wood", "down", false);
            uiHighlight.HighlightUI("Flachs", "down", false);
            yield return new WaitForSecondsRealtime(1.7f);
            uiHighlight.RemoveHighlight();
        }

        // Step 3 – Euphemia erklärt die Forderung der Franzosen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[2];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
        }

        // Step 4 – Euphemia warnt vor den Folgen.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[3];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
        }

        // Step 5 – Der General verlangt Weizen. Danach erscheint die erste Forderung.
        {
            yield return animateCharacter.StartFadeIn(General, "right");
            onDialogueWasPressed = false;
            speechBubbleGenText.text = generalTexts[0];
            speechBubbleGen.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleGen.SetActive(false);
            yield return animateCharacter.StartFadeOut(General, "right");
            demendManger.TriggerTutorialDemand(firstDemand);
            yield return new WaitForSecondsRealtime(previewSeconds);
            demendUI.ClosePopUp();
        }

        // Step 6 – Der General nennt die Frist.
        {
            yield return animateCharacter.StartFadeIn(General, "right");
            onDialogueWasPressed = false;
            speechBubbleGenText.text = generalTexts[1];
            speechBubbleGen.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleGen.SetActive(false);
            yield return animateCharacter.StartFadeOut(General, "right");
        }

        // Step 7 – Den Hammer und anschließend das Weizenfeld auswählen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[4];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            // Hammer und anschließend das Gebäude auswählen.
            buildingMenuOpened = false;
            uiHighlight.HighlightUI((RectTransform)hammerButton.transform, "up");
            yield return new WaitUntil(() => buildingMenuOpened);
            uiHighlight.RemoveHighlight();

            selectedBuilding = null;
            uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
            yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
            uiHighlight.RemoveHighlight();
            buildingUI.BuildingFinished();
        }

        // Step 8 – Das Feld auf der markierten Fläche ausrichten und bestätigen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[5];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            restriction.RestrictBuilding(wheedArea);
            placedBuilding = null;
            while (placedBuilding == null)
            {
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();

                // Nach einem Abbruch dasselbe Gebäude erneut anbieten.
                if (buildingCancelled)
                {
                    buildingUI.OnBuildingButtonClicked();
                    selectedBuilding = null;
                    uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
                    yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                    uiHighlight.RemoveHighlight();
                    buildingUI.BuildingFinished();
                }
            }

            wheatField = placedBuilding.GetComponent<TransportTarget>();
        }

        // Step 9 – Euphemia erklärt, warum das Feld einen Weg braucht.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[6];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
        }

        // Step 10 – Die Anschlüsse von Weizenfeld und Hof mit einem Weg verbinden.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[7];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            TransportNetwork network = rotation.currentSegment.GetComponent<TransportNetwork>();
            while (!network.reachableTargets.Contains(wheatField))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(wheatFieldConnection.position);
                worldHighlight.HighlightingWorldObject(wheatFarmConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
        }

        // Step 11 – Beim Erklären der Baukosten den Holzvorrat zeigen.
        {
            uiHighlight.HighlightUI("Wood", "down", false);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[8];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            uiHighlight.RemoveHighlight();
        }

        // Step 12 – Mit dem rechten Wischsymbol zum Wald führen.
        {
            weiterButton.gameObject.SetActive(false);
            speechBubbleEuphText.text = euphemiaTexts[9];

            swipeRight.SetActive(true);
            while (rotation.currentSegment.grid != woodArea.Grid)
            {
                rotatedSegment = null;
                AllowSwipe(1);
                yield return new WaitUntil(() => rotatedSegment != null);
            }
            BlockInput();
            swipeRight.SetActive(false);
            speechBubbleEuph.SetActive(false);
            weiterButton.gameObject.SetActive(true);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
        }

        // Step 13 – Den Holzfäller auswählen und auf der Markierung bauen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[10];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            // Hammer und anschließend das Gebäude auswählen.
            buildingMenuOpened = false;
            uiHighlight.HighlightUI((RectTransform)hammerButton.transform, "up");
            yield return new WaitUntil(() => buildingMenuOpened);
            uiHighlight.RemoveHighlight();

            selectedBuilding = null;
            uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
            yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
            uiHighlight.RemoveHighlight();
            buildingUI.BuildingFinished();

            restriction.RestrictBuilding(woodArea);
            placedBuilding = null;
            while (placedBuilding == null)
            {
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();

                // Nach einem Abbruch dasselbe Gebäude erneut anbieten.
                if (buildingCancelled)
                {
                    buildingUI.OnBuildingButtonClicked();
                    selectedBuilding = null;
                    uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
                    yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                    uiHighlight.RemoveHighlight();
                    buildingUI.BuildingFinished();
                }
            }

            woodcutter = placedBuilding.GetComponent<TransportTarget>();
        }

        // Step 14 – Den Holzfäller mit dem Waldhof verbinden.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[11];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            TransportNetwork network = rotation.currentSegment.GetComponent<TransportNetwork>();
            while (!network.reachableTargets.Contains(woodcutter))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(woodcutterConnection.position);
                worldHighlight.HighlightingWorldObject(woodFarmConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
        }

        // Step 15 – Am Waldhof den ersten Wagen zum Holzfäller schicken.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[12];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            SegmentStorage storage = rotation.currentSegment.segmentStorage;
            openedStorage = null;
            worldHighlight.HighlightingWorldObject(woodFarmPosition.position);
            AllowWorldObject(storage);
            yield return new WaitUntil(() => openedStorage == storage);
            worldHighlight.RemoveHighlight();
            BlockInput();

            // Falls der Platz belegt ist, zuerst den bisherigen Wagen abwählen.
            if (storage.HasAssignment(1))
            {
                changedStorage = null;
                uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
                yield return new WaitUntil(() => changedStorage == storage && !storage.HasAssignment(1));
                uiHighlight.RemoveHighlight();
                yield return null;
            }

            selectionStorage = null;
            uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
            yield return new WaitUntil(() => selectionStorage == storage);

            cartAssignment = null;
            AllowWorldObject(woodcutter);
            worldHighlight.HighlightingWorldObject(woodcutterPosition.position);
            yield return new WaitUntil(() => assignedStorage == storage && cartAssignment != null && cartAssignment.Target == woodcutter);
            worldHighlight.RemoveHighlight();
            BlockInput();
            storageUI.CloseUI();
        }

        // Step 16 – Nach links zum Weizen wischen und dem Feld einen Wagen zuweisen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            weiterButton.gameObject.SetActive(false);
            speechBubbleEuphText.text = euphemiaTexts[13];
            speechBubbleEuph.SetActive(true);

            swipeLeft.SetActive(true);
            while (rotation.currentSegment.grid != wheedArea.Grid)
            {
                rotatedSegment = null;
                AllowSwipe(-1);
                yield return new WaitUntil(() => rotatedSegment != null);
            }
            BlockInput();
            swipeLeft.SetActive(false);
            speechBubbleEuph.SetActive(false);
            weiterButton.gameObject.SetActive(true);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            SegmentStorage storage = rotation.currentSegment.segmentStorage;
            openedStorage = null;
            worldHighlight.HighlightingWorldObject(wheatFarmPosition.position);
            AllowWorldObject(storage);
            yield return new WaitUntil(() => openedStorage == storage);
            worldHighlight.RemoveHighlight();
            BlockInput();

            // Falls der Platz belegt ist, zuerst den bisherigen Wagen abwählen.
            if (storage.HasAssignment(1))
            {
                changedStorage = null;
                uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
                yield return new WaitUntil(() => changedStorage == storage && !storage.HasAssignment(1));
                uiHighlight.RemoveHighlight();
                yield return null;
            }

            selectionStorage = null;
            uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
            yield return new WaitUntil(() => selectionStorage == storage);

            cartAssignment = null;
            AllowWorldObject(wheatField);
            worldHighlight.HighlightingWorldObject(wheatFieldPosition.position);
            yield return new WaitUntil(() => assignedStorage == storage && cartAssignment != null && cartAssignment.Target == wheatField);
            worldHighlight.RemoveHighlight();
            BlockInput();
            storageUI.CloseUI();
        }

        // Step 16a – Euphemia erklärt die verfügbaren und gesamten Wagen.
        {
            uiHighlight.HighlightUI(availableCartsDisplay, "down", false);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[33];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            uiHighlight.RemoveHighlight();
        }

        // Step 17 – Die erste Runde beenden und die Rückkehr der Wagen abwarten.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[14];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            int nextRound = roundManager.currentRound + 1;
            nextRoundPressed = false;
            uiHighlight.HighlightUI((RectTransform)endRoundButton.transform, "up");
            yield return new WaitUntil(() => nextRoundPressed);
            uiHighlight.RemoveHighlight();
            yield return new WaitUntil(() => completedRound >= nextRound);
        }

        // Step 18 – Die erste Lieferung von Weizen und Holz zeigen.
        {
            uiHighlight.HighlightUI("Wheed", "down", false);
            uiHighlight.HighlightUI("Wood", "down", false);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[15];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            uiHighlight.RemoveHighlight();
        }

        // Step 19 – Euphemia erklärt den Ertrag pro Runde.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[16];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
        }

        // Step 21 – Den Weizenhof an die Stadt anschließen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[18];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            wheatCity = rotation.currentSegment.GetComponent<TransportNetwork>().CityTarget;

            TransportNetwork network = rotation.currentSegment.GetComponent<TransportNetwork>();
            while (!network.reachableTargets.Contains(wheatCity))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(wheatFarmConnection.position);
                worldHighlight.HighlightingWorldObject(wheatCityConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
        }

        // Step 21a – Den zweiten Wagen am Weizenhof zur Stadt schicken und zum Wald wischen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[28];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            SegmentStorage storage = rotation.currentSegment.segmentStorage;
            openedStorage = null;
            worldHighlight.HighlightingWorldObject(wheatFarmPosition.position);
            AllowWorldObject(storage);
            yield return new WaitUntil(() => openedStorage == storage);
            worldHighlight.RemoveHighlight();
            BlockInput();

            // Falls der Platz belegt ist, zuerst den bisherigen Wagen abwählen.
            if (storage.HasAssignment(2))
            {
                changedStorage = null;
                uiHighlight.HighlightUI((RectTransform)storageUI.SecondCart.transform, "up");
                yield return new WaitUntil(() => changedStorage == storage && !storage.HasAssignment(2));
                uiHighlight.RemoveHighlight();
                yield return null;
            }

            selectionStorage = null;
            uiHighlight.HighlightUI((RectTransform)storageUI.SecondCart.transform, "up");
            yield return new WaitUntil(() => selectionStorage == storage);

            cartAssignment = null;
            AllowWorldObject(wheatCity);
            worldHighlight.HighlightingWorldObject(wheatCityPosition.position);
            yield return new WaitUntil(() => assignedStorage == storage && cartAssignment != null && cartAssignment.Target == wheatCity);
            worldHighlight.RemoveHighlight();
            BlockInput();
            storageUI.CloseUI();

            swipeRight.SetActive(true);
            while (rotation.currentSegment.grid != woodArea.Grid)
            {
                rotatedSegment = null;
                AllowSwipe(1);
                yield return new WaitUntil(() => rotatedSegment != null);
            }
            BlockInput();
            swipeRight.SetActive(false);
        }

        // Step 21b – Den Waldhof mit der Stadt verbinden.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[29];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            woodCity = rotation.currentSegment.GetComponent<TransportNetwork>().CityTarget;

            TransportNetwork network = rotation.currentSegment.GetComponent<TransportNetwork>();
            while (!network.reachableTargets.Contains(woodCity))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(woodFarmConnection.position);
                worldHighlight.HighlightingWorldObject(woodCityConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
        }

        // Step 21c – Den Holzfäller abwählen und den Wagen zur Stadt schicken.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[30];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            SegmentStorage storage = rotation.currentSegment.segmentStorage;
            openedStorage = null;
            worldHighlight.HighlightingWorldObject(woodFarmPosition.position);
            AllowWorldObject(storage);
            yield return new WaitUntil(() => openedStorage == storage);
            worldHighlight.RemoveHighlight();
            BlockInput();

            // Falls der Platz belegt ist, zuerst den bisherigen Wagen abwählen.
            if (storage.HasAssignment(1))
            {
                changedStorage = null;
                uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
                yield return new WaitUntil(() => changedStorage == storage && !storage.HasAssignment(1));
                uiHighlight.RemoveHighlight();
                yield return null;
            }

            selectionStorage = null;
            uiHighlight.HighlightUI((RectTransform)firstCart.transform, "up");
            yield return new WaitUntil(() => selectionStorage == storage);

            cartAssignment = null;
            AllowWorldObject(woodCity);
            worldHighlight.HighlightingWorldObject(woodCityPosition.position);
            yield return new WaitUntil(() => assignedStorage == storage && cartAssignment != null && cartAssignment.Target == woodCity);
            worldHighlight.RemoveHighlight();
            BlockInput();
            storageUI.CloseUI();
        }

        // Step 21d – Die Runde beenden und beide Lieferungen in die Stadt abwarten.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[31];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            int nextRound = roundManager.currentRound + 1;
            nextRoundPressed = false;
            uiHighlight.HighlightUI((RectTransform)endRoundButton.transform, "up");
            yield return new WaitUntil(() => nextRoundPressed);
            uiHighlight.RemoveHighlight();
            yield return new WaitUntil(() => completedRound >= nextRound);
        }

        // Step 22 – Die Weizenforderung öffnen und alles geben.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[19];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            demandOverviewOpened = false;
            uiHighlight.HighlightUI((RectTransform)demandButton.transform, "left");
            yield return new WaitUntil(() => demandOverviewOpened);
            uiHighlight.RemoveHighlight();

            demandCompleted = false;
            demandDeferred = false;
            barometerFinished = false;
            uiHighlight.HighlightUI((RectTransform)demendUI.ActiveEntry.GiveAllButton.transform, "down");
            yield return new WaitUntil(() => demandCompleted || demandDeferred);
            uiHighlight.RemoveHighlight();
            demendUI.CloseDemandOverview();
        }

        // Step 23 – Euphemia erklärt die Folgen am Pendel.
        {
            uiHighlight.HighlightUI(barometerTrack, "down", false, barometer.Indicator);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[20];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
        }

        // Step 24 – Die Balance erklären und das Pendel wieder ausblenden.
        {
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[21];
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            yield return new WaitUntil(() => barometerFinished || !barometer.IsMoving);
            uiHighlight.RemoveHighlight();
        }

        // Step 25 – Nach der Runde spricht zuerst der General. Dann erscheint die Holzforderung.
        {

            int nextRound = roundManager.currentRound + 1;
            nextRoundPressed = false;
            uiHighlight.HighlightUI((RectTransform)endRoundButton.transform, "up");
            yield return new WaitUntil(() => nextRoundPressed);
            uiHighlight.RemoveHighlight();
            yield return new WaitUntil(() => completedRound >= nextRound);
            yield return animateCharacter.StartFadeIn(General, "right");
            onDialogueWasPressed = false;
            speechBubbleGenText.text = generalTexts[2];
            speechBubbleGen.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleGen.SetActive(false);
            yield return animateCharacter.StartFadeOut(General, "right");
            demendManger.TriggerTutorialDemand(secondDemand);
            yield return new WaitForSecondsRealtime(previewSeconds);
            demendUI.ClosePopUp();
        }

        // Step 26 – Holz zeigen und bei der zweiten Forderung die Hälfte geben.
        {
            uiHighlight.HighlightUI("Wood", "down", false);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[22];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            uiHighlight.RemoveHighlight();

            demandOverviewOpened = false;
            uiHighlight.HighlightUI((RectTransform)demandButton.transform, "left");
            yield return new WaitUntil(() => demandOverviewOpened);
            uiHighlight.RemoveHighlight();

            demandCompleted = false;
            demandDeferred = false;
            barometerFinished = false;
            uiHighlight.HighlightUI((RectTransform)demendUI.ActiveEntry.GiveHalfButton.transform, "down");
            yield return new WaitUntil(() => demandCompleted || demandDeferred);
            uiHighlight.RemoveHighlight();
            demendUI.CloseDemandOverview();
        }

        // Step 26a – Während des Pendelausschlags erklärt Euphemia, warum Holz fehlen würde.
        {
            uiHighlight.HighlightUI(barometerTrack, "down", false, barometer.Indicator);
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[32];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            yield return new WaitUntil(() => barometerFinished || !barometer.IsMoving);
            uiHighlight.RemoveHighlight();
        }

        // Step 27 – Der General verlangt Flachs. Danach erscheint die dritte Forderung.
        {
            yield return animateCharacter.StartFadeIn(General, "right");
            onDialogueWasPressed = false;
            speechBubbleGenText.text = generalTexts[3];
            speechBubbleGen.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleGen.SetActive(false);
            yield return animateCharacter.StartFadeOut(General, "right");
            demendManger.TriggerTutorialDemand(flaxDemand);
            yield return new WaitForSecondsRealtime(previewSeconds);
            demendUI.ClosePopUp();
        }

        // Step 28 – Mit dem rechten Wischsymbol zum Flachssegment wechseln.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            weiterButton.gameObject.SetActive(false);
            speechBubbleEuphText.text = euphemiaTexts[23];
            speechBubbleEuph.SetActive(true);

            swipeRight.SetActive(true);
            while (rotation.currentSegment.grid != flachsArea.Grid)
            {
                rotatedSegment = null;
                AllowSwipe(1);
                yield return new WaitUntil(() => rotatedSegment != null);
            }
            BlockInput();
            swipeRight.SetActive(false);
            speechBubbleEuph.SetActive(false);
            weiterButton.gameObject.SetActive(true);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
        }

        // Step 29 – Das Flachsfeld auswählen und bauen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[24];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            // Hammer und anschließend das Gebäude auswählen.
            buildingMenuOpened = false;
            uiHighlight.HighlightUI((RectTransform)hammerButton.transform, "up");
            yield return new WaitUntil(() => buildingMenuOpened);
            uiHighlight.RemoveHighlight();

            selectedBuilding = null;
            uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
            yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
            uiHighlight.RemoveHighlight();
            buildingUI.BuildingFinished();

            restriction.RestrictBuilding(flachsArea);
            placedBuilding = null;
            while (placedBuilding == null)
            {
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();

                // Nach einem Abbruch dasselbe Gebäude erneut anbieten.
                if (buildingCancelled)
                {
                    buildingUI.OnBuildingButtonClicked();
                    selectedBuilding = null;
                    uiHighlight.HighlightUI((RectTransform)resourceButton.transform, "up");
                    yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                    uiHighlight.RemoveHighlight();
                    buildingUI.BuildingFinished();
                }
            }

            flaxField = placedBuilding.GetComponent<TransportTarget>();
        }

        // Step 30 – Feld, Hof und Stadt verbinden. Alle drei Wagen bleiben zugewiesen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[25];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            TransportNetwork network = rotation.currentSegment.GetComponent<TransportNetwork>();
            while (!network.reachableTargets.Contains(flaxField))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(flaxFieldConnection.position);
                worldHighlight.HighlightingWorldObject(flaxFarmConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
            TransportTarget city = rotation.currentSegment.GetComponent<TransportNetwork>().CityTarget;

            while (!network.reachableTargets.Contains(city))
            {
                buildingUI.OnBuildingButtonClicked();
                selectedBuilding = null;
                uiHighlight.HighlightUI((RectTransform)roadButton.transform, "up");
                yield return new WaitUntil(() => selectedBuilding != null && placement.isPlacing);
                uiHighlight.RemoveHighlight();
                buildingUI.BuildingFinished();

                worldHighlight.HighlightingWorldObject(flaxFarmConnection.position);
                worldHighlight.HighlightingWorldObject(flaxCityConnection.position);
                placedBuilding = null;
                buildingCancelled = false;
                AllowBuilding();
                yield return new WaitUntil(() => placedBuilding != null || buildingCancelled);
                BlockInput();
                worldHighlight.RemoveHighlight();
            }
        }

        // Step 31 – Für Flachs um Aufschub bitten. Die Forderung bleibt offen.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[26];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");

            demandOverviewOpened = false;
            uiHighlight.HighlightUI((RectTransform)demandButton.transform, "left");
            yield return new WaitUntil(() => demandOverviewOpened);
            uiHighlight.RemoveHighlight();

            demandCompleted = false;
            demandDeferred = false;
            barometerFinished = false;
            uiHighlight.HighlightUI((RectTransform)demendUI.ActiveEntry.DeferralButton.transform, "down");
            yield return new WaitUntil(() => demandCompleted || demandDeferred);
            uiHighlight.RemoveHighlight();
            demendUI.CloseDemandOverview();
            yield return new WaitUntil(() => barometerFinished || !barometer.IsMoving);
        }

        // Step 32 – Euphemia verabschiedet sich. Die normale Steuerung und Rundenzählung für Forderungen starten.
        {
            yield return animateCharacter.StartFadeIn(euphemia, "left");
            onDialogueWasPressed = false;
            speechBubbleEuphText.text = euphemiaTexts[27];
            speechBubbleEuph.SetActive(true);
            yield return new WaitUntil(() => onDialogueWasPressed);
            speechBubbleEuph.SetActive(false);
            yield return animateCharacter.StartFadeOut(euphemia, "left");
            demendManger.EndTutorial();
            UnblockInput();
        }
    }

    // Beide Weiter-Buttons melden den Tipp über dieselbe Variable.
    // In RunTutorial() bei jeder neuen Sprechblase zurücksetzen und auf Weiter warten.
    // onDialogueWasPressed = false;
    // speechBubbleEuphText.text = euphemiaTexts[0];
    // yield return new WaitUntil(() => onDialogueWasPressed);
    private void ContinueDialogue()
    {
        TMP_Text currentText = speechBubbleEuph.activeInHierarchy ? speechBubbleEuphText : speechBubbleGenText;

        // Während der Text noch erscheint, keinen Dialog überspringen.
        if (currentText.TryGetComponent<TMPWriter>(out var writer) && writer.IsWriting)
        {
            return;
        }

        onDialogueWasPressed = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        demendManger.EndTutorial();
        if (inputBlocker.raycastTarget)
        {
            worldHighlight.RemoveHighlight();
            restriction.RemoveRestriction();
            swipeLeft.SetActive(false);
            swipeRight.SetActive(false);
            UnblockInput();
        }

        weiterButton.onClick.RemoveListener(ContinueDialogue);
        weiterButtonGeneral.onClick.RemoveListener(ContinueDialogue);

        buildingUI.OnBuildingMenueOpened -= BuildingMenuOpened;
        buildingUI.OnBuildingSelected -= BuildingSelected;
        placement.OnBuildingPlaced -= BuildingPlaced;
        placement.OnBreakUpBuilding -= BuildingCancelled;
        rotation.OnSegmentRotated -= SegmentRotated;
        storageUI.OnStorageOpened -= StorageOpened;
        targetSelection.OnTargetSelectionStarted -= TargetSelectionStarted;
        cartManager.OnCartAssigned -= CartAssigned;
        cartManager.OnAssignmentChanged -= AssignmentChanged;
        buildingUI.OnNextRoundPressed -= NextRoundPressed;
        roundManager.OnRoundEnded -= RoundEnded;
        demendUI.OnDemandClosed -= DemandClosed;
        demendUI.OnDemandOverviewOpend -= DemandOverviewOpened;
        demendManger.OnDemandCompleted -= DemandCompleted;
        demendManger.OnDemandDeferred -= DemandDeferred;
        barometer.OnBarometerFinished -= BarometerFinished;
    }
}
