using UnityEngine;

[DefaultExecutionOrder(1000)]
public class VisLijn : MonoBehaviour
{
    public LineRenderer lijn;
    public Transform hengelTip;
    public Transform dobber;

    void LateUpdate()
    {
        lijn.SetPosition(0, hengelTip.position);
        lijn.SetPosition(1, dobber.position);
    }
}
