using UnityEngine;

public class MovimientoCircular : MonoBehaviour
{
    private Vector3 startPos;

    [SerializeField]
    private float amplitude = 0.5f; // Radio del círculo
    [SerializeField]
    private float frequency = 2f; // Velocidad a la que gira

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guardamos la posición inicial de la tubería
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Combinamos Coseno en el eje X y Seno en el eje Y para crear el círculo
        float newX = startPos.x + Mathf.Cos(Time.time * frequency) * amplitude;
        float newY = startPos.y + Mathf.Sin(Time.time * frequency) * amplitude;

        transform.position = new Vector3(newX, newY, startPos.z);
    }
}
