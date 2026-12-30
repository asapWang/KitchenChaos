using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public static DeliveryCounter Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    public override void Interact(Player player)
    {
        if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
        {
            //客户端只发起交付请求，匹配订单和销毁盘子都由服务端处理
            DeliveryManager.Instance.RequestDeliverServerRpc(plateKitchenObject.NetworkObject);
        }
    }
}
