using UnityEngine;

//inherits Item parent class
public class MidItem : Item
{
    // Overrides the parent's collection method.
    public override void Oncollect()
    {
        base.Oncollect();
        Debug.Log("Mid item collected");
    }
}