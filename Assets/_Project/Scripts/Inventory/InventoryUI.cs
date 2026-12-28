using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceInventory inventory;
    [SerializeField] private ResourceDefinition resourceToDisplay;
    [SerializeField] private Text inventoryText;

    private void Start()
    {
        if (inventory == null)
            inventory = FindAnyObjectByType<ResourceInventory>();

        if (inventory == null || resourceToDisplay == null || inventoryText == null)
        {
            Debug.LogError("Inventory UI: Missing references!");
        }
    }

    private void Update()
    {
        if (inventory == null || resourceToDisplay == null || inventoryText == null)
            return;

        int amount = inventory.GetAmount(resourceToDisplay);

        inventoryText.text = $"{resourceToDisplay.resourceName}: {amount}";
    }
}
