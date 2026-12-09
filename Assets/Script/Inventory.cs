using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class Inventory : MonoBehaviour
{
    public List<Item> items = new List<Item>();

    //adds section to inspector for properties
    [Header("Properties")]

    public Transform worldItems;
    public GameCon gameManager;

    //adds section to inspector for properties
    [Header("Drop Settings")]

    // distance from player when dropped 
    public float dropDistance = 2f;

    //space between dropped items
    public float dropSpacing = 1.5f;

    //height of items when dropped
    public float dropHeight = 1f;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameCon>();
        
    }

    void Update()
    {
        // Only runs the following code while the game is in gameplay.
        if (gameManager.currentState == gameManager.GAMEPLAY)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                print("Item1 added to inventory");
            }
        }
    }

    public void AddItemToInventory(Item item)
    {
        items.Add(item);

        item.Oncollect();
    }

    public void RemoveItemFromInventory()
    {
        RemoveItemFromInventory(0);
    }

    public void RemoveItemFromInventory(int i)
    {
        if (items.Count > i && i >= 0)
        {
            // Gets the item at the selected position in the list.
            Item item = items[i];

            // Removes that item from the inventory list.
            items.RemoveAt(i);

            // Sets the spacing between dropped items.
            float dropSpacing = 1f;

            Vector3 dropPosition = transform.position
                     + transform.forward * dropDistance
                     + transform.right * (items.Count * dropSpacing)
                     + Vector3.up * dropHeight;

            // Moves the original item to the calculated position.
            // This avoids creating a clone.
            item.transform.position = dropPosition;

            // Rotates the item
            item.transform.rotation = Quaternion.Euler(0, 180, 0)
                                    * transform.rotation;

            item.transform.SetParent(worldItems);

            //Makes the item visible and active in the scene again.
            item.gameObject.SetActive(true);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // checks if item colliding with player is an item
        Item item = hit.gameObject.GetComponent<Item>();

        if (item != null)
        {
            Debug.Log("hit item");

            // Adds item to inventory.
            AddItemToInventory(item);
        }
    }

}