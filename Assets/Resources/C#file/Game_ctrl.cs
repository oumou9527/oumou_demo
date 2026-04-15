using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Game_ctrl : NetworkBehaviour
{
    public static Game_ctrl instance;
   public Vector2 GetSpawnPos()
    {
        Vector2 pos = new Vector2();

        Vector2 offset = (Vector2)transform.up * Random.Range(-10, 10f) + (Vector2)transform.right * Random.Range(-10, 10f);
        
        pos = pos + offset;

        return pos;
    }
}
