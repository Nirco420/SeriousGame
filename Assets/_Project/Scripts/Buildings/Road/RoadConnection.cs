using NUnit.Framework;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class RoadConnection : MonoBehaviour
{
    private Mesh currentMesh;

    private Mesh onePiece;
    private Mesh endPiece;
    private Mesh straight;
    private Mesh curve;
    private Mesh tintersection;
    private Mesh intersection;


    private BuildingGridCell cell;
    private RoadManager roadManager;
    private GridManager grid;

    private bool rightConnected;
    private bool leftConnected;
    private bool upperConnected;
    private bool downConnected;


    public void UpadeteConnections(GridManager grid, List<Vector2Int> markedCells)
    {
        (int x, int z) = grid.WorldToGridPosition(transform.position);

         rightConnected = HasRoad(grid, markedCells, new Vector2Int (x+1, z));
         leftConnected = HasRoad(grid, markedCells, new Vector2Int(x - 1, z));
         upperConnected = HasRoad(grid, markedCells, new Vector2Int(x, z + 1));
         downConnected = HasRoad(grid, markedCells, new Vector2Int(x, z - 1));

        List <bool> connections = new List<bool> { rightConnected, leftConnected, upperConnected, downConnected };
        int neighborsCount = 0;

        foreach (bool connection in connections)
        {
            if (connection == true)
            {
                neighborsCount++;
            }
        }

        UpadateModel(neighborsCount);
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

    public void UpadateModel(int connectionCount)
    {
        switch (connectionCount)
        {
            case 0:
                break;

            case 1:
                break;

            case 2:
                break;

            case 3:
                break;

            case 4:
                break;
        }
    }
}
