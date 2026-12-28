
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Sprite concreteSprite;
    [SerializeField] private WorldGeneratorSettings settings;

    private readonly Dictionary<Vector3Int, ResourceDefinition> resourceCells = new();

    private void Start()
    {
        GenerateWorld();
    }

    public bool IsDrillableCell(Vector3Int cell)
    {
        return resourceCells.ContainsKey(cell);
    }

    public ResourceDefinition GetResourceAtCell(Vector3Int cell)
    {
        resourceCells.TryGetValue(cell, out ResourceDefinition resource);
        return resource;
    }

    public bool TryGetResourceAtCell(Vector3Int cell, out ResourceDefinition resource)
    {
        return resourceCells.TryGetValue(cell, out resource);
    }

    private void GenerateWorld()
    {
        if (groundTilemap == null || concreteSprite == null || settings == null || settings.startingResource == null || settings.startingResource.depositSprite == null)
        {
            Debug.LogError("World Generator: Assign the Tilemap, concrete sprite, World Settings, and a valid starting resource with a deposit sprite!");
            return;
        }

        if (settings.worldWidth <= 0 || settings.worldHeight <= 0 || settings.minDepositRadius < 1 || settings.maxDepositRadius < settings.minDepositRadius || settings.startingDepositRadius < 1 || settings.additionalDepositCount < 0)
        {
            Debug.LogError("World Generator: Invalid world generation settings!");
            return;
        }

        groundTilemap.ClearAllTiles();
        resourceCells.Clear();

        Tile concreteTile = CreateTile(concreteSprite);
        Tile depositTile = CreateTile(settings.startingResource.depositSprite);

        int startX = -settings.worldWidth / 2;
        int startY = -settings.worldHeight / 2;

        for (int x = 0; x < settings.worldWidth; x++)
        {
            for (int y = 0; y < settings.worldHeight; y++)
            {
                Vector3Int cell = new Vector3Int(startX + x, startY + y, 0);
                groundTilemap.SetTile(cell, concreteTile);
            }
        }

        System.Random random = new System.Random(settings.seed);

        CreateDeposit(Vector3Int.zero, settings.startingDepositRadius, depositTile, random);

        for (int i = 0; i < settings.additionalDepositCount; i++)
        {
            int x = random.Next(startX + 8, startX + settings.worldWidth - 8);
            int y = random.Next(startY + 8, startY + settings.worldHeight - 8);
            int radius = random.Next(settings.minDepositRadius, settings.maxDepositRadius + 1);

            CreateDeposit(new Vector3Int(x, y, 0), radius, depositTile, random);
        }

        Debug.Log($"World generated! Resource: {settings.startingResource.resourceName}, Seed: {settings.seed}");
    }

    private void CreateDeposit(Vector3Int center, int radius, Tile depositTile, System.Random random)
    {
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                float distance = Mathf.Sqrt(x * x + y * y);
                float edgeVariation = (float)(random.NextDouble() * 1.5 - 0.75);

                if (distance > radius + edgeVariation)
                    continue;

                Vector3Int cell = new Vector3Int(center.x + x, center.y + y, 0);

                groundTilemap.SetTile(cell, depositTile);
                resourceCells[cell] = settings.startingResource;
            }
        }
    }

    private Tile CreateTile(Sprite sprite)
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        return tile;
    }
}
