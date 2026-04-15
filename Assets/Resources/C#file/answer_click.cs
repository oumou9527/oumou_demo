using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class answer_click : MonoBehaviour
{
    
   public void click_answer()
    {
        Transform select1Transform = transform;

        Transform tectTransform = select1Transform.parent.parent;

        Transform canvasBoxTransform = tectTransform.parent;

        Transform boxTransform = canvasBoxTransform.Find("box");
        string click = transform.name;
        if(click == Box_tect.Instance.answer)
        {
           
            boxTransform.gameObject.SetActive(true);
           
            
            Box_InventoryMannage.RefreshItem();
        }
        else
        {
            tectTransform.gameObject.SetActive(false);
        }
    }
    



}
