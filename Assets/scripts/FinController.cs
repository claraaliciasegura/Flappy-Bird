using UnityEngine;
using TMPro;

public class FinController : MonoBehaviour
{
    [SerializeField] GameObject panelVictoria;        // Arrastra aquí tu PanelVictoria
    [SerializeField] TMP_Text textoPuntuacionFinal;   // Arrastra aquí el texto hijo donde irá la nota/puntuación

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            MostrarVictoria();
        }
    }

    // Este método lo puedes llamar desde el OnTriggerEnter del portal del Nivel 2
    public void MostrarVictoria()
    {
        //Mostramos la puntuación final obtenida
        if (textoPuntuacionFinal != null && MantenerScore.Instance != null)
        {
            textoPuntuacionFinal.text = "¡Felicidades!\nPuntuación final: " + MantenerScore.Instance.score;
        }

        //Activamos el texto  de victoria
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

        //Pausamos el juego
        Time.timeScale = 0f;
    }
}
