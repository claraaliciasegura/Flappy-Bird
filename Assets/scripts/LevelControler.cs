using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelControler : MonoBehaviour
{
    float reloadLapseTime;
    bool isReload;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        reloadLapseTime = 2f;
    }

    // Update is called once per frame
    void Update()
    {
        if(isReload)
        {
            isReload = false;
            Invoke("ReloadLevel",reloadLapseTime);
        }
    }

    public void TriggerReloadLevel()
    {
        isReload = true;
    }

    public void ReloadLevel()
    {
        RestartScore();
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentScene);
    }

    public void LoadNextLevel()
    {
        // Guardamos la puntuación actual antes de cambiar de escena
        SaveScore(); 

        // Obtenemos el índice de la escena actual y pasamos a la siguiente de forma cíclica
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene((currentSceneIndex + 1) % SceneManager.sceneCountInBuildSettings);
    }

    public void SaveScore()
    {
        if (MantenerScore.Instance != null)
        {
        MantenerScore.Instance.save_score = MantenerScore.Instance.score;
        }
    }

    public void RestartScore()
    {
        if (MantenerScore.Instance != null)
        {
            MantenerScore.Instance.score = MantenerScore.Instance.save_score;
        }
    }
}
