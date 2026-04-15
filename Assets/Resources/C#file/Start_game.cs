using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Start_game : MonoBehaviour
{
    private bool openboxEnabled = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        openboxEnabled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        openboxEnabled = false;
    }

    private void Update()
    {

        if (openboxEnabled == true && Input.GetKeyDown(KeyCode.Space))
        {
            Gamemanager.Instance.LoadScene("one");
        }

    }

}
