using System;
using Unity.Netcode;

// 单个订单的数据。只包含非托管字段，满足 NGO NetworkList<T> 的约束。
public struct OrderData : INetworkSerializable, IEquatable<OrderData>
{
    // 订单唯一编号，用于区分界面上不同的订单，避免订单被移除后复用位置造成混乱
    public int orderId;

    // 对应 RecipeSOList.recipeSOs 中的下标
    public int recipeIndex;

    // 订单总存活时间，用于计算小费比例和显示进度
    public float totalTime;

    // 订单剩余存活时间，由服务端更新并同步给客户端显示
    public float remainingTime;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref orderId);
        serializer.SerializeValue(ref recipeIndex);
        serializer.SerializeValue(ref totalTime);
        serializer.SerializeValue(ref remainingTime);
    }

    // 字段完全一致才算同一个订单数据，NetworkList 也用相等性判断元素是否发生变化。
    public bool Equals(OrderData other)
    {
        return orderId == other.orderId &&
               recipeIndex == other.recipeIndex &&
               totalTime == other.totalTime &&
               remainingTime == other.remainingTime;
    }

    public override bool Equals(object obj)
    {
        return obj is OrderData other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, recipeIndex, totalTime, remainingTime);
    }
}
