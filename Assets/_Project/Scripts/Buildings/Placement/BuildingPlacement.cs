using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildingPlacement : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private BuildingUI buildingUI;
    [SerializeField] private Material positive;
    [SerializeField] private Material negative;
    [SerializeField] private MainStorrage mainStorrage;
    [SerializeField] private SegmentRotation segmentRotation;

    [SerializeField] private GameObject placementPanel;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button rotateButton; 
    [SerializeField] private BuildingModel roadPrefab;
    [SerializeField] private TutorialBuildingRestriction restriction;

    public BuildingModel currentPreview {  get; private set; }
    private ResourceData buildingResource;
    private bool isDragging;
    public GridManager grid {  get; private set; }
    public MeshCollider meshCollider { get; private set; }
    private SegmentStorage segmentStorage;

    public bool isPlacing => currentPreview != null;
    private bool lockDragging = true;

    public event Action OnBreakUpBuilding;
    public event Action<BuildingModel> OnBuildingPlaced;

    public Func<SegmentStorage, bool> placementHandler;
    public int placementCount = 1;

    private BuildingModel roadPreview;
    private RoadConnection previewConnection;
    private Vector2Int previousRoadCell;
    private Vector2Int previousEntranceDirection;

    public void Start()
    {
        confirmButton.onClick.AddListener(PlaceBuilding);
        cancelButton.onClick.AddListener(CanclePlacement);
        rotateButton.onClick.AddListener(RotatePreview);
    }

    private void OnEnable() //BuildingPlacement als Empfänger hinzufügen
    {
        inputManager.OnFingerMoved += OnTouchMoved;
        inputManager.OnFingerBegan += OnTouchBegan;
        inputManager.OnFingerEnded += OnTouchEnded;
        buildingUI.OnBuildingSelected += GetSelectedBuilding;
    }

    private void Update() //Pro Frame wird geprüft, ob eine Preview existiert, ob sie mind eine ShepUnit hat und alle Zellen darunter bebaubar sind
    {
        if (currentPreview == null)
        {
            return;
        }

        //UI an der Gebäudeposition platzieren
        Vector3 position = mainCamera.WorldToScreenPoint(currentPreview.transform.position);
        placementPanel.transform.position = new Vector3(position.x, position.y, 0f);

        bool canBuild = CanPlacePreview(); //Bool speichern um Buttons darüber zu steuern
        
        BuildingData data = currentPreview.BuildingData;

        canBuild = canBuild && mainStorrage.HasResources(data.cost * placementCount, data.costResource);

        confirmButton.interactable = canBuild;

        if (canBuild == true)
        {
            currentPreview.SetPreviewMaterial(positive);
        }
        else
        {
            currentPreview.SetPreviewMaterial(negative);
        }

        UpdateRoadPreview(canBuild);
    }

    private bool CanPlacePreview()
    {
        List<Vector3> positions = currentPreview.GetAllBuildingPositions();

        if (restriction != null && !restriction.CanBuild(grid, positions))
        {
            return false;
        }

        if (currentPreview.TryGetComponent<ResourceProduction>(out _))
        {
            if (currentPreview.TryGetRoadAccess(grid, out Vector2Int roadCell, out _) == false)
            {
                return false;
            }

            if (restriction != null && !restriction.IsRoadCellAllowed(roadCell))
            {
                return false;
            }

            foreach (Vector3 position in positions)
            {
                (int x, int z) = grid.WorldToGridPosition(position);

                if (x == roadCell.x && z == roadCell.y)
                {
                    return false;
                }
            }

            BuildingModel existingBuilding = grid.GetBuilding(roadCell.x, roadCell.y);

            if (existingBuilding != null)
            {
                if (existingBuilding.BuildingData.type != BuildingData.BuildingType.ROAD)
                {
                    return false;
                }
            }
            else
            {
                Vector3 roadPosition = grid.GridToWorldCenterPosition(roadCell.x, roadCell.y);

                positions.Add(roadPosition);
            }
        }

        return grid.CanBuild(positions);
    }

    private void UpdateRoadPreview(bool canBuild)
    {
        if (currentPreview.TryGetComponent<ResourceProduction>(out _) == false)
        {
            return;
        }

        if (currentPreview.TryGetRoadAccess(grid, out Vector2Int roadCell,
            out Vector2Int entranceDirection) == false)
        {
            ClearRoadPreview();
            return;
        }

        if (previewConnection != null &&
            previousRoadCell == roadCell &&
            previousEntranceDirection == entranceDirection)
        {
            if (roadPreview != null && roadPreview.gameObject.activeSelf)
            {
                roadPreview.SetPreviewMaterial(canBuild ? positive : negative);
            }

            return;
        }

        ResetRoadPreviewConnection();

        previousRoadCell = roadCell;
        previousEntranceDirection = entranceDirection;

        BuildingModel existingBuilding =
            grid.GetBuilding(roadCell.x, roadCell.y);

        if (existingBuilding != null)
        {
            if (roadPreview != null)
            {
                roadPreview.gameObject.SetActive(false);
            }

            if (existingBuilding.BuildingData.type != BuildingData.BuildingType.ROAD)
            {
                return;
            }

            previewConnection = existingBuilding.GetComponent<RoadConnection>();
        }
        else
        {
            Vector3 roadPosition =
                grid.GridToWorldCenterPosition(roadCell.x, roadCell.y);

            if (roadPreview == null)
            {
                roadPreview = Instantiate(roadPrefab, roadPosition,
                    grid.transform.rotation, currentPreview.transform.parent);

                roadPreview.BeginPreview();
                roadPreview.GetComponent<RoadDirection>().DeactivateArrows();
            }

            roadPreview.transform.position = roadPosition;
            roadPreview.gameObject.SetActive(true);
            roadPreview.SetPreviewMaterial(canBuild ? positive : negative);

            previewConnection = roadPreview.GetComponent<RoadConnection>();
        }

        previewConnection.UpdateRoadAndNeighbors(grid, entranceDirection);
    }

    private bool PlaceResourceBuilding()
    {
        ResetRoadPreviewConnection();
        UpdateRoadPreview(true);

        if (previewConnection == null)
        {
            return false;
        }

        bool createRoad = roadPreview != null &&
                          roadPreview.gameObject.activeSelf;

        if (createRoad)
        {
            if (roadPreview.CompletePlacement(grid, segmentStorage) == false)
            {
                return false;
            }
        }

        if (currentPreview.CompletePlacement(grid, segmentStorage) == false)
        {
            return false;
        }

        previewConnection.SetEntranceDirection(previousEntranceDirection);
        previewConnection.UpdateRoadAndNeighbors(grid);

        if (createRoad)
        {
            roadPreview = null;
        }

        previewConnection = null;

        // Tutorial-Baubeschränkung aufheben
        if (restriction != null)
        {
            restriction.RemoveRestriction();
        }

        return true;
    }

    private void ResetRoadPreviewConnection()
    {
        if (previewConnection != null)
        {
            previewConnection.UpdateRoadAndNeighbors(grid);
            previewConnection = null;
        }
    }

    private void ClearRoadPreview()
    {
        ResetRoadPreviewConnection();
        if (roadPreview != null)
        {
            roadPreview.gameObject.SetActive(false);
            Destroy(roadPreview.gameObject);
            roadPreview = null;
        }
    }

    private void CanclePlacement() //Bricht den Bau vorgang ab und schliest die UI
    {
        OnBreakUpBuilding?.Invoke();
        ClearPreview();
        buildingUI.BuildingFinished();
    }

    private void RotatePreview() //Dreht das Parent-Objekt 
    {
        if(currentPreview == null)
        {
            return;
        }

        currentPreview.Rotate(90f); 
    }

    public void OnTouchBegan(Vector2 pos) //Erzeugt einen Ray von der Camera zum Objekt. Wenn einer der Objektcollider getroffen wurde, dann treffer position übergeben
    {
        isDragging = false;

        if (lockDragging == false)
        {
            return;
        }

        if (currentPreview == null)
        {
            return;
        }

        //Da collider hinter Button geprüft werden und die Platzierung dann nicht gescheid Funktioniert diese Prüfung. 
        if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)confirmButton.transform, pos, null) || RectTransformUtility.RectangleContainsScreenPoint((RectTransform)cancelButton.transform, pos, null) ||RectTransformUtility.RectangleContainsScreenPoint((RectTransform)rotateButton.transform, pos, null))
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(pos);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(currentPreview.transform))
            {
                isDragging = true;
                break;
            }
        }
    }

    public void OnTouchMoved(Vector2 pos) //Ein Ray von der camera zur Fingerposition erzeugen, wenn der MeshCollider der Baufläche getroffen wird, den Trefferpunkt in GridKoordinaten umrechen. Das Objekt dann auf diese GridKoordianten setzen
    {
        if (lockDragging == false)
        {
            return;
        }

        if (currentPreview == null || isDragging == false)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(pos);
        if (meshCollider.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
        {
            (int x, int z) = grid.WorldToGridPosition(hitInfo.point);
            currentPreview.transform.position = grid.GridToWorldCenterPosition(x, z);
        }
    }

    public void OnTouchEnded(Vector2 pos) //Beendet den ToucInput
    {
        isDragging = false;
    }

    public void GetSelectedBuilding(BuildingModel buildingPrefab)//Erzeugt das Gebäude mit den richtigen Gebäudedaten, erstmal nur als Vorschau
    {
        if (segmentRotation.isRotating == true)
        {
            return;
        }

        ClearPreview();
        Segment segment = segmentRotation.currentSegment;

        grid = segment.grid;
        meshCollider = segment.surface;
        segmentStorage = segment.segmentStorage;

        Vector3 spawnPosition = grid.GridToWorldCenterPosition(8, 9);

        currentPreview = Instantiate(buildingPrefab, spawnPosition, grid.transform.rotation);

        currentPreview.transform.SetParent(segment.buildingParents, true);
        currentPreview.BeginPreview();
        placementPanel.SetActive(true);
    }

    public void PlaceBuilding()//Hier wird das gebäude platziert, es werden nochmal alle Zellen geprüft und wenn diese frei sind, durch das Building belegt. Alle werte werden dann wieder zurückgesetzt
    {
        if(currentPreview == null)
        {
            return;
        }

        if (CanPlacePreview() == false)
        {
            return;
        }

        BuildingData data = currentPreview.BuildingData;
        int totalCost = data.cost * placementCount;

        if (mainStorrage.HasResources(totalCost, data.costResource) == false)
        {
            return;
        }

        bool success;

        if(placementHandler  != null)
        {
            success = placementHandler(segmentStorage);
        }
        else if (currentPreview.TryGetComponent<ResourceProduction>(out _) == true)
        {
            success = PlaceResourceBuilding();
        }
        else
        {
            success = currentPreview.CompletePlacement(grid, segmentStorage);
        }

        if (success == false)
        {
            return;
        }

        TransportNetwork network = segmentStorage.Segment.GetComponent<TransportNetwork>();
        network.UpdateNetwork();

        mainStorrage.RemoveResource(totalCost, data.costResource);
        ClearRoadPreview();
        BauteileFliegenEin.Abspielen(currentPreview.gameObject); // Bauanimation „Bauteile fliegen ein“

        BuildingModel placedBulding = currentPreview;

        // Dieselbe Instanz bleibt bestehen.
        placementHandler = null;
        placementCount = 1;
        currentPreview = null;
        isDragging = false;
        buildingUI.BuildingFinished();
        placementPanel.SetActive(false);

        OnBuildingPlaced?.Invoke(placedBulding);
    }

    private void ClearPreview() //Entfernt die Vorschau bzw. das Modell bei einem Auswahlswechsel
    {
        ClearRoadPreview();
        if (currentPreview != null)
        {
            // Sofort ausblenden, da Destroy erst am Frame Ende ausgeführt wird.
            currentPreview.gameObject.SetActive(false);
            Destroy(currentPreview.gameObject);
        }

        currentPreview = null;
        isDragging = false;

        if (placementPanel != null)
        {
            placementPanel.SetActive(false);
        }
    }

    public void LockDragging(bool b)
    {
        lockDragging = b;
        isDragging = false;
    }

    private void OnDisable() //Events wieder abmelden und alle werte resetten
    {
        inputManager.OnFingerMoved -= OnTouchMoved;
        inputManager.OnFingerBegan -= OnTouchBegan;
        inputManager.OnFingerEnded -= OnTouchEnded;
        buildingUI.OnBuildingSelected -= GetSelectedBuilding;
        ClearPreview();
    }
}
