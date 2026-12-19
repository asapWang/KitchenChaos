using System;
using System.Collections.Generic;
using UnityEngine;

// 订单与计分的纯逻辑，后续会逐步加入连击、星级和订单匹配方法。
public static class ScoreCalculator
{
    // 小费：剩余时间越多，小费越高，最高为 rules.maxTip。
    public static int CalculateTip(float remainingTime, float totalTime, ScoreRulesSO rules)
    {
        if (rules == null || rules.maxTip <= 0 || totalTime <= 0f || remainingTime <= 0f)
        {
            return 0;
        }

        float ratio = Mathf.Clamp01(remainingTime / totalTime);
        return Mathf.RoundToInt(rules.maxTip * ratio);
    }

    // 连击倍率：第 1 次成功为 1 倍，之后每次增加 comboStep，最高不超过 maxComboMultiplier。
    public static float CalculateComboMultiplier(int comboCount, ScoreRulesSO rules)
    {
        if (rules == null || comboCount <= 0)
        {
            return 1f;
        }

        float multiplier = 1f + (comboCount - 1) * rules.comboStep;
        float maxMultiplier = Mathf.Max(1f, rules.maxComboMultiplier);
        return Mathf.Clamp(multiplier, 1f, maxMultiplier);
    }

    // 单次得分：(基础分 + 小费) * 连击倍率，最后四舍五入取整。
    public static int CalculateScoreDelta(int baseScore, int tip, int comboCount, ScoreRulesSO rules)
    {
        int safeBaseScore = Mathf.Max(0, baseScore);
        int safeTip = Mathf.Max(0, tip);
        float multiplier = CalculateComboMultiplier(comboCount, rules);
        return Mathf.Max(0, Mathf.RoundToInt((safeBaseScore + safeTip) * multiplier));
    }

    // 星级：统计分数达到了多少个分数线，最多等于 starThresholds 的长度。
    public static int CalculateStars(int score, ScoreRulesSO rules)
    {
        if (rules == null || rules.starThresholds == null)
        {
            return 0;
        }

        int stars = 0;
        for (int i = 0; i < rules.starThresholds.Length; i++)
        {
            if (score >= rules.starThresholds[i])
            {
                stars++;
            }
        }
        return stars;
    }

    // 成功上菜：连击加 1，按新连击算小费和得分，并更新总分、最高连击和成功数。
    public static DeliveryScoreResult ApplySuccessfulDelivery(
        ScoreData current,
        int baseScore,
        float remainingTime,
        float totalTime,
        ScoreRulesSO rules)
    {
        int nextCombo = current.comboCount + 1;
        int tip = CalculateTip(remainingTime, totalTime, rules);
        float multiplier = CalculateComboMultiplier(nextCombo, rules);
        int scoreDelta = CalculateScoreDelta(baseScore, tip, nextCombo, rules);

        ScoreData next = new ScoreData
        {
            score = current.score + scoreDelta,
            comboCount = nextCombo,
            maxCombo = Mathf.Max(current.maxCombo, nextCombo),
            deliveredCount = current.deliveredCount + 1
        };

        return new DeliveryScoreResult
        {
            scoreData = next,
            scoreDelta = scoreDelta,
            tip = tip,
            multiplier = multiplier
        };
    }

    // 上错菜或订单超时：只清空当前连击，保留已有分数、最高连击和成功数。
    public static ScoreData ResetCombo(ScoreData current)
    {
        ScoreData next = current;
        next.comboCount = 0;
        return next;
    }

    // 按多重集合比较：数量相同，并且每种食材都能在配方中找到未被占用的对应项。
    public static bool IsRecipeMatch(
        IReadOnlyList<int> recipeIngredientIndices,
        IReadOnlyList<int> plateIngredientIndices)
    {
        if (recipeIngredientIndices == null || plateIngredientIndices == null)
        {
            return false;
        }

        if (recipeIngredientIndices.Count == 0 ||
            recipeIngredientIndices.Count != plateIngredientIndices.Count)
        {
            return false;
        }

        bool[] used = new bool[recipeIngredientIndices.Count];
        for (int i = 0; i < plateIngredientIndices.Count; i++)
        {
            bool found = false;
            for (int j = 0; j < recipeIngredientIndices.Count; j++)
            {
                if (!used[j] && recipeIngredientIndices[j] == plateIngredientIndices[i])
                {
                    used[j] = true;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }

    // 返回最匹配的订单下标；多条订单匹配时选剩余时间最少的一条，没有匹配返回 -1。
    public static int FindBestOrderIndex(
        IReadOnlyList<OrderData> orders,
        IReadOnlyList<int> plateIngredientIndices,
        Func<int, IReadOnlyList<int>> getRecipeIngredientIndices)
    {
        if (orders == null || plateIngredientIndices == null || getRecipeIngredientIndices == null)
        {
            return -1;
        }

        int bestIndex = -1;
        float bestRemainingTime = float.MaxValue;

        for (int i = 0; i < orders.Count; i++)
        {
            OrderData order = orders[i];
            if (order.remainingTime <= 0f)
            {
                continue;
            }

            IReadOnlyList<int> recipeIngredientIndices = getRecipeIngredientIndices(order.recipeIndex);
            if (!IsRecipeMatch(recipeIngredientIndices, plateIngredientIndices))
            {
                continue;
            }

            if (order.remainingTime < bestRemainingTime)
            {
                bestRemainingTime = order.remainingTime;
                bestIndex = i;
            }
        }

        return bestIndex;
    }
}
