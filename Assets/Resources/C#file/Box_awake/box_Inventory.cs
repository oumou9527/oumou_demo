using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Box_InventoryMannage : MonoBehaviour
{
    private static Box_InventoryMannage instance_box;

    public Player_Bag playerBag;

    public Slot emptslot;

    public GameObject slotGrid;

    public List<GameObject> slots = new List<GameObject>();

    public static Box_InventoryMannage Instance => instance_box;

    private void Awake()
    {
        if (instance_box == null)
        {
            instance_box = this;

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

    public void InitializePlayerBag()
    {
        
            int boxId = Box_tect.Instance.getid();

            // 根据id构建资源路径
            string itemPath = "bag_item/box-" + boxId;

        // 加载对应的bag_item资源
        playerBag = Resources.Load<Player_Bag>(itemPath);

          
            
            if (playerBag != null)
            {
                Debug.Log($"已加载默认 playerBag: {playerBag.name}");
            }
        
    }

    public static bool Bagupperlimit()
    {
        return (instance_box.playerBag.Bagmaxlist > instance_box.playerBag.baglist.Count);
    }

    public static void Creatnewitem(Item item)
    {

        Slot newitem = Instantiate(instance_box.emptslot, instance_box.slotGrid.transform.position, Quaternion.identity);
        newitem.gameObject.transform.SetParent(instance_box.slotGrid.transform);

        newitem.SlotItem = item;
        newitem.SlotImage.sprite = item.itemSprite;
        newitem.SlotInfo.text = item.money;
        newitem.transform.localScale = new Vector3(1, 1, 1);
        Debug.Log($"【执行顺序追踪】时间戳：{Time.time:F3}s | 执行方法：{MethodBase.GetCurrentMethod()?.Name} ");
    }



    public static void RefreshItem()
    {
        Transform slot_Grid = instance_box.slotGrid.transform;
        if (slot_Grid != null)
        {
            for (int i = slot_Grid.childCount - 1; i >= 0; i--)
            {
                Destroy(slot_Grid.GetChild(i).gameObject);
            }
        }

        for (int i = 0; i < instance_box.playerBag.baglist.Count; i++)
        {
            Creatnewitem(instance_box.playerBag.baglist[i]);
        }
        Debug.Log($"【执行顺序追踪】时间戳：{Time.time:F3}s | 执行方法：{MethodBase.GetCurrentMethod()?.Name} ");
    }





}
