using System.Collections.Generic;
using UnityEngine;

public class TutorialBuildingRestriction : MonoBehaviour
{
    [SerializeField] private GameObject highlightCellPrefab;
    [SerializeField] private Material buildingMaterial;
    [SerializeField] private Material roadMaterial;

    private GridManager tutorialGrid;
    private List<Vector2Int> allowedCells;
    private Vector2Int requiredRoadCell;

    private List<GameObject> highlightedCells = new List<GameObject>();

    // Erlaubte Baufläche festlegen und hervorheben
    public void RestrictBuilding(TutorialBuildingArea area)
    {
        RemoveRestriction();

        tutorialGrid = area.Grid;

        allowedCells = new List<Vector2Int>
        {
            area.BuildingCell1,
            area.BuildingCell2,
            area.BuildingCell3
        };

        requiredRoadCell = area.RoadCell;

        HighlightCell(area.BuildingCell1, buildingMaterial);
        HighlightCell(area.BuildingCell2, buildingMaterial);
        HighlightCell(area.BuildingCell3, buildingMaterial);
        HighlightCell(area.RoadCell, roadMaterial);
    }

    // Markierung auf der jeweiligen Gridzelle erzeugen
    private void HighlightCell(Vector2Int cell, Material material)
    {
        Vector3 position = tutorialGrid.GridToWorldCenterPosition(cell.x, cell.y);

        GameObject highlight = Instantiate(highlightCellPrefab, tutorialGrid.transform);

        highlight.transform.position = position + tutorialGrid.transform.up * 0.02f;

        highlight.GetComponent<Renderer>().sharedMaterial = material;

        highlightedCells.Add(highlight);
    }

    // Prüfen, ob das Gebäude auf den erlaubten Zellen steht
    public bool CanBuild(GridManager grid, List<Vector3> positions)
    {
        if (allowedCells == null)
        {
            return true;
        }

        if (grid != tutorialGrid)
        {
            return false;
        }

        if (positions.Count != allowedCells.Count)
        {
            return false;
        }

        foreach (Vector3 position in positions)
        {
            (int x, int z) = grid.WorldToGridPosition(position);

            if (!allowedCells.Contains(new Vector2Int(x, z)))
            {
                return false;
            }
        }

        return true;
    }

    // Prüfen, ob der Weganschluss auf der richtigen Zelle liegt
    public bool IsRoadCellAllowed(Vector2Int roadCell)
    {
        if (allowedCells == null)
        {
            return true;
        }

        return roadCell == requiredRoadCell;
    }

    // Markierungen entfernen und freies Bauen ermöglichen
    public void RemoveRestriction()
    {
        foreach (GameObject highlight in highlightedCells)
        {
            Destroy(highlight);
        }

        highlightedCells.Clear();

        allowedCells = null;
        tutorialGrid = null;
    }
}