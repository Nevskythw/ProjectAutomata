using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingPlacement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private BuildingDefinition buildingDefinition;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private WorldGenerator worldGenerator;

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

        if (worldGenerator == null)
            worldGenerator = FindAnyObjectByType<WorldGenerator>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (buildingDefinition == null || buildingDefinition.prefab == null)
        {
            Debug.LogError("Building Placement: Building definition or prefab is missing!");
            return;
        }

        CreatePreview();
    }

    private void Update()
    {
        if (buildingDefinition == null || buildingDefinition.prefab == null || grid == null || mainCamera == null)
            return;

        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
        {
            isPlacing = !isPlacing;

            if (!isPlacing)
                HidePreview();
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            isPlacing = false;
            HidePreview();
        }

        if (!isPlacing)
            return;

        UpdatePreview();

        if (Mouse.current.leftButton.wasPressedThisFrame && canPlace)
            PlaceBuilding();

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            isPlacing = false;
            HidePreview();
        }
    }

    private void CreatePreview()
    {
        SpriteRenderer original = buildingDefinition.prefab.GetComponentInChildren<SpriteRenderer>();

        if (original == null)
        {
            Debug.LogError("Building prefab needs a SpriteRenderer!");
            return;
        }

        previewObject = new GameObject("BuildingPreview");
        previewRenderer = previewObject.AddComponent<SpriteRenderer>();

        previewRenderer.sprite = original.sprite;
        previewRenderer.sortingLayerID = original.sortingLayerID;
        previewRenderer.sortingOrder = 100;
        previewRenderer.color = validColor;

        previewObject.SetActive(false);
    }

    private void UpdatePreview()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -mainCamera.transform.position.z));

        worldPosition.z = 0f;

        currentCell = grid.WorldToCell(worldPosition);

        previewObject.transform.position = GetBuildingCenter(currentCell);

        canPlace = IsAreaAvailable(currentCell);

        previewRenderer.color = canPlace ? validColor : invalidColor;

        if (!previewObject.activeSelf)
            previewObject.SetActive(true);
    }

    private Vector3 GetBuildingCenter(Vector3Int bottomLeft)
    {
        Vector2Int footprint = buildingDefinition.footprint;

        Vector3 firstCellCenter = grid.CellToWorld(bottomLeft);

        return firstCellCenter + new Vector3((footprint.x - 1) * grid.CellSize * .5f, (footprint.y - 1) * grid.CellSize * .5f, 0f);
    }

    private bool IsAreaAvailable(Vector3Int bottomLeft)
    {
        Vector2Int footprint = buildingDefinition.footprint;

        for (int x = 0; x < footprint.x; x++)
        {
            for (int y = 0; y < footprint.y; y++)
            {
                Vector3Int cell = new Vector3Int(bottomLeft.x + x, bottomLeft.y + y, 0);

                if (occupiedCells.Contains(cell))
                    return false;

                if (buildingDefinition.requiresDrillableGround)
                {
                    if (worldGenerator == null || !worldGenerator.IsDrillableCell(cell))
                        return false;
                }
            }
        }

        return true;
    }


    private void PlaceBuilding()
    {
        Vector2Int footprint = buildingDefinition.footprint;

        Vector3 position = GetBuildingCenter(currentCell);

        GameObject placedBuilding = Instantiate(buildingDefinition.prefab, position, Quaternion.identity);

        if (buildingDefinition.isMiningBuilding)
        {
            Debug.Log("Mining initialization started!");

            MiningBuilding miningBuilding = placedBuilding.GetComponent<MiningBuilding>();

            if (miningBuilding != null)
            {
                ResourceDefinition resource = worldGenerator.GetResourceAtCell(currentCell);

                miningBuilding.Initialize(resource);
            }
            else
            {
                Debug.LogError("Mining building prefab is missing the MiningBuilding component!");
            }
        }

        for (int x = 0; x < footprint.x; x++)
        {
            for (int y = 0; y < footprint.y; y++)
            {
                Vector3Int cell = new Vector3Int(currentCell.x + x, currentCell.y + y, 0);

                occupiedCells.Add(cell);
            }
        }

        Debug.Log($"Placed {buildingDefinition.buildingName}!");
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
