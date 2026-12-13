using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;

public class SegmentStorageUI : MonoBehaviour
{
    [SerializeField] private GameObject segmentStorageUi;
    [SerializeField] private Image resourceImage;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Button closeButton;
    [SerializeField] private CartManager cartManager;
    [SerializeField] private Vector3 panelOffset= new Vector3(80f,0f,0f);
    

    [SerializeField] private InputManager inputManager;
    [SerializeField] private Camera mainCamera;


    [SerializeField] private Button cartSlot1;
    [SerializeField] private Button cartSlot2;
    [SerializeField] private Button cartSlot3;

    [SerializeField] private Sprite slotEmpty;
    [SerializeField] private Sprite slotFull;
    [SerializeField] private RoadPathFinder pathFinder;


    [SerializeField] private TMP_Dropdown targetTropdown;
    [SerializeField] private CreatePath createPath;

    [SerializeField] private TextMeshProUGUI cartSlot1Target;
    [SerializeField] private TextMeshProUGUI cartSlot2Target;
    [SerializeField] private TextMeshProUGUI cartSlot3Target;

    private SegmentStorage segmentStorage;
    private int cartSlot;

    private List<TransportTarget> buildings = new List<TransportTarget>();

    public void OnEnable()
    {
        inputManager.OnTap += OpenUI;
        cartManager.OnAssignmentChanged += OnAssignmentChanged;
    }

    public void Start()
    {
        closeButton.onClick.AddListener(CloseUI);
        cartSlot1.onClick.AddListener(() => ToggleCart(1));
        cartSlot2.onClick.AddListener(() => ToggleCart(2));
        cartSlot3.onClick.AddListener(() => ToggleCart(3));

        targetTropdown.onValueChanged.AddListener(OnTargetSelected);
        CloseTargetSelection();
    }

    public void OpenUI(Vector2 pos) //Öffnet die UI und Instanziert die Werte
    {
        SegmentStorage storage = GetStorageAtPosition(pos);

        if (storage == null)
        {
            return;
        }
        CloseTargetSelection();
        segmentStorage = storage;


        resourceImage.sprite = segmentStorage.storedResource.icon;
        amountText.text = segmentStorage.currentAmount + " / " + segmentStorage.maxCapacity;

        Vector3 position = mainCamera.WorldToScreenPoint(segmentStorage.transform.position);
        float canvasScale = segmentStorageUi.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
        segmentStorageUi.transform.position = position + new Vector3(panelOffset.x * canvasScale, panelOffset.y * canvasScale, -position.z);

        RefreshCartButtons();
        segmentStorageUi.SetActive(true);
        PositionPanel();
    }

    public void CloseUI() //Schliest die UI wieder
    {
        CloseTargetSelection();
        segmentStorageUi.SetActive(false);
    }

    private SegmentStorage GetStorageAtPosition(Vector2 pos) //prüft ob ein Segmentlager getroffen wurde
    {
        Ray ray = mainCamera.ScreenPointToRay(pos);

        if(Physics.Raycast(ray, out RaycastHit hitInfo) == true)
        {
            SegmentStorage storage = hitInfo.collider.GetComponentInParent<SegmentStorage>();
            return storage;
        }
        return null;
    }

    private void ToggleCart(int slot) 
    {
        if (segmentStorage == null || cartManager == null)
        {
            return;
        }

        if (segmentStorage.HasAssignment(slot))
        {
            CloseTargetSelection();
            cartManager.RemoveCart(segmentStorage, slot);
            RefreshCartButtons();
            return;
        }

        if (cartManager.availableCarts <= 0)
        {
            return;
        }

        OpenTargetSelection(slot);

    }

    private bool FillTargetOptions()
    {
        buildings.Clear();
        targetTropdown.ClearOptions();

        if (pathFinder == null || segmentStorage == null || segmentStorage.Segment == null || segmentStorage.StartPoint == null || segmentStorage.Grid == null || segmentStorage.Grid.IsReady == false)
        {
            targetTropdown.AddOptions(new List<string> { "Zielauswahl nicht verfügbar" });
            return false;
        }

        Segment segment = segmentStorage.Segment;
        GridManager grid = segmentStorage.Grid;
        Vector3 startPosition = segmentStorage.StartPoint.position;

        List<string> optionNames = new List<string> { "Ziel wählen" };

        foreach (TransportTarget target in segment.transportTargets)
        {
            if (target == null || target.isActiveAndEnabled == false)
            {
                continue;
            }

            if (target.ownerSegment != segment || target.AcessPoint == null)
            {
                continue;
            }

            if (target.GetComponent<SegmentStorage>() == segmentStorage)
            {
                continue;
            }

            List<Vector3> route = pathFinder.CreateWorldRoute(grid, startPosition, target.AcessPoint.position);

            if (route.Count == 0)
            {
                continue;
            }

            buildings.Add(target);

            string targetName = target.DisplayName;
            optionNames.Add(targetName);

            
        }

        if (buildings.Count == 0)
        {
            targetTropdown.AddOptions(new List<string> { "Keine erreichbaren Ziele" });
            return false;
        }

        targetTropdown.AddOptions(optionNames);
        return true;
    }

