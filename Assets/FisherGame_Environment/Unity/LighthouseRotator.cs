using UnityEngine;

public class LighthouseRotator : MonoBehaviour
{
    public float degreesPerSecond = 82.5f;

    private void Update()
    {
        transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
    }
}
