using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Sprite concreteSprite;
    [SerializeField] private Sprite steelPlateSprite;

    [Header("World Settings")]
    [SerializeField] private int worldWidth = 64;
    [SerializeField] private int worldHeight = 64;
    [SerializeField] private int seed = 12345;

    [Header("Resource Deposits")]
    [SerializeField] private int additionalDepositCount = 5;
    [SerializeField] private int minDepositRadius = 3;
    [SerializeField] private int maxDepositRadius = 5;

    private readonly HashSet<Vector3Int> drillableCells = new();

    private void Start()
    {
        GenerateWorld();
    }

    public bool IsDrillableCell(Vector3Int cell)
    {
        return drillableCells.Contains(cell);
    }

    private void GenerateWorld()
    {
        if (groundTilemap == null || concreteSprite == null || steelPlateSprite == null)
        {
            Debug.LogError("World Generator: Assign the tilemap and both floor sprites!");
            return;
        }

        groundTilemap.ClearAllTiles();
        drillableCells.Clear();

        Tile concreteTile = CreateTile(concreteSprite);
        Tile steelPlateTile = CreateTile(steelPlateSprite);

        int startX = -worldWidth / 2;
        int startY = -worldHeight / 2;

        // Fill the entire world with concrete
        for (int x = 0; x < worldWidth; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                Vector3Int cell = new Vector3Int(startX + x, startY + y, 0);
                groundTilemap.SetTile(cell, concreteTile);
            }
        }

        System.Random random = new System.Random(seed);

        // Always create one deposit near the center
        CreateDeposit(new Vector3Int(0, 0, 0), 5, steelPlateTile, random);

        // Generate additional deposits at random positions
        for (int i = 0; i < additionalDepositCount; i++)
        {
            int x = random.Next(startX + 8, startX + worldWidth - 8);
            int y = random.Next(startY + 8, startY + worldHeight - 8);
            int radius = random.Next(minDepositRadius, maxDepositRadius + 1);

            CreateDeposit(new Vector3Int(x, y, 0), radius, steelPlateTile, random);
        }

        Debug.Log($"World generated! Seed: {seed}");
    }

    private void CreateDeposit(Vector3Int center, int radius, Tile steelPlateTile, System.Random random)
    {
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                float distance = Mathf.Sqrt(x * x + y * y);

                // Small random variation makes deposits less circular
                float edgeVariation = (float)(random.NextDouble() * 1.5f - .75f);

                if (distance > radius + edgeVariation)
                    continue;

                Vector3Int cell = new Vector3Int(center.x + x, center.y + y, 0);

                groundTilemap.SetTile(cell, steelPlateTile);
                drillableCells.Add(cell);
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
