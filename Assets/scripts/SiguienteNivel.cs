using UnityEngine;

public class SiguienteNivel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*private void OnTriggerEnter(Collider other){
        Debug.Log("Algo ha entrado en el portal: " + other.gameObject.name);
        PlayerCollision playercollision = FindAnyObjectByType<PlayerCollision>();
        if(playercollision){
            playercollision.LoadNextLevel();
        }
    }*/
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            LevelControler levelController = FindAnyObjectByType<LevelControler>();
            if (levelController) 
            {
                levelController.LoadNextLevel();
            }
        }
    }
}
