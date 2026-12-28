using System.Collections.Generic;
using UnityEngine;

public class ResourceInventory : MonoBehaviour
{
    private readonly Dictionary<ResourceDefinition, int> resources = new();

    public void AddResource(ResourceDefinition resource, int amount)
    {
        if (resource == null || amount <= 0)
            return;

        if (!resources.ContainsKey(resource))
            resources[resource] = 0;

        resources[resource] += amount;

        Debug.Log($"Inventory: {resource.resourceName} = {resources[resource]}");
    }

    public int GetAmount(ResourceDefinition resource)
    {
        if (resource == null)
            return 0;

        return resources.TryGetValue(resource, out int amount) ? amount : 0;
    }
}
