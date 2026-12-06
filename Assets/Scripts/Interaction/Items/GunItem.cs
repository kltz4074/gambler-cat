using UnityEngine;

public class GunItem : ItemBase
{
    
    public override void OnActivated() // on Left mouse button pressed  (fire)
    {
        
    }

    public override void OnItemUpdate()
    {
        GetComponent<Renderer>().material.color = Color.Lerp(Color.red, Color.blue, Mathf.PingPong(Time.time, 1));
    }
}
