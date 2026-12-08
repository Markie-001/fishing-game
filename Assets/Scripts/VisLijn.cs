using UnityEngine;

// This script goes on HengelOrigin
// It draws the fishing line
[DefaultExecutionOrder(1000)]   // run last, after the camera has moved
public class VisLijn : MonoBehaviour
{
    public LineRenderer lijn;
    public Transform hengelTip;
    public Transform dobber;

    void LateUpdate()
    {
        lijn.SetPosition(0, hengelTip.position);   // start of the line
        lijn.SetPosition(1, dobber.position);      // end of the line
    }
}
