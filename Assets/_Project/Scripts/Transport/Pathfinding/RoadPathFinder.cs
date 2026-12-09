using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class RoadPathFinder : MonoBehaviour
{
    [SerializeField] private GridManager grid;

    private Vector2Int currentCell;
    Queue<Vector2Int> checkQueue = new Queue<Vector2Int>();
    HashSet<Vector2Int> visitedCells = new HashSet<Vector2Int>();
    Dictionary<Vector2Int, Vector2Int> predecessorAssignments = new Dictionary<Vector2Int, Vector2Int>();


    public bool IsRoad(GridManager grid, Vector2Int cell) //Prüft ob auf der Zelle eine Road ist, wenn ja wird true zurückgegeben und wenn nein dann false
    {
        BuildingModel building = grid.GetBuilding(cell.x, cell.y);

        if (building != null && building.BuildingData.type == BuildingData.BuildingType.ROAD)
        {
            return true;
        }

        return false;
    }

    public bool TryGetRoadCell(GridManager grid, Vector3 worldPos,  out Vector2Int cell)
    {
        cell = default;

        if (grid == null || grid.IsReady == false)
        {
            return false;
        }

        (int x, int z) = grid.WorldToGridPosition(worldPos);

        cell = new Vector2Int(x, z);

        return IsRoad(grid, cell);
    }

    public List<Vector2Int> SearchForRoad(GridManager segmentGrid, Vector3 startPos, Vector3 targetPos) //Prüft anhand der start und Ziel position ob die nachbarn auch wege sind
    {
        ResetSearch();

        (int startX, int startZ) = segmentGrid.WorldToGridPosition(startPos);
        (int targetX, int targetZ) = segmentGrid.WorldToGridPosition(targetPos);
        List<Vector2Int> emptyRout = new List<Vector2Int>();

        if (IsRoad(segmentGrid, new Vector2Int(startX, startZ)) == false || IsRoad(segmentGrid, new Vector2Int(targetX, targetZ)) == false)
        {
            
            return emptyRout;
        }

        Vector2Int startCell = new Vector2Int(startX, startZ);
        Vector2Int targetCell = new Vector2Int(targetX, targetZ);

        checkQueue.Enqueue(startCell);
        visitedCells.Add(startCell);

        while (checkQueue.Count > 0)
        {
            Vector2Int currentCell = checkQueue.Dequeue();

            if(currentCell == targetCell)
            {
                return BuildRoute(predecessorAssignments, startCell, targetCell);
            }

            List<Vector2Int> neighbors = new List<Vector2Int>();

            Vector2Int rightNeighbor = new Vector2Int(currentCell.x + 1, currentCell.y);
            Vector2Int leftNeighbor = new Vector2Int(currentCell.x - 1, currentCell.y);
            Vector2Int upperNeighbor = new Vector2Int(currentCell.x, currentCell.y + 1);
            Vector2Int downNeighbor = new Vector2Int(currentCell.x, currentCell.y - 1);

            neighbors.Add(rightNeighbor);
            neighbors.Add(leftNeighbor);
            neighbors.Add(upperNeighbor);
            neighbors.Add(downNeighbor);

            foreach (Vector2Int neighbor in neighbors)
            {
                if (visitedCells.Contains(neighbor))
                {
                    continue;
                }

                if (IsRoad(segmentGrid, neighbor) == false)
                {
                    continue;
                }

                visitedCells.Add(neighbor);
                predecessorAssignments.Add(neighbor, currentCell);
                checkQueue.Enqueue(neighbor);
            }
        }
        return emptyRout;
    }

    public List<Vector2Int> BuildRoute(Dictionary<Vector2Int, Vector2Int> predecessorAssignments, Vector2Int startCell, Vector2Int targetCell)
    {
        List <Vector2Int> rout = new List<Vector2Int>();
        currentCell = targetCell;
        rout.Add(currentCell);

        while(currentCell != startCell)
        {
            if(predecessorAssignments.TryGetValue(currentCell, out Vector2Int cell) == true)
            {
                Vector2Int predecessorCell = cell;
                if(predecessorCell == null)
                {
                    return rout;
                }
                currentCell = predecessorCell;
                rout.Add(currentCell);
            }
            else
            {
                List<Vector2Int> emptyRout = new List<Vector2Int>();
                return emptyRout;
            }

        }

        rout.Reverse();
        return rout;
    }

    public void ResetSearch() //Resettet die Listen für eine erneute suche
    {
        checkQueue.Clear();
        visitedCells.Clear();
        predecessorAssignments.Clear();
    }

    public bool IsRouteValid(GridManager segmentGrid, List<Vector2Int> rout, Vector2Int startCell, Vector2Int targetCell)
    {
        if (rout == null || rout.Count == 0)
        {
            return false;
        }

        if (rout[0] != startCell)
        {
            return false;
        }

        if (rout[rout.Count] != targetCell)
        {
            return false;
        }

        for (int i = 0; i < rout.Count;)
        {
            currentCell = rout[i];

            if (IsRoad(segmentGrid, currentCell) == false)
            {
                return false;
            }


            if (i + 1 < rout.Count)
            {
                Vector2Int nextCell = rout[i + 1];

                int differenceX = Mathf.Abs(nextCell.x - currentCell.x);
                int differenceY = Mathf.Abs(nextCell.y - currentCell.y);

                if (differenceX + differenceY != 1)
                {
                    return false;
                }
                
            }
            i++;
        }
        return true;
    }

    public List<Vector3> BuildWorldPath(GridManager segmentGrid, List<Vector2Int> rout)
    {
        List <Vector3> worldPath = new List<Vector3>();

        if(segmentGrid == null || segmentGrid.IsReady == false)
        {
            return worldPath;
        }

        if(rout  == null || rout.Count == 0)
        {
            return worldPath;
        }

        foreach(Vector2Int road in rout)
        {
            Vector3 worldPos = segmentGrid.GridToWorldCenterPosition(road.x, road.y);
            worldPath.Add(worldPos);
        }
        return worldPath;
    }

    public List<Vector3> CreateWorldRoute(GridManager segmentGrid, Vector3 startPos, Vector3 targetPos)
    {

        if (TryGetRoadCell(segmentGrid, startPos, out Vector2Int startCell ) == false)
        {
            return new List<Vector3>();
        }
        

        if (TryGetRoadCell(segmentGrid, targetPos, out Vector2Int targetCell) == false)
        {
            return new List<Vector3>();
        }

        List<Vector2Int> rout = SearchForRoad(segmentGrid, startPos, targetPos);

        if(IsRouteValid(segmentGrid, rout, startCell, targetCell) == false)
        {
            return new List<Vector3>();
        }

        List<Vector3> worldPath = BuildWorldPath(segmentGrid, rout);
        return worldPath;
    }

}
