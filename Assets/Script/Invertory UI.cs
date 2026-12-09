
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;

    public List<GameObject> buttons;

    private void OnEnable()
    {
        // Refreshes the inventory when inventory is opened
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        Debug.Log("Refreshing Inventory UI");

        // Loops through every button in the button list
        foreach (GameObject button in buttons)
        {
            // Hides each button before updating the inventory display
            button.SetActive(false);
        }

        // Loops through all the items currently in the inventory
        for (int i = 0; i < inventory.items.Count; i++)
        {
            if (i < buttons.Count)
            {
                InventoryUIButton button = buttons[i].GetComponent<InventoryUIButton>();

                Item item = inventory.items[i];

                button.SetButton(item, i);

                buttons[i].SetActive(true);
            }
        }
    }
}
