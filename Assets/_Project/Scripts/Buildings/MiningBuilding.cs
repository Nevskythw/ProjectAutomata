using UnityEngine;

public class MiningBuilding : MonoBehaviour
{
    public ResourceDefinition TargetResource { get; private set; }

    public void Initialize(ResourceDefinition resource)
    {
        TargetResource = resource;

        if (TargetResource == null)
        {
            Debug.LogError($"Minging Building '{name}' was not placed on a valid resource deposit!", this);
            return;
        }

        Debug.Log($"{name} is mining: {TargetResource.resourceName}");
    }
}
