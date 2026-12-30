//一次上菜结果的反馈数据，用于弹窗显示本次得分、小费和连击倍率
public struct DeliveryFeedback
{
    public bool isSuccess;
    public int scoreDelta;
    public int tip;
    public float multiplier;
    public int comboCount;
}
