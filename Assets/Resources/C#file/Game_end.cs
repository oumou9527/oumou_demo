using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Game_end : MonoBehaviour
{
    private bool openbox_Enabled = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        openbox_Enabled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        openbox_Enabled = false;
    }

    private void Update()
    {

        if (openbox_Enabled == true && Input.GetKeyDown(KeyCode.Space))
        {   
            
            Gamemanager.Instance.LoadScene("end");
        }

    }

}