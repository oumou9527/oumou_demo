using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

public class AddInventory : NetworkBehaviour
{
    public Item thisItem;
    
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        

        if (other.gameObject.CompareTag("Player"))
        {
            if (InventoryMannage.Bagupperlimit())
            {
                AddItem(other);
                Destroy(gameObject);
            }
           
        }
    }

    void AddItem(Collider2D other)
    {
        if (!other.GetComponent<NetworkObject>().IsOwner) return;
        Transform playerRoot = other.transform;  // 获取玩家根物体（即 "player"）
        Transform canvasBag = playerRoot.Find("Canvas_bag");
        InventoryMannage invMgr = canvasBag.GetComponent<InventoryMannage>();
        Player_Bag thisBag = invMgr.playerBag;
        thisBag.baglist.Add(thisItem);

            InventoryMannage.Creatnewitem(thisItem);
        
        
        //Debug.Log($"【执行顺序追踪】时间戳：{Time.time:F3}s | 执行方法：{MethodBase.GetCurrentMethod()?.Name} ");
    }

    

}
