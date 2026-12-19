// 整局计分状态的快照。后面联网时会把四个字段作为一个整体同步，
// 避免客户端看到“分数更新了但连击还没更新”的中间状态。
public struct ScoreData
{
    // 当前总分
    public int score;

    // 当前连续成功次数，0 表示连击中断
    public int comboCount;

    // 本局最高连击，连击中断后也不会减少，用于结算展示
    public int maxCombo;

    // 本局成功上菜的数量
    public int deliveredCount;
}
