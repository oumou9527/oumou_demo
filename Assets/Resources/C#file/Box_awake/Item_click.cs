using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class Item_click : MonoBehaviour
{
    private Player_Bag bag;
    private Player_Bag box;
    private Item thisItem ;
    string boxname = "tect";
    private GameObject Item_object;
    
    public float distance = 2f;

    public void itemclick()
    {
        Player player = Player.LocalPlayer;
        Transform playerRoot = player.transform;  // 获取玩家根物体（即 "player"）
        Transform canvasBag = playerRoot.Find("Canvas_bag");
        InventoryMannage invMgr = canvasBag.GetComponent<InventoryMannage>();
        bag = invMgr.playerBag;


        Transform slotParent = transform.parent;
        Slot slotScript = slotParent.GetComponent<Slot>();
        thisItem = slotScript.SlotItem;

        GameObject box_object = FindActiveGameObjectByName(boxname);
        if (box_object != null )
        {
            Canvas boxCanvas = GameObject.Find("Canvas_box")?.GetComponent<Canvas>();
            Box_InventoryMannage mannageScript = boxCanvas.GetComponent<Box_InventoryMannage>();
            box = mannageScript.playerBag;

            if (slotParent.parent.name == "slot_grid(box)")
            {
                
                if (bag.baglist.Count < bag.Bagmaxlist) 
                {
                    bag.baglist.Add(thisItem);
                    AddItem_bag(player);
                    RemoveItem_box();

                }
                else
                {
                    return;
                }
                
            }
            else
            {   
                if(box.baglist.Count < box.Bagmaxlist)
                {
                    
                    box.baglist.Add(thisItem);
                    AddItem_box();
                    RemoveItem_bag(player);
                }
               else { return; }
            }

        }
        else
        {
            RemoveItem_bag(player) ;

            creat_item();

        }
    }

    void AddItem_bag(Player player)
    {
        if (Player.LocalPlayer == false)
        {
            return;
        }

        InventoryMannage.Creatnewitem(thisItem);
    }

    void RemoveItem_bag(Player player )
    {
        if (Player.LocalPlayer == false)
        {
            return;
        }

        bag.baglist.Remove(thisItem);
        Transform parent = transform.parent;
        Destroy(parent.gameObject);
    }

    void AddItem_box()
    {

        Box_InventoryMannage.Creatnewitem(thisItem);
    }
    void RemoveItem_box()
    {
        box.baglist.Remove(thisItem);
        Transform parent = transform.parent;
        Destroy(parent.gameObject);
    }

    void creat_item()
    {

        GameObject player = GameObject.FindWithTag("Player");
        GameObject prefab = Resources.Load<GameObject>(thisItem.name);

        Vector2 spawnPos = (Vector2)player.transform.position + Vector2.right * distance;

        Item_object = Instantiate(prefab,spawnPos,Quaternion.identity);
    }

    public static GameObject FindActiveGameObjectByName(string targetName)
    {
       
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
           
            if (obj.name == targetName && obj.activeSelf)
            {
                return obj;
            }
        }
        return null; 
    }
}
