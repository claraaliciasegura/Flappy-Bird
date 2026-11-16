using UnityEngine;


public class Monedas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")){
            textoMonedas textomonedas = FindAnyObjectByType<textoMonedas>();
            if (textomonedas != null)
            {
                // Si encuentra el script de texto, llamamos a su función
                textomonedas.IncreaseScore(1);
                //Debug.Log("¡Moneda cogida! Se ha sumado mediante textoMonedas.");
            }
            else
            {
                // Plan B de seguridad: Si por lo que sea no encuentra el texto en la escena, 
                // sumamos directamente al singleton para que la moneda no "se desperdicie"
                if (MantenerScore.Instance != null)
                {
                    MantenerScore.Instance.score += 1;
                    Debug.Log("Moneda sumada por Plan B. Score actual: " + MantenerScore.Instance.score);
                }
                else
                {
                    Debug.LogWarning("¡CUIDADO! MantenerScore.Instance es nulo.");
                }
            }
            Destroy(gameObject);
        }
    }

}
