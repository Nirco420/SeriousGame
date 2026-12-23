using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingInformationUI : MonoBehaviour
{
    [Header("Building Information")]
    [SerializeField] private string buildingName;

    [TextArea(3, 6)]
    [SerializeField] private string buildingDescription;

    [SerializeField] private BuildingData buildingData;

    [Header("UI")]
    [SerializeField] private GameObject informationPanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI capacityText;
    [SerializeField] private TextMeshProUGUI productionText;
    [SerializeField] private TextMeshProUGUI assignedCartsText;
    [SerializeField] private Button closeButton;

    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private TransportTargetSelection targetSelection;
    [SerializeField] private TransportTarget transportTarget;

    [Header("Position")]
    [SerializeField] private Vector2 panelOffset = new Vector2(200f, 0f);

    private ResourceProduction resourceProduction;

    private static BuildingInformationUI currentlyOpenBuilding;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (inputManager == null)
        {
            inputManager = FindFirstObjectByType<InputManager>();
        }

        if (targetSelection == null)
        {
            targetSelection =
                FindFirstObjectByType<TransportTargetSelection>();
        }

        if (transportTarget == null)
        {
            transportTarget = GetComponent<TransportTarget>();

            if (transportTarget == null)
            {
                transportTarget =
                    GetComponentInChildren<TransportTarget>();
            }
        }

        // NEU: Ressourcenproduktion des Gebäudes suchen
        resourceProduction = GetComponent<ResourceProduction>();

        if (resourceProduction == null)
        {
            resourceProduction =
                GetComponentInChildren<ResourceProduction>();
        }

        if (informationPanel != null)
        {
            informationPanel.SetActive(false);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ClosePanel);
        }
    }

    private void OnEnable()
    {
        if (inputManager != null)
        {
            inputManager.OnTap += HandleTap;
        }
    }

    private void OnDisable()
    {
        if (inputManager != null)
        {
            inputManager.OnTap -= HandleTap;
        }

        if (currentlyOpenBuilding == this)
        {
            ClosePanel();
        }
    }

    private void OnDestroy()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(ClosePanel);
        }
    }

    private void HandleTap(Vector2 position)
    {
        // Keine Gebäudeinformationen während der Wagenzuweisung
        if (targetSelection != null)
        {
            if (targetSelection.isSelecting ||
                targetSelection.selectionEndFrame == Time.frameCount)
            {
                return;
            }
        }

        // Klick innerhalb des geöffneten Panels ignorieren
        if (currentlyOpenBuilding != null &&
            currentlyOpenBuilding.IsClickInsidePanel(position))
        {
            return;
        }

        if (mainCamera == null)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(position);

        BuildingInformationUI clickedBuilding = null;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            clickedBuilding =
                hit.collider.GetComponentInParent<BuildingInformationUI>();
        }

        if (clickedBuilding == this)
        {
            OpenPanel();
        }
        else if (currentlyOpenBuilding == this)
        {
            ClosePanel();
        }
    }

    private bool IsClickInsidePanel(Vector2 screenPosition)
    {
        if (informationPanel == null ||
            !informationPanel.activeInHierarchy)
        {
            return false;
        }

        RectTransform panelRect =
            informationPanel.GetComponent<RectTransform>();

        if (panelRect == null)
        {
            return false;
        }

        Canvas canvas =
            informationPanel.GetComponentInParent<Canvas>();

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

    public void OpenPanel()
    {
        if (informationPanel == null)
        {
            return;
        }

        // Vorheriges Panel schließen
        if (currentlyOpenBuilding != null &&
            currentlyOpenBuilding != this)
        {
            currentlyOpenBuilding.ClosePanel();
        }

        currentlyOpenBuilding = this;

        if (nameText != null)
        {
            nameText.text = buildingName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = buildingDescription;
        }

        RefreshBuildingStatistics();

        informationPanel.SetActive(true);

        PositionPanel();
    }

    public void ClosePanel()
    {
        if (informationPanel != null)
        {
            informationPanel.SetActive(false);
        }

        if (currentlyOpenBuilding == this)
        {
            currentlyOpenBuilding = null;
        }
    }

    private void RefreshBuildingStatistics()
    {
        // Gebäudedaten anzeigen
        if (buildingData != null)
        {
            // NEU: Aktueller Lagerbestand / maximale Kapazität
            if (capacityText != null)
            {
                if (resourceProduction != null)
                {
                    capacityText.text =
                        $"Kapazität: {resourceProduction.currentAmount} / {buildingData.maxStorage}";
                }
                else
                {
                    capacityText.text =
                        $"Kapazität: - / {buildingData.maxStorage}";
                }
            }

            // Produktion pro Runde
            if (productionText != null)
            {
                productionText.text =
                    $"Produktion pro Runde: {buildingData.resourceQuantity}";
            }
        }

        // Wagen zählen, die dieses Gebäude als Ziel haben
        int assignedCarts = CountAssignedCarts();

        if (assignedCartsText != null)
        {
            assignedCartsText.text =
                $"Wagen zugewiesen: {assignedCarts}";
        }
    }

    private int CountAssignedCarts()
    {
        int count = 0;

        if (transportTarget == null)
        {
            return 0;
        }

        // Alle aktiven Segmentlager finden
        SegmentStorage[] storages =
            FindObjectsByType<SegmentStorage>(
                FindObjectsSortMode.None
            );

        foreach (SegmentStorage storage in storages)
        {
            // Die drei Wagenplätze überprüfen
            for (int slot = 1; slot <= 3; slot++)
            {
                if (storage.TryGetAssignment(
                    slot,
                    out CartAssignment assignment))
                {
                    if (assignment != null &&
                        assignment.Target == transportTarget)
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    private void PositionPanel()
    {
        if (informationPanel == null || mainCamera == null)
        {
            return;
        }

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(transform.position);

        Canvas canvas =
            informationPanel.GetComponentInParent<Canvas>();

        float canvasScale = 1f;

        if (canvas != null)
        {
            canvasScale = canvas.rootCanvas.scaleFactor;
        }

        Vector3 offset = new Vector3(
            panelOffset.x * canvasScale,
            panelOffset.y * canvasScale,
            0f
        );

        informationPanel.transform.position =
            new Vector3(
                screenPosition.x + offset.x,
                screenPosition.y + offset.y,
                0f
            );
    }
}