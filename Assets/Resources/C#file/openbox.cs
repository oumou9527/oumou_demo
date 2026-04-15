using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class openbox : MonoBehaviour
{
    public GameObject openboxUI;
    public GameObject openbox_test;
    public bool openboxEnabled = false;
    
    private int x;
   

    private void OnTriggerEnter2D(Collider2D other)
    {   

        openboxEnabled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        openboxEnabled = false;
    }

    private void Start()
    {
        openbox_test.SetActive(false);
        openboxUI.SetActive(false);
    }
    private void Update()
    {   
        Transform transformbox = transform;

        

        if (openboxEnabled==true && Input.GetKeyDown(KeyCode.Space))
        {
            

            foreach (Transform child in transform)
            {
                // 检查子对象名称是否包含数字0-10
                for (int i = 0; i <= 10; i++)
                {
                    if (child.name == i.ToString() && child.name != "Square")
                    {
                        x = i;
                        break;
                    }
                }
                if (child != null && child.name != "Square")
                {
                    openbox_test.SetActive(true);
                    child.gameObject.SetActive(true);
                    int currentBoxId = x;
                    Box_tect.Instance.Readdata(currentBoxId);

                    // 3. 强制更新库存数据
                    Box_InventoryMannage.Instance.InitializePlayerBag();

                    // 4. 更新UI
                    Box_tect.Instance.Ontext();

                }
            }
            Box_InventoryMannage.Instance.InitializePlayerBag();

            Box_tect.Instance.Readdata(Box_tect.Instance.id);
            Box_tect.Instance.Ontext();
            
        }
        else if(openboxEnabled == false)
        {
            string boxid = Box_tect.Instance.id.ToString();
            bool isChildTriggered = transformbox.Find(boxid)?.GetComponent<Collider2D>()?.OverlapCollider(new ContactFilter2D(), new Collider2D[1]) > 0;
            if (transformbox.Find(boxid) != null)
            {   
                if (isChildTriggered)
                {
                    openbox_test.SetActive(false);
                    openboxUI.SetActive(false);
                    transformbox.Find(boxid).gameObject.SetActive(false);
                }
                
            }
            
           
            Transform slotGrid = openboxUI.transform.Find("box/slotgrid(box)");
            if (slotGrid != null)
            {
                for (int i = slotGrid.childCount - 1; i >= 0; i--)
                {
                    Destroy(slotGrid.GetChild(i).gameObject);
                }
            }
        }
    }

    
    
}
