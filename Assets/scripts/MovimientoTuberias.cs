using UnityEngine;

public class MovimientoTuberias : MonoBehaviour
{
    private Vector3 startPos;

    [SerializeField]
    private float amplitude = 0.5f; // Lo que sube y baja de altura
    [SerializeField]
    private float frequency = 2f; // La velocidad a la que oscila

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guardamos la posición inicial de la tubería
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }


}
