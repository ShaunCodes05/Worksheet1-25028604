using UnityEngine;

public class LowItem : Item
{
    public override void Oncollect()
    {
        base.Oncollect();
        Debug.Log("Low item collected");
    }
}