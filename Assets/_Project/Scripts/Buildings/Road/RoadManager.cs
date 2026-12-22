using NUnit.Framework;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    private enum BuildingState
    {
        IDLE,
        PLACING, 
        DRAGING,
        CONFIRMING
    }

    [SerializeField] private GridManager grid;
    [SerializeField] private Segment segment;
    [SerializeField] private InputManager input; 
    [SerializeField] private BuildingUI buildingUI;
    [SerializeField] private BuildingPlacement placement;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Material material;
    private MeshCollider meshCollider;
    
    
    private RoadDirection roadDirection;
    private BuildingModel currentBuilding;
    private BuildingState currentBuildingState;

    private Vector2Int startPos; 
    private Vector2Int endPosition;
    private Vector2Int constructionDirection;

    public Dictionary<Vector2Int, BuildingModel> previews = new Dictionary<Vector2Int, BuildingModel>();
    private List<Vector2Int> cells = new List<Vector2Int>();
    private HashSet<RoadConnection> previewAffectRoads = new HashSet<RoadConnection>();
   

    public void OnEnable()
    {
        buildingUI.OnBuildingSelected += OnRoadStartBuilding;
        input.OnFingerBegan += OnArrowTouchStart;
        input.OnFingerMoved += OnArrowDragged;
        input.OnFingerEnded += OnArrowRelease;
        placement.OnBreakUpBuilding += ClearPreviews;
    }

    public void Awake()
    {
        currentBuildingState = BuildingState.IDLE;
    }
  
    void Update()
    {
        switch (currentBuildingState)
        {
            case BuildingState.IDLE:
                break;

            case BuildingState.PLACING:
                GetStartPosition();
                break;

            case BuildingState.DRAGING:
                break;

            case BuildingState.CONFIRMING:
                break;
        }
    }

    private void OnRoadStartBuilding(BuildingModel road) //Wenn ein Weg ausgewählt wird, dann event Triggern und State aktualisieren
    {
        ClearPreviews();
        currentBuilding = road;


        if (currentBuilding.BuildingData.type == BuildingData.BuildingType.ROAD)
        {
            placement.placementHandler = PlaceRoads;
            currentBuildingState = BuildingState.PLACING;
        }
        
    }

    private void GetStartPosition() //aktuelles Grid holen, sowie die GridKoordinaten der Preview. Dann prüfen ob Zelle bebaubar ist und obs eine Straße ist. Wenn ja pfeile Aktivieren
    {
        if (placement.currentPreview == null)
        {
            return;
        }


        grid = placement.grid;
        meshCollider = placement.meshCollider;
        roadDirection = placement.currentPreview.GetComponent<RoadDirection>();
        (int x, int z) = grid.WorldToGridPosition(placement.currentPreview.transform.position);
        if (grid.CanBuild(placement.currentPreview.GetAllBuildingPositions()) == true && placement.currentPreview.BuildingData.type == BuildingData.BuildingType.ROAD)
        {
            CreateArrows(x, z);
            UpdateRoadConnection();
        }
        else
        {
            roadDirection.DeactivateArrows();
            ResetPreviewConnection();
        }

    }

    private void CreateArrows(int x, int z) //Nachbarn der aktuellen Zelle suchen und prüfen ob die nachbarn bebaut werden können oder nicht. Wenn ja pfeil anzeigen wenn nein nicht 
    {
        Vector2Int startPos = new Vector2Int(x, z);
        List <Vector2Int> neighborCells = new List<Vector2Int>();

        Vector2Int rightNeighbor = new Vector2Int(x + 1, z);
        Vector2Int upperNeighbor = new Vector2Int(x, z+1);

        Vector2Int leftNeighbor = new Vector2Int (x -1, z);
        Vector2Int downNeighbor = new Vector2Int (x, z - 1);

        neighborCells.Add(rightNeighbor);
        neighborCells.Add(upperNeighbor);
        neighborCells.Add(leftNeighbor);
        neighborCells.Add(downNeighbor);

        

        foreach (Vector2Int neighbors in neighborCells)
        {
            List <Vector3> neighborPositions = new List<Vector3> ();
            Vector3 neighborPos = grid.GridToWorldCenterPosition(neighbors.x, neighbors.y);
            neighborPositions.Add(neighborPos);

            Vector2Int direction = neighbors - startPos;

            roadDirection.GetDirection(direction, grid.CanBuild(neighborPositions));
            
        }
    }

    public void OnArrowTouchStart(Vector2 pos) //Prüfen welcher Pfeil getroffen wurde und dann seine Richtung speichern
    {
        if (currentBuildingState != BuildingState.PLACING)
        {
            return;
        }

        if (placement.currentPreview == null)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(pos);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(placement.currentPreview.transform) == true)
            {
               if (hit.collider.gameObject.TryGetComponent<ArrowDirection>(out ArrowDirection arrowDirection))
               {
                    placement.LockDragging(false);
                    constructionDirection = arrowDirection.direction;
                    int x = grid.WorldToGridPosition(placement.currentPreview.transform.position).x;
                    int z = grid.WorldToGridPosition(placement.currentPreview.transform.position).z;
                    startPos = new Vector2Int(x, z);

                    cells.Clear();
                    UpdatePreview(cells);

                    currentBuildingState = BuildingState.DRAGING;
                    
                    break;
               }
            }
        }  
    }

    public void OnArrowDragged(Vector2 pos) //Jede Zelle über die Gedraggd wurde im Grid ermitteln und dann die Strecke berechnen
    {
        if (currentBuildingState != BuildingState.DRAGING)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(pos);

        if (meshCollider.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
        {
            (int x, int z) = grid.WorldToGridPosition(hitInfo.point);

            if (currentBuildingState == BuildingState.DRAGING)
            {
                DistanceCalculation(x, z);
            }
        }
    }

    public void OnArrowRelease(Vector2 pos)
    {
        if (currentBuildingState != BuildingState.DRAGING)
        {
            return;
        }

        if (cells.Count == 0)
        {
            placement.LockDragging(true);
            currentBuildingState = BuildingState.PLACING;
            return;
        }

        currentBuildingState = BuildingState.CONFIRMING;
        
    }

    public void DistanceCalculation(int x, int z) //Berechnet die Distance zwischen der StartZelle und der aktuellen letzten Zelle. So lassen sich alle Zellen bestimmen über die Gedragt wird
    {
       endPosition = new Vector2Int(x, z);

        if (endPosition == startPos)
        {
            cells.Clear();
            UpdatePreview(cells);
            return;
        }

        int index = cells.IndexOf(endPosition);

        if (index >= 0)
        {
            cells.RemoveRange(index + 1, cells.Count - index - 1);
            UpdatePreview(cells);
            return;
        }

        Vector2Int lastCell = startPos;

        if (cells.Count > 0)
        {
            lastCell = cells[cells.Count - 1];
        }

        Vector2Int difference = endPosition - lastCell;

        if (Mathf.Abs(difference.x) + Mathf.Abs(difference.y) != 1)
        {
            return;
        }

        if (cells.Count == 0 && difference != constructionDirection)
        {
            return;
        }

        Vector3 worldPos = grid.GridToWorldCenterPosition(endPosition.x, endPosition.y);

        List <Vector3> positions = new List<Vector3> { worldPos };

        if (grid.CanBuild(positions) == false)
        {
            return;
        }

        cells.Add(endPosition);
        UpdatePreview(cells);
    }

    public void UpdatePreview(List<Vector2Int> markedCells)
    {
        List<Vector2Int> cellsToRemove = new List<Vector2Int>();

        foreach(var entry in previews)
        {
            if (markedCells.Contains(entry.Key) == false)
            {
                cellsToRemove.Add(entry.Key);
            }
        }

        foreach (Vector2Int cell in cellsToRemove)
        {
            BuildingModel preview = previews[cell];

            if (preview != null)
            {
                preview.gameObject.SetActive(false);
                Destroy(preview.gameObject);
            }

            previews.Remove(cell);
        }

        foreach(Vector2Int cell in markedCells)
        {
            if (previews.ContainsKey(cell) == true)
            {
                continue;
            }

            Vector3 worldPos = grid.GridToWorldCenterPosition(cell.x, cell.y);
            BuildingModel preview = Instantiate(currentBuilding, worldPos, grid.transform.rotation, placement.currentPreview.transform.parent);

            preview.BeginPreview();
            preview.SetPreviewMaterial(material);

            if (preview.TryGetComponent<RoadDirection>(out var arrows) == true)
            {
                arrows.DeactivateArrows();
            }

            previews.Add(cell, preview);
        }
        placement.placementCount = previews.Count +1;
        UpdateRoadConnection();
    }

    private void ClearPreviews()
    {
        ResetPreviewConnection();

        foreach (var key in new List<Vector2Int>(previews.Keys))
        {
            BuildingModel preview = previews[key];
            preview.gameObject.SetActive(false);
            Destroy(preview.gameObject);
        }

        previews.Clear();
        cells.Clear();
        currentBuildingState = BuildingState.IDLE;
        placement.LockDragging(true);
        placement.placementHandler = null;
        placement.placementCount = 1;
    }

    public bool PlaceRoads(SegmentStorage storage)
    {
        if(placement.currentPreview == null)
        {
            return false;
        }

        List<BuildingModel> roads = new List<BuildingModel> { placement.currentPreview};

        roads.AddRange(previews.Values);

        foreach(BuildingModel road in roads)
        {
            if (road == null || grid.CanBuild(road.GetAllBuildingPositions()) == false)
            {
                return false;
            }
        }

        foreach(BuildingModel road in roads)
        {
            if (road.CompletePlacement(grid, storage) == false)
            {
                return false;
            }

            if(road.TryGetComponent<RoadDirection>(out var arrows))
            {
                arrows.DeactivateArrows();
            }
        }

        UpdatePlacedRoadConnections(roads, new List<Vector2Int>());
        previews.Clear();
        cells.Clear();
        currentBuildingState = BuildingState.IDLE;

        placement.placementHandler = null;
        placement.placementCount = 1;

        return true;
    }

    private void UpdateRoadConnection()
    {
        if (placement.currentPreview == null)
        {
            return;
        }

        List <BuildingModel> roads = new List<BuildingModel> { placement.currentPreview };

        roads.AddRange(previews.Values);
        List<Vector2Int> markedCells = new List<Vector2Int>(cells);

        (int x, int z) = grid.WorldToGridPosition(placement.currentPreview.transform.position);

        markedCells.Add(new Vector2Int(x, z));

        UpdatePlacedRoadConnections(roads, markedCells);
       
    }

    private void UpdatePlacedRoadConnections(List<BuildingModel> roads, List<Vector2Int> markedCells)
    {
        ResetPreviewConnection();

        foreach (BuildingModel road in roads)
        {
            if (road.TryGetComponent<RoadConnection>(out var roadConnection))
            {
                roadConnection.UpadeteConnections(grid, markedCells);
            }

            (int x, int z) = grid.WorldToGridPosition(road.transform.position);

            Vector2Int[] neighbors = { new Vector2Int(x + 1, z), new Vector2Int(x - 1, z), new Vector2Int(x, z + 1), new Vector2Int(x, z - 1) };

            foreach (Vector2Int cell in neighbors)
            {
                BuildingModel building = grid.GetBuilding(cell.x, cell.y);

                if (building == null || building.BuildingData.type != BuildingData.BuildingType.ROAD)
                {
                    continue;
                }

                if (building.TryGetComponent<RoadConnection>(out var connection))
                {
                    connection.UpadeteConnections(grid, markedCells);

                    if (markedCells.Count > 0)
                    {
                        previewAffectRoads.Add(connection);
                    }
                }
            }
        }
    }

    private void ResetPreviewConnection()
    {
        List <Vector2Int> markedCells = new List<Vector2Int>();

        foreach (RoadConnection connection in previewAffectRoads)
        {
            if (connection != null)
            {
                connection.UpadeteConnections(grid, markedCells);
            }
        }

        previewAffectRoads.Clear();
    }

    public void OnDisable()
    {
        buildingUI.OnBuildingSelected -= OnRoadStartBuilding;
        input.OnFingerMoved -= OnArrowDragged;
        input.OnFingerBegan -= OnArrowTouchStart;
        input.OnFingerEnded -= OnArrowRelease;
        placement.OnBreakUpBuilding -= ClearPreviews;

        ClearPreviews();
    }


}
