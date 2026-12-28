using UnityEngine;

public enum BuildingCategory
{
    Production,
    Transport,
    Logistics,
    Utility
}

[CreateAssetMenu(fileName = "NewBuilding", menuName = "Project Automata/Building Definition")]
public class BuildingDefinition : ScriptableObject
{
    [Header("Identity")]
    public string buildingName;
    public BuildingCategory category;
    public Sprite icon;

    [Header("Placement")]
    public GameObject prefab;
    public Vector2Int footprint = Vector2Int.one;
    public bool requiresDrillableGround;

    [Header("Mining")]
    public bool isMiningBuilding;
}
