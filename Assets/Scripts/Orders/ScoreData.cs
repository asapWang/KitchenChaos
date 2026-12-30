using System;
using Unity.Netcode;

// 整局计分状态的快照。后面联网时会把四个字段作为一个整体同步，
// 避免客户端看到“分数更新了但连击还没更新”的中间状态。
public struct ScoreData : INetworkSerializable, IEquatable<ScoreData>
{
    // 当前总分
    public int score;

    // 当前连续成功次数，0 表示连击中断
    public int comboCount;

    // 本局最高连击，连击中断后也不会减少，用于结算展示
    public int maxCombo;

    // 本局成功上菜的数量
    public int deliveredCount;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref score);
        serializer.SerializeValue(ref comboCount);
        serializer.SerializeValue(ref maxCombo);
        serializer.SerializeValue(ref deliveredCount);
    }

    // 四个字段全部相同，才认为整局计分状态没有变化。
    public bool Equals(ScoreData other)
    {
        return score == other.score &&
               comboCount == other.comboCount &&
               maxCombo == other.maxCombo &&
               deliveredCount == other.deliveredCount;
    }

    public override bool Equals(object obj)
    {
        return obj is ScoreData other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(score, comboCount, maxCombo, deliveredCount);
    }
}
