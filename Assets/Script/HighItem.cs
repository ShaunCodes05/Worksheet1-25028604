using UnityEngine;

public class HighItem : Item
{
    public override void Oncollect()
    {
        base.Oncollect();
        Debug.Log("High item collected");
    }
}

