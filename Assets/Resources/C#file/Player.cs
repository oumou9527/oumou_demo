using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class Player : NetworkBehaviour
{
    public static Player LocalPlayer;

    // 不再使用 Awake
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            
            DontDestroyOnLoad(gameObject);
            LocalPlayer = this;
            Debug.Log("LocalPlayer set to " + name);
        }
    }

    public bool local_player()
    {

        if (!this.GetComponent<NetworkObject>().IsOwner) 
            return true;
        return false;
    }
}
