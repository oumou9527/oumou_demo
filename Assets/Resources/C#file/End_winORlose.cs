using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class End_winORlose : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (!IsOwner) return;

        StartCoroutine(CalculateTotalMoney());
    }

    IEnumerator CalculateTotalMoney()
    {
        // 等待一帧，确保 UI 已完全初始化
        yield return new WaitForEndOfFrame();

        int totalMoney = 0;
        Transform player =  GameObject.FindWithTag("Player").transform;
        Transform bagtransform = player.Find("Canvas_bag/bag/slotgrid").transform;
        if (bagtransform == null)
        {
            Debug.LogError("slotgrid not found!");
            yield break;
        }

        foreach (Transform child in bagtransform)
        {
            Transform moneyTransform = child.Find("button/money");
            if (moneyTransform == null) continue; // 跳过没有 money 子物体的格子

            Text text = moneyTransform.GetComponent<Text>();
            if (text == null) continue;


            int moneyValue = ParseMoneyText(text.text);
            totalMoney += moneyValue;
        }

        Transform text_transform = transform.Find("Panel/Text(TMP)");
        if (text_transform == null)
        {
            Debug.LogError("Text(TMP) not found on this object!");
            yield break;
        }
        Text endtext = text_transform.GetComponent<Text>();
        if (endtext == null) yield break;

        int i = damageableCharacter.instan.health * 20;
        int x = totalMoney + i;

        endtext.text = $"you get {totalMoney}G, Deduct {i}, In total {x}";
    }

    private int ParseMoneyText(string moneyText)
    {
        

        // 移除所有空格和"G"字符（不区分大小写）
        string cleanText = moneyText.Replace(" ", "").ToUpper().Replace("G", "");

        // 尝试解析为整数
        if (int.TryParse(cleanText, out int result))
        {
            return result;
        }
        else
        {
            Debug.LogWarning($"无法解析money文本: '{moneyText}'，清理后: '{cleanText}'");
            return 0;
        }
    }
}