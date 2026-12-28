using UnityEngine;

[CreateAssetMenu(fileName = "WorldGenerationSettings", menuName = "Project Automata/World Generation Settings")]
public class WorldGeneratorSettings : ScriptableObject
{
    [Header("World Settings")]
    public int worldWidth = 64;
    public int worldHeight = 64;
    public int seed = 12345;

    [Header("Resource Settings")]
    public ResourceDefinition startingResource;

    [Header("Resources Deposits")]
    public int additionalDepositCount = 5;
    public int minDepositRadius = 3;
    public int maxDepositRadius = 5;

    [Header("Starting Deposit")]
    public int startingDepositRadius = 5;
}
