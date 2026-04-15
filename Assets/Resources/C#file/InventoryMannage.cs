using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryMannage : MonoBehaviour
{
    private static InventoryMannage instance;

    public Player_Bag playerBag;

    public Slot emptslot;

    public GameObject slotGrid;

    public List<GameObject> slots = new List<GameObject>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 可选：跨场景持久化
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        RefreshItem();
    }

    public static bool Bagupperlimit()
    {
        return (instance.playerBag.Bagmaxlist >instance.playerBag.baglist.Count);
    }

    public static void Creatnewitem(Item item)
    {

        Slot newitem = Instantiate(instance.emptslot , instance.slotGrid.transform.position , Quaternion.identity);
        newitem.gameObject.transform.SetParent(instance.slotGrid.transform);

        newitem.SlotItem = item;
        newitem.SlotImage.sprite = item.itemSprite;
        newitem.SlotInfo.text = item.money;
        newitem.transform.localScale = new Vector3(1, 1, 1);
        //Debug.Log($"【执行顺序追踪】时间戳：{Time.time:F3}s | 执行方法：{MethodBase.GetCurrentMethod()?.Name} ");
    }
    
    

    public static void RefreshItem()
    {
        Transform slot_Grid = instance.slotGrid.transform;
        if (slot_Grid != null)
        {
            for (int i = slot_Grid.childCount - 1; i >= 0; i--)
            {
                Destroy(slot_Grid.GetChild(i).gameObject);
            }
        }


        for (int i = 0; i < instance.playerBag.baglist.Count; i++)
        {
            Creatnewitem(instance.playerBag.baglist[i]);
        }
        //Debug.Log($"【执行顺序追踪】时间戳：{Time.time:F3}s | 执行方法：{MethodBase.GetCurrentMethod()?.Name} ");
    }

   
}
