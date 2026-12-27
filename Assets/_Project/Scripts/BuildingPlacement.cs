using System.Collections.Generic;
using UnityEngine;

public class BuildingPlacement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private Camera mainCamera;

    [Header("Building Settings")]
    [SerializeField] private Vector2Int footprint = new Vector2Int(3, 3);

    [Header("Preview Colors")]
    [SerializeField] private Color validColor = new Color(.3f, 1f, .3f, .5f);
    [SerializeField] private Color invalidColor = new Color(1f, .2f, .2f, .5f);

    private readonly HashSet<Vector3Int> occupiedCells = new HashSet<Vector3Int>();

    private GameObject previewObject;
    private SpriteRenderer previewRenderer;

    private bool isPlacing;
    private Vector3Int currentCell;
    private bool canPlace;

    private void Start()
    {
        if (grid == null)
            grid = FindAnyObjectByType<GridManager>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        CreatePreview();
    }

    private void Update()
    {
        if (buildingPrefab == null || grid == null || mainCamera == null)
            return;

        if (Input.GetKeyDown(KeyCode.B))
        {
            isPlacing = !isPlacing;

            if (!isPlacing)
                HidePreview();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPlacing = false;
            HidePreview();
        }

        if (!isPlacing)
            return;

        UpdatePreview();

        if (Input.GetMouseButtonDown(0) && canPlace)
        {
            PlaceBuilding();
        }

        if (Input.GetMouseButtonDown(1))
        {
            isPlacing = false;
            HidePreview();
        }
    }

    private void CreatePreview()
    {
        SpriteRenderer original = buildingPrefab.GetComponentInChildren<SpriteRenderer>();

        if (original == null)
        {
            Debug.LogError("Building prefab needs a SpriteRenderer!");
            return;
        }

        previewObject = new GameObject("BuildingPreview");

        previewRenderer = previewObject.AddComponent<SpriteRenderer>();

        previewRenderer.sprite = original.sprite;
        previewRenderer.sortingOrder = 100;

        previewRenderer.color = validColor;

        previewObject.SetActive(false);
    }

    private void UpdatePreview()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -mainCamera.transform.position.z));
        mousePosition.z = 0f;

        currentCell = grid.WorldToCell(mousePosition);

        Vector3 worldPosition = GetBuildingCenter(currentCell);

        previewObject.transform.position = worldPosition;

        canPlace = IsAreaAvailable(currentCell);

        previewRenderer.color = canPlace ? validColor : invalidColor;

        if (!previewObject.activeSelf)
            previewObject.SetActive(true);
    }

    private Vector3 GetBuildingCenter(Vector3Int bottomLeft)
    {
        Vector3 firstCellCenter = grid.CellToWorld(bottomLeft);

        return firstCellCenter + new Vector3((footprint.x - 1) * grid.CellSize * .5f, (footprint.y - 1) * grid.CellSize * .5f, 0f);
    }

    private bool IsAreaAvailable(Vector3Int bottomLeft)
    {
        for (int x = 0; x < footprint.x; x++)
        {
            for (int y = 0; y < footprint.y; y++)
            {
                Vector3Int cell = new Vector3Int(bottomLeft.x + x, bottomLeft.y + y, 0);

                if (occupiedCells.Contains(cell))
                    return false;
            }
        }

        return true;
    }

    private void PlaceBuilding()
    {
        Vector3 position = GetBuildingCenter(currentCell);

        Instantiate(buildingPrefab, position, Quaternion.identity);

        for (int x = 0; x < footprint.x; x++)
        {
            for (int y = 0; y < footprint.y; y++)
            {
                Vector3Int cell = new Vector3Int(currentCell.x + x, currentCell.y + y, 0);

                occupiedCells.Add(cell);
            }
        }

        Debug.Log("Building placed!");
    }

    private void HidePreview()
    {
        if (previewObject != null)
            previewObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (previewObject != null)
            Destroy(previewObject);
    }
}
