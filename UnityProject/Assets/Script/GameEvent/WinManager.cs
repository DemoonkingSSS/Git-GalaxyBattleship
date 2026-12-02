using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class WinManager : MonoBehaviour
{
    public static WinManager Instance;

    [Header("胜利条件 / Victory Condition")]
    [Tooltip("只有这个分组全部消失才判胜利；其它分组（如史莱姆）归零不影响胜负")]
    public string victoryGroupName = "Coin";

    // 使用字典：Key 是预制体名字，Value 是当前存活数量
    // Use Dictionary: Key is prefab name, Value is current alive count
    public Dictionary<string, int> liveCounts = new Dictionary<string, int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 注册：增加某种名字的物体计数
    public void Register(string groupName)
    {
        if (!liveCounts.ContainsKey(groupName)) liveCounts[groupName] = 0;
        liveCounts[groupName]++;
    }

    // 注销：减少计数，并检查胜利
    public void Unregister(string groupName)
    {
        if (liveCounts.ContainsKey(groupName))
        {
            liveCounts[groupName]--;
            CheckVictory();
        }
    }

    private void CheckVictory()
    {
        // 只认指定的分组（默认 Coin）。
        // 史莱姆全部清空不再触发胜利，只有金币吃完才算通关。
        // Only the configured group counts; clearing slimes no longer ends the game.
        if (string.IsNullOrEmpty(victoryGroupName)) return;

        if (liveCounts.TryGetValue(victoryGroupName, out int count) && count <= 0)
        {
            GameEvents.TriggerGameVictory();
        }
    }
}