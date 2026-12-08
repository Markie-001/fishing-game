using UnityEngine;

public class VisAI : MonoBehaviour {
    public float bereik = 5f;
    public float snelheid = 2f;
    Vector3 doel;

    void Start() { KiesNieuwDoel(); }
    void KiesNieuwDoel() {
        float x = Random.Range(-bereik, bereik);
        float z = Random.Range(-bereik, bereik);
        doel = new Vector3(x, transform.position.y, z);
    }
    void Update() {
        transform.LookAt(doel);
        float stap = snelheid * Time.deltaTime;
        transform.position = Vector3.MoveTowards(
            transform.position, doel, stap);
        if (Vector3.Distance(transform.position, doel) < 0.3f)
            KiesNieuwDoel();
    }
}