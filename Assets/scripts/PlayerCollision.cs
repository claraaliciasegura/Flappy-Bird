using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Obstaculo") || collision.gameObject.CompareTag("Suelo")){
            LevelControler levelControler = FindAnyObjectByType<LevelControler>();
            if (levelControler != null)
            {
                levelControler.ReloadLevel();
            }
        }
    }

    internal void ProcessHit()
    {
        LevelControler levelControler = FindAnyObjectByType<LevelControler>();
        levelControler.TriggerReloadLevel();
    }

    public void ReloadScore(){
        LevelControler levelcontroler = FindAnyObjectByType<LevelControler>();
        if (levelcontroler){
            levelcontroler.SaveScore();
        }
    }

    /*public void LoadNextLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        LevelControler levelcontroler = FindAnyObjectByType<LevelControler>();
        if (levelcontroler){
            levelcontroler.SaveScore();
        }
        SceneManager.LoadScene((CurrentScene + 1) % SceneManager.sceneCountInBuildSettings);
    }*/
}
