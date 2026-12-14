using NUnit.Framework;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class RoadConnection : MonoBehaviour
{
    private Mesh currentMesh;

    [SerializeField] private Mesh onePiece;
    [SerializeField] private Mesh endPiece;
    [SerializeField] private Mesh straight;
    [SerializeField] private Mesh curve;
    [SerializeField] private Mesh tintersection;
    [SerializeField] private Mesh intersection;

    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private Transform roatationPivot;


    private BuildingGridCell cell;
    private RoadManager roadManager;

    private bool rightConnected;
    private bool leftConnected;
    private bool upperConnected;
    private bool downConnected;


    private HashSet<Vector2Int> entranceDirections = new HashSet<Vector2Int>();


    public void UpadeteConnections(GridManager grid, List<Vector2Int> markedCells)
    {
        (int x, int z) = grid.WorldToGridPosition(transform.position);

         rightConnected = entranceDirections.Contains (Vector2Int.right) || HasRoad(grid, markedCells, new Vector2Int (x+1, z));
         leftConnected = entranceDirections.Contains (Vector2Int.left) || HasRoad(grid, markedCells, new Vector2Int(x - 1, z));
         upperConnected = entranceDirections.Contains (Vector2Int.up) || HasRoad(grid, markedCells, new Vector2Int(x, z + 1));
         downConnected = entranceDirections.Contains(Vector2Int.down) || HasRoad(grid, markedCells, new Vector2Int(x, z - 1));

        List <bool> connections = new List<bool> { rightConnected, leftConnected, upperConnected, downConnected };
        int neighborsCount = 0;

        foreach (bool connection in connections)
        {
            if (connection == true)
            {
                neighborsCount++;
            }
        }

        UpdateModel(neighborsCount, grid);
    }

    public void UpdateRoadAndNeighbors(GridManager grid, Vector2Int previewDirection = default)
    {
        List<Vector2Int> markedCells = new List<Vector2Int>();

        (int x, int z) = grid.WorldToGridPosition(transform.position);

        Vector2Int roadCell = new Vector2Int(x, z);

        if (previewDirection != Vector2Int.zero)
        {
            markedCells.Add(roadCell + previewDirection);
        }

        UpadeteConnections(grid, markedCells);

        markedCells.Clear();

        if (previewDirection != Vector2Int.zero)
        {
            markedCells.Add(roadCell);
        }

        Vector2Int[] neighbors =
        {
        new Vector2Int(x + 1, z),
        new Vector2Int(x - 1, z),
        new Vector2Int(x, z + 1),
        new Vector2Int(x, z - 1)
    };

        foreach (Vector2Int cell in neighbors)
        {
            BuildingModel building = grid.GetBuilding(cell.x, cell.y);

            if (building == null ||
                building.BuildingData.type != BuildingData.BuildingType.ROAD)
            {
                continue;
            }

            if (building.TryGetComponent<RoadConnection>(out var connection))
            {
                connection.UpadeteConnections(grid, markedCells);
            }
        }
    }

    private bool HasRoad(GridManager grid, List<Vector2Int> markedCells, Vector2Int currentCellPosition)
    {
        if (markedCells.Contains(currentCellPosition) == true) 
        {
            return true;
        }

        BuildingModel building = grid.GetBuilding(currentCellPosition.x, currentCellPosition.y);

        if (building == null)
        {
            return false;
        }

        return building.BuildingData.type == BuildingData.BuildingType.ROAD;
        
    }

    private void UpdateModel(int connectionCount, GridManager grid)
    {
        float angle = 0f;

        switch (connectionCount)
        {
            case 0:

                currentMesh = onePiece;

                break;

            case 1:

                currentMesh = endPiece;

                if (leftConnected == true)
                {
                    angle = 0f;
                }
                else if (upperConnected == true)
                {
                    angle = 90f;
                }
                else if(rightConnected == true)
                {
                    angle = 180f;
                }
                else if(downConnected == true)
                {
                    angle = 270f;
                }

                    break;

            case 2:
               if (rightConnected == true && leftConnected == true)
               {
                    currentMesh = straight;
                    angle = 0f;
               }
               else if(upperConnected == true && downConnected == true)
               {
                    currentMesh = straight;
                    angle = 90f;
               }
               else
               {
                    currentMesh = curve;

                    if (rightConnected == true && upperConnected == true)
                    {
                        angle = 0f;
                    }
                    else if (rightConnected == true && downConnected == true)
                    {
                        angle = 90f;
                    }
                    else if (leftConnected == true && downConnected == true)
                    {
                        angle = 180f;
                    }
                    else if (leftConnected == true && upperConnected == true)
                    {
                        angle = 270f;
                    }
               }

                    break;

            case 3:

                currentMesh = tintersection;

                if (downConnected == false) 
                {
                    angle = 0f;
                }
                else if (leftConnected == false)
                {
                    angle = 90f;
                }
                else if (upperConnected == false)
                {
                    angle = 180f;
                }
                else if (rightConnected == false)
                {
                    angle = 270f;
                } 

                    break;

            case 4:
                currentMesh = intersection;
                break;
        }
        meshFilter.sharedMesh = currentMesh;
        // Einzelstücke behalten ihre Ausrichtung am Gebäude. Anschlüsse folgen dem Grid.
        roatationPivot.rotation = connectionCount == 0
            ? transform.rotation
            : grid.transform.rotation * Quaternion.Euler(0f, angle, 0f);
    }

    public void SetEntranceDirection(Vector2Int direction)
    {
        entranceDirections.Add(direction);
    }
}


