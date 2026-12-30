using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class DeliveryUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recipeTemplate;

    private NetworkList<OrderData> orderList;
    //记录每个订单对应的 UI，key 是 orderId，方便按订单单独增删
    private readonly Dictionary<int, RecipeTemplateUI> orderViews = new Dictionary<int, RecipeTemplateUI>();

    //一开始就把订单UI模板隐藏起来，等到生成订单时再根据这个模板生成订单UI，隐藏起来的模版不会占用UI空间
    private void Awake() {
        recipeTemplate.gameObject.SetActive(false);
    }

    //订阅同步订单列表的变化，这样订单增加或删除时 UI 只更新对应的那一项
    private void Start() {
        orderList = DeliveryManager.Instance.GetOrderList();
        orderList.OnListChanged += OrderList_OnListChanged;
        //初次进入游戏或中途加入时，先按当前订单列表把界面补齐
        RefreshAllOrders();
    }

    private void OnDestroy() {
        if (orderList != null) {
            orderList.OnListChanged -= OrderList_OnListChanged;
        }
    }

    private void OrderList_OnListChanged(NetworkListEvent<OrderData> changeEvent) {
        switch (changeEvent.Type) {
            case NetworkListEvent<OrderData>.EventType.Add:
                AddOrderView(changeEvent.Value);
                break;
            case NetworkListEvent<OrderData>.EventType.Remove:
            case NetworkListEvent<OrderData>.EventType.RemoveAt:
                RemoveOrderView(changeEvent.Value.orderId);
                break;
            case NetworkListEvent<OrderData>.EventType.Full:
                RefreshAllOrders();
                break;
            case NetworkListEvent<OrderData>.EventType.Value:
                UpdateOrderTime(changeEvent.Value);
                break;
        }
    }

    //订单剩余时间变化时，只刷新这一条订单的进度条
    private void UpdateOrderTime(OrderData order) {
        if (!orderViews.TryGetValue(order.orderId, out RecipeTemplateUI orderView)) return;
        orderView.SetRemainingTime(order.remainingTime, order.totalTime);
    }

    //全量对齐：用于首次显示和收到完整列表时
    private void RefreshAllOrders() {
        foreach (Transform child in container) {
            if (child == recipeTemplate) continue;
            Destroy(child.gameObject);
        }
        orderViews.Clear();

        for (int i = 0; i < orderList.Count; i++) {
            AddOrderView(orderList[i]);
        }
    }

    //根据一条订单数据创建一个订单 UI
    private void AddOrderView(OrderData order) {
        if (orderViews.ContainsKey(order.orderId)) return;

        RecipeSO recipeSO = DeliveryManager.Instance.GetRecipeSO(order.recipeIndex);
        Transform recipeTransform = Instantiate(recipeTemplate, container);
        recipeTransform.gameObject.SetActive(true);
        RecipeTemplateUI orderView = recipeTransform.GetComponent<RecipeTemplateUI>();
        orderView.SetRecipe(recipeSO);
        orderView.SetRemainingTime(order.remainingTime, order.totalTime);
        orderViews.Add(order.orderId, orderView);
    }

    //移除一个订单对应的 UI
    private void RemoveOrderView(int orderId) {
        if (!orderViews.TryGetValue(orderId, out RecipeTemplateUI orderView)) return;
        orderViews.Remove(orderId);
        Destroy(orderView.gameObject);
    }
}
