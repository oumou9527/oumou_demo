using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New InventoryBag", menuName = "Inventory/New InventoryBag")]
public class Player_Bag : ScriptableObject
{
    public int Bagmaxlist; 
    public List<Item> baglist = new List<Item>();
}
