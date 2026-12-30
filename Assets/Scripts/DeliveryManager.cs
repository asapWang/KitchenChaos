using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.Netcode;

public class DeliveryManager : NetworkBehaviour
{
    [SerializeField] private RecipeSOList recipeSOList;
    [SerializeField] private ScoreRulesSO scoreRules;
    //事件:当订单被送达时，播放送达成功的音效；当订单错误时，播放送达失败的音效
    public event EventHandler OnDeliverFail;
    public event EventHandler OnDeliverSuccess;
    //事件：上菜结果弹窗需要显示本次得分、小费和连击倍率
    public event Action<DeliveryFeedback> OnDeliveryResult;

    public static DeliveryManager Instance { get; private set; }
    //服务端权威订单列表，同步给所有客户端
    private NetworkList<OrderData> orderList;
    //整局计分状态，默认只有服务端能改、所有客户端能读
    private NetworkVariable<ScoreData> scoreData;
    //新订单生命周期计时
    private int nextOrderId;
    private float orderSpawnTimer;
    private float orderTimeSyncTimer;
    private void Awake()
    {
        Instance = this;
        orderList = new NetworkList<OrderData>();
        scoreData = new NetworkVariable<ScoreData>();
    }
    private void Update()
    {
        if (!IsServer)
            return;
        //只在游戏进行中推进订单计时
        if (!GameManager.Instance.IsPlaying())
            return;

        orderSpawnTimer += Time.deltaTime;
        if (orderSpawnTimer >= scoreRules.orderSpawnInterval)
        {
            orderSpawnTimer = 0f;
            if (orderList.Count < scoreRules.maxActiveOrders)
            {
                SpawnOrder();
            }
        }

        orderTimeSyncTimer += Time.deltaTime;
        if (orderTimeSyncTimer < scoreRules.orderTimeSyncInterval)
            return;

        //每隔 orderTimeSyncInterval 秒统一扣一次时间并写回列表，实现低频同步
        float elapsed = orderTimeSyncTimer;
        orderTimeSyncTimer = 0f;

        //倒序遍历，避免 RemoveAt 导致下标错位
        for (int i = orderList.Count - 1; i >= 0; i--)
        {
            OrderData order = orderList[i];
            order.remainingTime -= elapsed;
            if (order.remainingTime <= 0f)
            {
                orderList.RemoveAt(i);
                //订单超时，清空当前连击（不扣分，最高连击和成功数不变）
                scoreData.Value = ScoreCalculator.ResetCombo(scoreData.Value);
                continue;
            }
            orderList[i] = order;
        }
    }
    //服务端生成一个订单并写入同步列表
    private void SpawnOrder()
    {
        nextOrderId++;
        int recipeIndex = UnityEngine.Random.Range(0, recipeSOList.recipeSOs.Length);
        OrderData order = new OrderData
        {
            orderId = nextOrderId,
            recipeIndex = recipeIndex,
            totalTime = scoreRules.orderLifetime,
            remainingTime = scoreRules.orderLifetime
        };
        orderList.Add(order);
    }
    //客户端请求交付盘子，服务端根据盘子内容匹配订单并销毁盘子
    [ServerRpc(RequireOwnership = false)]
    public void RequestDeliverServerRpc(NetworkObjectReference plateNetworkObjectReference)
    {
        //游戏结束或非游戏阶段不再接受交付，避免结算瞬间改分
        if (!GameManager.Instance.IsPlaying())
            return;

        if (!plateNetworkObjectReference.TryGet(out NetworkObject plateNetworkObject))
            return;

        PlateKitchenObject plate = plateNetworkObject.GetComponent<PlateKitchenObject>();
        if (plate == null)
            return;

        //把盘子里的食材转换为下标列表，方便交给纯逻辑匹配
        List<int> plateIngredientIndices = new List<int>();
        foreach (KitchenObjectSO kitchenObjectSO in plate.GetAddedKitchenObjectSOs())
        {
            plateIngredientIndices.Add(GameMultiplayer.Instance.GetKitchenObjectSOIndex(kitchenObjectSO));
        }

        //NetworkList 不能直接作为 IReadOnlyList 传入，先复制一份订单快照
        List<OrderData> orderSnapshot = new List<OrderData>();
        for (int i = 0; i < orderList.Count; i++)
        {
            orderSnapshot.Add(orderList[i]);
        }

        int matchedOrderIndex = ScoreCalculator.FindBestOrderIndex(
            orderSnapshot,
            plateIngredientIndices,
            GetRecipeIngredientIndices
        );

        bool isSuccess = matchedOrderIndex >= 0;
        int scoreDelta = 0;
        int tip = 0;
        float multiplier = 1f;
        if (isSuccess)
        {
            //用匹配订单当前的剩余时间计算小费和连击得分
            OrderData matchedOrder = orderSnapshot[matchedOrderIndex];
            DeliveryScoreResult result = ScoreCalculator.ApplySuccessfulDelivery(
                scoreData.Value,
                scoreRules.baseScore,
                matchedOrder.remainingTime,
                matchedOrder.totalTime,
                scoreRules
            );
            scoreData.Value = result.scoreData;
            orderList.RemoveAt(matchedOrderIndex);
            scoreDelta = result.scoreDelta;
            tip = result.tip;
            multiplier = result.multiplier;
        }
        else
        {
            //上错菜只清空当前连击，不扣分，也不移除订单
            scoreData.Value = ScoreCalculator.ResetCombo(scoreData.Value);
        }

        //无论成功还是失败，盘子都由服务端统一销毁
        KitchenObject.DestroyKitchenObject(plate);
        DeliverResultClientRpc(isSuccess, scoreDelta, tip, multiplier, scoreData.Value.comboCount);
    }

    //通知所有客户端这次上菜结果，由客户端播放音效和更新弹窗
    [ClientRpc]
    private void DeliverResultClientRpc(bool isSuccess, int scoreDelta, int tip, float multiplier, int comboCount)
    {
        if (isSuccess)
        {
            OnDeliverSuccess?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            OnDeliverFail?.Invoke(this, EventArgs.Empty);
        }

        OnDeliveryResult?.Invoke(new DeliveryFeedback
        {
            isSuccess = isSuccess,
            scoreDelta = scoreDelta,
            tip = tip,
            multiplier = multiplier,
            comboCount = comboCount
        });
    }

    //把配方转换为食材下标列表，供 ScoreCalculator 匹配使用
    private IReadOnlyList<int> GetRecipeIngredientIndices(int recipeIndex)
    {
        RecipeSO recipeSO = recipeSOList.recipeSOs[recipeIndex];
        List<int> indices = new List<int>(recipeSO.kitchenObjectSOs.Length);
        foreach (KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOs)
        {
            indices.Add(GameMultiplayer.Instance.GetKitchenObjectSOIndex(kitchenObjectSO));
        }
        return indices;
    }

    //获取订单与计分配置
    public ScoreRulesSO GetScoreRules()
    {
        return scoreRules;
    }
    //获取服务端权威订单列表
    public NetworkList<OrderData> GetOrderList()
    {
        return orderList;
    }
    //获取同步的整局计分状态
    public NetworkVariable<ScoreData> GetScoreData()
    {
        return scoreData;
    }
    //根据订单里的配方下标取出对应的配方配置
    public RecipeSO GetRecipeSO(int recipeIndex)
    {
        return recipeSOList.recipeSOs[recipeIndex];
    }
}