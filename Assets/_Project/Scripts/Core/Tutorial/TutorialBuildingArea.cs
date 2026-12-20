using UnityEngine;

public class TutorialBuildingArea : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private Transform buildingCell1;
    [SerializeField] private Transform buildingCell2;
    [SerializeField] private Transform buildingCell3;
    [SerializeField] private Transform roadCell;

    public GridManager Grid => grid;

    public Vector2Int BuildingCell1 => GetCell(buildingCell1);
    public Vector2Int BuildingCell2 => GetCell(buildingCell2);
    public Vector2Int BuildingCell3 => GetCell(buildingCell3);
    public Vector2Int RoadCell => GetCell(roadCell);

    // Weltposition in Gridkoordinaten umrechnen
    private Vector2Int GetCell(Transform cell)
    {
        (int x, int z) = grid.WorldToGridPosition(cell.position);

        return new Vector2Int(x, z);
    }

#if UNITY_EDITOR

    // Alle vier Zellen am Grid ausrichten
    [ContextMenu("Am Grid ausrichten")]
    private void SnapToGrid()
    {
        if (Application.isPlaying || grid == null)
        {
            return;
        }

        SnapCell(buildingCell1);
        SnapCell(buildingCell2);
        SnapCell(buildingCell3);
        SnapCell(roadCell);
    }

    private void SnapCell(Transform cell)
    {
        if (cell == null)
        {
            return;
        }

        (int x, int z) = grid.WorldToGridPosition(cell.position);

        UnityEditor.Undo.RecordObject(cell, "Zelle ausrichten");

        cell.position = grid.GridToWorldCenterPosition(x, z);

        if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(cell))
        {
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(cell);
        }
    }

    // Baufläche im Scene View visualisieren
    private void OnDrawGizmos()
    {
        if (grid == null)
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        Gizmos.matrix = grid.transform.localToWorldMatrix;

        DrawCell(buildingCell1, Color.green);
        DrawCell(buildingCell2, Color.green);
        DrawCell(buildingCell3, Color.green);
        DrawCell(roadCell, Color.yellow);

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }

    private void DrawCell(Transform cell, Color color)
    {
        if (cell == null)
        {
            return;
        }

        (int x, int z) = grid.WorldToGridPosition(cell.position);

        Vector3 worldPosition = grid.GridToWorldCenterPosition(x, z);
        Vector3 localPosition = grid.transform.InverseTransformPoint(worldPosition);

        localPosition.y += 0.03f;

        Vector3 size = new Vector3(0.95f, 0.02f, 0.95f);

        // Halbtransparente Fläche
        Gizmos.color = new Color(color.r, color.g, color.b, 0.4f);
        Gizmos.DrawCube(localPosition, size);

        // Umrandung
        Gizmos.color = color;
        Gizmos.DrawWireCube(localPosition, size);
    }

#endif
}