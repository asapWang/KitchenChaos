// 单个订单的数据。当前只保存字段，联网同步相关能力等进入网络阶段再单独添加。
public struct OrderData
{
    // 订单唯一编号，用于区分界面上不同的订单，避免订单被移除后复用位置造成混乱
    public int orderId;

    // 对应 RecipeSOList.recipeSOs 中的下标
    public int recipeIndex;

    // 订单总存活时间，用于计算小费比例和显示进度
    public float totalTime;

    // 订单剩余存活时间，由服务端更新并同步给客户端显示
    public float remainingTime;
}
