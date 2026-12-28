using UnityEngine;

public class MiningBuilding : MonoBehaviour
{
    [Header("Mining Settings")]
    [SerializeField] private float miningInterval = 2f;

    public ResourceDefinition TargetResource { get; private set; }

    private ResourceInventory inventory;
    private float miningTimer;

    public void Initialize(ResourceDefinition resource)
    {
        TargetResource = resource;

        if (TargetResource == null)
        {
            Debug.LogError($"Mining Building '{name}' was not placed on a valid resource deposit!", this);
            return;
        }

        inventory = FindAnyObjectByType<ResourceInventory>();

        if (inventory == null)
        {
            Debug.LogError("Mining Building: No ResourceInventory found in the scene!", this);
            return;
        }

        miningTimer = miningInterval;

        Debug.Log($"{name} is mining: {TargetResource.resourceName}");
    }

    private void Update()
    {
        if (TargetResource == null || inventory == null)
            return;

        miningTimer -= Time.deltaTime;

        if (miningTimer <= 0f)
        {
            ProduceResource();
            miningTimer = miningInterval;
        }
    }

    private void ProduceResource()
    {
        int amount = TargetResource.miningAmount;

        inventory.AddResource(TargetResource, amount);
    }
}
