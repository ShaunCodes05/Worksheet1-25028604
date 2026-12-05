using UnityEngine;

public class MidItem : Item
{
    public override void Oncollect()
    {
        base.Oncollect();
        Debug.Log("Mid item collected");
    }
}