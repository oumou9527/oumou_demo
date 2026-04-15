using UnityEngine;
using Unity.Netcode;

public class CameraFollow : MonoBehaviour
{
    private Transform target;
    public Vector3 offset = new Vector3(0, 0, -10); // 正交摄像机常用偏移

    private void LateUpdate()
    {
        if (target == null)
        {
            // 查找本地玩家（假设玩家对象有 NetworkObject 且是本地所有者的）
            foreach (var player in FindObjectsOfType<NetworkObject>())
            {
                if (player.IsOwner && player.CompareTag("Player")) // 确保玩家有标签
                {
                    target = player.transform;
                    break;
                }
            }
        }
        else
        {
            transform.position = target.position + offset;
        }
    }
}