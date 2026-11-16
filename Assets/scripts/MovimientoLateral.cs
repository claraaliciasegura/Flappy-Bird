using UnityEngine;

public class MovimientoLateral : MonoBehaviour
{
    private Vector3 startPos;

    [SerializeField]
    private float amplitude = 1f; // Lo que sube y baja de altura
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
        
        float newX = startPos.x + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(newX, startPos.y, startPos.z);
    }
}
