// 一次成功上菜后的结果：既包含更新后的整局计分状态，也包含本次上菜的得分、小费和倍率。
public struct DeliveryScoreResult
{
    public ScoreData scoreData;
    public int scoreDelta;
    public int tip;
    public float multiplier;
}
