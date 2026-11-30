using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class Inventory : MonoBehaviour
{
    public List<Item> items= new List<Item>();

    public Transform worldItems;

    public GameCon gameManager;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameCon>();
        
    }

    void Update()
    {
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
            Item item = items[i];

            items.RemoveAt(i);

            float dropSpacing = 1f;

            Vector3 dropPosition = transform.position
                                 + transform.forward * 0.4f
                                 + transform.right * (items.Count * dropSpacing)
                                 + Vector3.up;

            item.transform.position = dropPosition;

            item.transform.rotation = Quaternion.Euler(0, 180, 0)
                                    * transform.rotation;

            item.transform.SetParent(worldItems);

            item.gameObject.SetActive(true);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Item item = hit.gameObject.GetComponent<Item>();

        if (item != null)
        {
            Debug.Log("hit item");
           
            AddItemToInventory((Item)item);
        }
  
    }
   
}