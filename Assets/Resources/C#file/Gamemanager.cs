using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
public class Gamemanager : NetworkBehaviour
{   
    public static Gamemanager Instance;
    
    
    void Start()
    {   
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.LoadScene(1);
    }

    // Update is called once per frame
   public void LoadScene(string sceneName)
    {
        NetworkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    
}
