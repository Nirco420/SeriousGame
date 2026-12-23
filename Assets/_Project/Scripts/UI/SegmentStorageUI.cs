using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;
using System;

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
    public Button SecondCart => cartSlot2;

    [SerializeField] private Sprite slotEmpty;
    [SerializeField] private Sprite slotFull;
    [SerializeField] private RoadPathFinder pathFinder;
    [SerializeField] private CreatePath createPath;

    [SerializeField] private TextMeshProUGUI cartSlot1Target;
    [SerializeField] private TextMeshProUGUI cartSlot2Target;
    [SerializeField] private TextMeshProUGUI cartSlot3Target;

    private SegmentStorage segmentStorage;
    private int cartSlot;
    private TransportTargetSelection targetSelection;

    public event Action<SegmentStorage> OnStorageOpened;

    private void Awake()
    {
        targetSelection = cartManager.GetComponent<TransportTargetSelection>();
    }

    public void OnEnable()
    {
        inputManager.OnTap += OpenUI;
        cartManager.OnAssignmentChanged += OnAssignmentChanged;
        targetSelection.OnTargetSelected += OnTargetSelected;
    }

    public void Start()
    {
        closeButton.onClick.AddListener(CloseUI);
        cartSlot1.onClick.AddListener(() => ToggleCart(1));
        cartSlot2.onClick.AddListener(() => ToggleCart(2));
        cartSlot3.onClick.AddListener(() => ToggleCart(3));
    }

    public void OpenUI(Vector2 pos) //Öffnet die UI und Instanziert die Werte
    {
        if(targetSelection.isSelecting == true || targetSelection.selectionEndFrame == Time.frameCount)
        {
            return;
        }

        // Wenn das Panel geöffnet ist und außerhalb geklickt wird
        // Von Ben am 23.12 hinzugefügt
        if (segmentStorageUi.activeInHierarchy)
        {
            if (IsClickInsidePanel(pos))
            {
                return;
            }

            CloseUI();
        }

        SegmentStorage storage = GetStorageAtPosition(pos);

        if (storage == null)
        {
            return;
        }
        cartSlot = 0;
        segmentStorage = storage;


        resourceImage.sprite = segmentStorage.storedResource.icon;
        amountText.text = segmentStorage.currentAmount + " / " + segmentStorage.maxCapacity;

        Vector3 position = mainCamera.WorldToScreenPoint(segmentStorage.transform.position);
        float canvasScale = segmentStorageUi.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
        segmentStorageUi.transform.position = position + new Vector3(panelOffset.x * canvasScale, panelOffset.y * canvasScale, -position.z);

        RefreshCartButtons();
        segmentStorageUi.SetActive(true);
        PositionPanel();

        OnStorageOpened?.Invoke(segmentStorage);
    }

    public void CloseUI() //Schliest die UI wieder
    {
        cartSlot = 0;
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
            cartSlot = 0;
            cartManager.RemoveCart(segmentStorage, slot);
            RefreshCartButtons();
            return;
        }

        if (cartManager.availableCarts <= 0)
        {
            return;
        }

        cartSlot = slot;

        if (targetSelection.StartTargetSelection(segmentStorage) == true)
        {
            segmentStorageUi.SetActive(false);
        }
        else
        {
            cartSlot = 0;
        }
    }

    private void OnTargetSelected(TransportTarget target)
    {
        if (cartSlot == 0 || segmentStorage == null)
        {
            return;
        }

        if (target == null || target.isActiveAndEnabled == false || target.AcessPoint == null || target.ownerSegment != segmentStorage.Segment)
        {
            cartSlot = 0;
            return;
        }

        Vector3 startPosition = segmentStorage.StartPoint.position;
        Vector3 targetPosition = target.AcessPoint.position;

        List<Vector3> worldPath = pathFinder.CreateWorldRoute(segmentStorage.Grid, startPosition, targetPosition);

        SplineContainer spline = createPath.CreateSpline(worldPath, segmentStorage.Grid, startPosition, targetPosition);

        if (spline == null)
        {
            Debug.Log("Für dieses Ziel konnte keine Spline erzeugt werden");
            return;
        }

        CartAssignment assignment = new CartAssignment(target, spline);

        if (cartManager.AssignCart(segmentStorage, cartSlot, assignment) == false)
        {
            Destroy(spline.gameObject);
            Debug.Log("Der Wagen konnte nicht zugewiesen werden");
            return;
        }
        targetSelection.EndTargetSelection();
        cartSlot = 0;
        RefreshCartButtons();

        segmentStorageUi.SetActive(true);
        PositionPanel();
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
        cartSlot = 0;
        inputManager.OnTap -= OpenUI;
        cartManager.OnAssignmentChanged -= OnAssignmentChanged;
        targetSelection.OnTargetSelected -= OnTargetSelected;
    }

    //wurde von Ben am 23.12 hinzugefügt
    private bool IsClickInsidePanel(Vector2 screenPosition)
    {
        if (segmentStorageUi == null ||
            !segmentStorageUi.activeInHierarchy)
        {
            return false;
        }

        RectTransform panelRect =
            segmentStorageUi.GetComponent<RectTransform>();

        if (panelRect == null)
        {
            return false;
        }

        Canvas canvas =
            segmentStorageUi.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (canvas != null &&
            canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.rootCanvas.worldCamera;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(
            panelRect,
            screenPosition,
            uiCamera
        );
    }
}

