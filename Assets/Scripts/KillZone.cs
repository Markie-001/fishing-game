using UnityEngine;

public class KillZone : MonoBehaviour
{
    Vector3 startPlek;

    void Start()
    {
        // Remember where the player starts
        startPlek = GameObject.FindWithTag("Player").transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Character Controller off, move, on again (or it moves you back)
            CharacterController cc = other.GetComponent<CharacterController>();
            cc.enabled = false;
            other.transform.position = startPlek;
            cc.enabled = true;

            Debug.Log("In het water! Terug naar de start.");
        }
    }
}
