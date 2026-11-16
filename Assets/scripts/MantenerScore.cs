using UnityEngine;

public class MantenerScore : MonoBehaviour
{
    public static MantenerScore Instance;
    public int score = 0;
    public int save_score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null){
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else{
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
