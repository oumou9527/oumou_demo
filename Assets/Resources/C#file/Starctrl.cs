using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Starctrl : MonoBehaviour
{
    [SerializeField]
    Transform _canvas;

    TMP_InputField _ip;
    

    // Start is called before the first frame update
    void Start()
    {
        Button createbtn = _canvas.Find("Createbtn").GetComponent<Button>();
        Button joinbtn = _canvas.Find("Joinbtn").GetComponent<Button>();

        createbtn.onClick.AddListener(OncreateClick);
        joinbtn.onClick.AddListener(OnJoinClick);
        _ip = _canvas.Find("IP").GetComponent<TMP_InputField>(); 

    }

    public void OncreateClick()
    {
        var transport = NetworkManager.Singleton.NetworkConfig.NetworkTransport as UnityTransport;
        transport.SetConnectionData(_ip.text,7777);
       
        NetworkManager.Singleton.StartHost();
        Gamemanager.Instance.LoadScene("SampleScene");
    }

    public   void OnJoinClick()
    {
        var transport = NetworkManager.Singleton.NetworkConfig.NetworkTransport as UnityTransport;
        transport.SetConnectionData(_ip.text, 7777);

        NetworkManager.Singleton.StartClient();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
