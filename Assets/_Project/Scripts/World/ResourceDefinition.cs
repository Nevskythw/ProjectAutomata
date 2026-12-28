using UnityEngine;

[CreateAssetMenu(fileName = "NewResource", menuName = "Project Automata/Resource Definition")]
public class ResourceDefinition : ScriptableObject
{
    [Header("Identity")]
    public string resourceName;
    public Sprite icon;

    [Header("World Appearance")]
    public Sprite depositSprite;

    [Header("Resource Output")]
    public int miningAmount = 1;
}