    private void OpenTargetSelection(int slot)
    {
        if (segmentStorage == null || cartManager == null || targetTropdown == null)
        {
            return;
        }

        if (slot < 1 || slot > 3 || segmentStorage.HasAssignment(slot) == true || cartManager.availableCarts <= 0)
        {
            return;
        }

        Button[] slotButtons = {cartSlot1,  cartSlot2, cartSlot3 };
        Button slotButton = slotButtons[slot - 1];

        if (slotButton == null)
        {
            return;
        }

        CloseTargetSelection();
        bool hasTargets = FillTargetOptions();
        cartSlot = hasTargets ? slot : 0;

        targetTropdown.SetValueWithoutNotify(0);
        targetTropdown.RefreshShownValue();
        targetTropdown.interactable = hasTargets;
        targetTropdown.gameObject.SetActive(true);

        Canvas.ForceUpdateCanvases();
        RectTransform buttonRect = (RectTransform)slotButton.transform;

        RectTransform dropdownRect = (RectTransform)targetTropdown.transform;

        dropdownRect.pivot = new Vector2(0f, 1f);
        dropdownRect.position = buttonRect.TransformPoint(new Vector3(buttonRect.rect.xMax + 12f, buttonRect.rect.yMax, 0f));

        targetTropdown.transform.SetAsLastSibling();
        if (hasTargets)
        {
            // Beim Schließen stoppt Unity die Coroutine zusammen mit dem Dropdown.
            targetTropdown.StartCoroutine(ShowTargetDropdown());
        }
    }

    private IEnumerator ShowTargetDropdown()
    {
        // TMP initialisiert seine Animation erst in Start nach dem ersten Aktivieren.
        yield return null;
        targetTropdown.Show();
    }
    
    private void OnTargetSelected(int index)
    {
        if (index <= 0 || cartSlot == 0)
        {
            return;
        }

        TransportTarget target = buildings[index - 1];

        if (target == null || target.isActiveAndEnabled == false || target.ownerSegment != segmentStorage.Segment)
        {
            CloseTargetSelection();
            return;
        }

        Vector3 startPosition = segmentStorage.StartPoint.position;
        Vector3 targetPosition = target.AcessPoint.position;

        List<Vector3> wordlPath = pathFinder.CreateWorldRoute(segmentStorage.Grid, startPosition, targetPosition);

        SplineContainer spline = createPath.CreateSpline(wordlPath, segmentStorage.Grid, startPosition, targetPosition);

        if (spline == null)
        {
            Debug.Log("Für dieses Ziel konnte keine Spline erzeugt werden");
            targetTropdown.SetValueWithoutNotify(0);
            return;
        }

        CartAssignment assignment = new CartAssignment(target, spline);

        if (cartManager.AssignCart(segmentStorage, cartSlot, assignment) == false)
        {
            Destroy(spline.gameObject);
            targetTropdown.SetValueWithoutNotify(0);
            Debug.Log("Der Wagen konnte nicht zugewiesen werden");
            return;
        }

        CloseTargetSelection();
        RefreshCartButtons();
    }

    private void CloseTargetSelection()
    {
        cartSlot = 0;
        buildings.Clear();

        if(targetTropdown == null)
        {
            return;
        }

        targetTropdown.Hide();
        targetTropdown.gameObject.SetActive(false);
        targetTropdown.ClearOptions();
    }


    private void RefreshCartButtons()
    {
        if (segmentStorage == null)
        {
            return;
        }

        RefreshCartSlot(1, cartSlot1, cartSlot1Target);
        RefreshCartSlot(2, cartSlot2, cartSlot2Target);
        RefreshCartSlot(3, cartSlot3, cartSlot3Target);
    }

    private void PositionPanel()
    {
        RectTransform panel = (RectTransform)segmentStorageUi.transform;
        float canvasScale = panel.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;

        Vector2 buildingPosition = mainCamera.WorldToScreenPoint(segmentStorage.transform.position);
        Vector2 halfSize = new Vector2(
            panel.rect.width * panel.lossyScale.x / 2f,
            panel.rect.height * panel.lossyScale.y / 2f);

        float gap = 0f * canvasScale;

        Rect area = Screen.safeArea;
        area.xMin += 10f;
        area.xMax -= 10f;
        area.yMin += 10f;
        area.yMax -= 10f;

        Vector2[] positions =
        {
        buildingPosition + new Vector2(halfSize.x + gap, 0f),
        buildingPosition - new Vector2(halfSize.x + gap, 0f),
        buildingPosition + new Vector2(0f, halfSize.y + gap),
        buildingPosition - new Vector2(0f, halfSize.y + gap)
    };

        foreach (Vector2 position in positions)
        {
            if (area.Contains(position - halfSize) &&
                area.Contains(position + halfSize))
            {
                panel.position = new Vector3(position.x, position.y, 0f);
                return;
            }
        }

        Vector2 fallback = positions[0];
        fallback.x = Mathf.Clamp(fallback.x, area.xMin + halfSize.x, area.xMax - halfSize.x);
        fallback.y = Mathf.Clamp(fallback.y, area.yMin + halfSize.y, area.yMax - halfSize.y);

        panel.position = new Vector3(fallback.x, fallback.y, 0f);
    }

    private void RefreshCartSlot(int slot, Button button, TextMeshProUGUI targetText)
    {
        bool isAssigned = segmentStorage.TryGetAssignment(slot, out CartAssignment assignment);

        button.GetComponentInChildren<Image>().sprite = isAssigned ? slotFull : slotEmpty;

        targetText.text = isAssigned ? assignment.Target.DisplayName : "";

        if(isAssigned == true && assignment.RemovalRequested == true)
        {
            targetText.text += "(endet nach Rückkerh)";
        }
    }

    private void OnAssignmentChanged(SegmentStorage storage)
    {
        if(storage == segmentStorage && segmentStorageUi.activeInHierarchy == true)
        {
            RefreshCartButtons();
        }
    }

    public void OnDisable()
    {
        CloseTargetSelection();
        inputManager.OnTap -= OpenUI;
        cartManager.OnAssignmentChanged -= OnAssignmentChanged;
    }


}
