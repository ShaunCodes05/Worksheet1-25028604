using UnityEngine;

public abstract class Item : MonoBehaviour
{
    public string itemName;

    public virtual void Oncollect()
    {
        gameObject.SetActive(false);
    }
}