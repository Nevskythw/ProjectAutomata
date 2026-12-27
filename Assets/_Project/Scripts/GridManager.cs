using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private float cellSize = 1f;

    public float CellSize => cellSize;

    // Converts a world position into a grid coordinate
    public Vector3Int WorldToCell(Vector3 worldPosition)
    {
        return new Vector3Int(Mathf.FloorToInt(worldPosition.x / cellSize), Mathf.FloorToInt(worldPosition.y / cellSize), 0);
    }

    // Converts a grid coordinate into a world position
    public Vector3 CellToWorld(Vector3Int cellPosition)
    {
        return new Vector3(cellPosition.x * cellSize + cellSize * .5f, cellPosition.y * cellSize + cellSize * .5f, 0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(.3f, .8f, .3f, .35f);

        if (cellSize <= 0f)
            return;

        int gridRange = 20;

        for (int x = -gridRange; x <= gridRange; x++)
        {
            for (int y = -gridRange; y <= gridRange; y++)
            {
                Vector3 center = CellToWorld(new Vector3Int(x, y, 0));

                Gizmos.DrawWireCube(center, new Vector3(cellSize, cellSize, 0f));
            }
        }
    }
}
