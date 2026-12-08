using UnityEngine;

public class Roteren : MonoBehaviour
{
    public float snelheid = 90f;

    void Update()
    {
        transform.Rotate(0f, snelheid * Time.deltaTime, 0f, Space.World);
    }
}
