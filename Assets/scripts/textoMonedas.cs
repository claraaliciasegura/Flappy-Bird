using UnityEngine;
using TMPro;

public class textoMonedas : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoardText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Si no se arrastró en el Inspector, lo buscamos en el propio objeto o hijos
        if (scoreBoardText == null)
        {
            scoreBoardText = GetComponentInChildren<TMP_Text>();
        }
        // Al arrancar la escena, actualizamos el texto con los puntos que traigamos guardados
        UpdateScoreUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore(int amount)
    {
        // Sumamos al score global del MantenerScore si existe
        if (MantenerScore.Instance != null)
        {
            MantenerScore.Instance.score += amount;
            Debug.Log("Score incrementado en Singleton. Nuevo valor interno: " + MantenerScore.Instance.score);
            UpdateScoreUI();
        }
        else
        {
            Debug.LogError("¡MantenerScore.Instance es NULL al intentar sumar!");
        }
    }

    public void UpdateScoreUI()
    {
        // Si sigue siendo nulo, intentamos buscar cualquier TMP_Text en la escena
        if (scoreBoardText == null)
        {
            scoreBoardText = FindAnyObjectByType<TMP_Text>();
        }

        if (MantenerScore.Instance != null && scoreBoardText != null)
        {
            scoreBoardText.text = MantenerScore.Instance.score.ToString();
            Debug.Log("¡ÉXITO! Texto actualizado en pantalla en el objeto: " + gameObject.name);
        }
        else
        {
            if (scoreBoardText == null)
            {
                Debug.LogError("¡ALERTA ROJA! 'scoreBoardText' es NULL en el objeto: " + gameObject.name, gameObject);
            }
        }
    }
}
