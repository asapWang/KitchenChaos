using UnityEngine;

// 订单与计分规则配置。运行时由 ScoreCalculator 读取，避免把数值写死在代码里。
[CreateAssetMenu(fileName = "ScoreRulesSO", menuName = "Scriptable Objects/ScoreRulesSO")]
public class ScoreRulesSO : ScriptableObject
{
    [Header("订单")]
    public float orderLifetime = 30f;
    public float orderSpawnInterval = 8f;
    public int maxActiveOrders = 4;
    // 服务端低频回写订单剩余时间的间隔，后续联网阶段使用
    public float orderTimeSyncInterval = 0.2f;

    [Header("计分")]
    public int baseScore = 100;
    public int maxTip = 50;
    public float comboStep = 0.25f;
    public float maxComboMultiplier = 2f;

    [Header("星级")]
    // 从小到大排列：1 星、2 星、3 星分数线
    public int[] starThresholds = { 300, 600, 1000 };
}
