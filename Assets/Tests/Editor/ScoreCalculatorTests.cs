using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace KitchenChaos.Tests
{
    public class ScoreCalculatorTests
    {
        private ScoreRulesSO rules;

        [SetUp]
        public void SetUp()
        {
            rules = ScriptableObject.CreateInstance<ScoreRulesSO>();
            rules.baseScore = 100;
            rules.maxTip = 50;
            rules.comboStep = 0.25f;
            rules.maxComboMultiplier = 2f;
            rules.starThresholds = new[] { 300, 600, 1000 };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(rules);
        }

        [Test]
        public void CalculateTip_FullTime_ReturnsMaxTip()
        {
            Assert.AreEqual(50, ScoreCalculator.CalculateTip(30f, 30f, rules));
        }

        [Test]
        public void CalculateTip_HalfTime_ReturnsHalfMaxTip()
        {
            Assert.AreEqual(25, ScoreCalculator.CalculateTip(15f, 30f, rules));
        }

        [Test]
        public void CalculateTip_RoundsToNearestInt()
        {
            Assert.AreEqual(17, ScoreCalculator.CalculateTip(10f, 30f, rules));
        }

        [Test]
        public void CalculateTip_RemainingExceedsTotal_ClampsToMaxTip()
        {
            Assert.AreEqual(50, ScoreCalculator.CalculateTip(60f, 30f, rules));
        }

        [Test]
        public void CalculateTip_InvalidInputs_ReturnsZero()
        {
            Assert.AreEqual(0, ScoreCalculator.CalculateTip(0f, 30f, rules));
            Assert.AreEqual(0, ScoreCalculator.CalculateTip(-5f, 30f, rules));
            Assert.AreEqual(0, ScoreCalculator.CalculateTip(10f, 0f, rules));
            Assert.AreEqual(0, ScoreCalculator.CalculateTip(10f, 30f, null));
        }

        [Test]
        public void CalculateComboMultiplier_NoCombo_ReturnsOne()
        {
            Assert.AreEqual(1f, ScoreCalculator.CalculateComboMultiplier(0, rules));
            Assert.AreEqual(1f, ScoreCalculator.CalculateComboMultiplier(-1, rules));
            Assert.AreEqual(1f, ScoreCalculator.CalculateComboMultiplier(1, rules));
        }

        [Test]
        public void CalculateComboMultiplier_IncreasesByStepForConsecutiveSuccesses()
        {
            Assert.AreEqual(1.25f, ScoreCalculator.CalculateComboMultiplier(2, rules));
            Assert.AreEqual(1.5f, ScoreCalculator.CalculateComboMultiplier(3, rules));
            Assert.AreEqual(1.75f, ScoreCalculator.CalculateComboMultiplier(4, rules));
        }

        [Test]
        public void CalculateComboMultiplier_CapsAtMaxMultiplier()
        {
            Assert.AreEqual(2f, ScoreCalculator.CalculateComboMultiplier(5, rules));
            Assert.AreEqual(2f, ScoreCalculator.CalculateComboMultiplier(10, rules));
        }

        [Test]
        public void CalculateComboMultiplier_NullRules_ReturnsOne()
        {
            Assert.AreEqual(1f, ScoreCalculator.CalculateComboMultiplier(3, null));
        }

        [Test]
        public void CalculateScoreDelta_FirstSuccess_AddsBaseAndTip()
        {
            Assert.AreEqual(150, ScoreCalculator.CalculateScoreDelta(100, 50, 1, rules));
        }

        [Test]
        public void CalculateScoreDelta_WithCombo_RoundsFinalResult()
        {
            // (100 + 25) * 1.25 = 156.25，最终取整为 156
            Assert.AreEqual(156, ScoreCalculator.CalculateScoreDelta(100, 25, 2, rules));
        }

        [Test]
        public void CalculateScoreDelta_ComboCappedAtMaxMultiplier()
        {
            Assert.AreEqual(300, ScoreCalculator.CalculateScoreDelta(100, 50, 5, rules));
            Assert.AreEqual(300, ScoreCalculator.CalculateScoreDelta(100, 50, 10, rules));
        }

        [Test]
        public void CalculateScoreDelta_NegativeInputsAreTreatedAsZero()
        {
            Assert.AreEqual(100, ScoreCalculator.CalculateScoreDelta(100, -10, 1, rules));
            Assert.AreEqual(0, ScoreCalculator.CalculateScoreDelta(-100, 0, 1, rules));
            Assert.AreEqual(100, ScoreCalculator.CalculateScoreDelta(100, 0, 3, null));
        }

        [Test]
        public void CalculateStars_BelowFirstThreshold_ReturnsZero()
        {
            Assert.AreEqual(0, ScoreCalculator.CalculateStars(0, rules));
            Assert.AreEqual(0, ScoreCalculator.CalculateStars(299, rules));
        }

        [Test]
        public void CalculateStars_CountsEachReachedThreshold()
        {
            Assert.AreEqual(1, ScoreCalculator.CalculateStars(300, rules));
            Assert.AreEqual(1, ScoreCalculator.CalculateStars(599, rules));
            Assert.AreEqual(2, ScoreCalculator.CalculateStars(600, rules));
            Assert.AreEqual(2, ScoreCalculator.CalculateStars(999, rules));
        }

        [Test]
        public void CalculateStars_DoesNotExceedThresholdCount()
        {
            Assert.AreEqual(3, ScoreCalculator.CalculateStars(1000, rules));
            Assert.AreEqual(3, ScoreCalculator.CalculateStars(9999, rules));
        }

        [Test]
        public void CalculateStars_NullRulesOrThresholds_ReturnsZero()
        {
            Assert.AreEqual(0, ScoreCalculator.CalculateStars(1000, null));
            rules.starThresholds = null;
            Assert.AreEqual(0, ScoreCalculator.CalculateStars(1000, rules));
        }

        [Test]
        public void ApplySuccessfulDelivery_FirstSuccess_UpdatesAllFields()
        {
            ScoreData current = new ScoreData();

            DeliveryScoreResult result = ScoreCalculator.ApplySuccessfulDelivery(
                current, 100, 30f, 30f, rules);

            Assert.AreEqual(50, result.tip);
            Assert.AreEqual(1f, result.multiplier);
            Assert.AreEqual(150, result.scoreDelta);
            Assert.AreEqual(150, result.scoreData.score);
            Assert.AreEqual(1, result.scoreData.comboCount);
            Assert.AreEqual(1, result.scoreData.maxCombo);
            Assert.AreEqual(1, result.scoreData.deliveredCount);
        }

        [Test]
        public void ApplySuccessfulDelivery_SecondSuccess_UsesNewComboAndKeepsMaxCombo()
        {
            ScoreData current = new ScoreData
            {
                score = 150,
                comboCount = 1,
                maxCombo = 3,
                deliveredCount = 1
            };

            DeliveryScoreResult result = ScoreCalculator.ApplySuccessfulDelivery(
                current, 100, 15f, 30f, rules);

            Assert.AreEqual(25, result.tip);
            Assert.AreEqual(1.25f, result.multiplier);
            Assert.AreEqual(156, result.scoreDelta);
            Assert.AreEqual(306, result.scoreData.score);
            Assert.AreEqual(2, result.scoreData.comboCount);
            Assert.AreEqual(3, result.scoreData.maxCombo);
            Assert.AreEqual(2, result.scoreData.deliveredCount);
        }

        [Test]
        public void ApplySuccessfulDelivery_DoesNotModifyOriginalScoreData()
        {
            ScoreData current = new ScoreData
            {
                score = 150,
                comboCount = 1,
                maxCombo = 1,
                deliveredCount = 1
            };

            ScoreCalculator.ApplySuccessfulDelivery(current, 100, 30f, 30f, rules);

            Assert.AreEqual(150, current.score);
            Assert.AreEqual(1, current.comboCount);
            Assert.AreEqual(1, current.maxCombo);
            Assert.AreEqual(1, current.deliveredCount);
        }

        [Test]
        public void ResetCombo_ClearsCurrentComboOnly()
        {
            ScoreData current = new ScoreData
            {
                score = 300,
                comboCount = 4,
                maxCombo = 5,
                deliveredCount = 3
            };

            ScoreData result = ScoreCalculator.ResetCombo(current);

            Assert.AreEqual(300, result.score);
            Assert.AreEqual(0, result.comboCount);
            Assert.AreEqual(5, result.maxCombo);
            Assert.AreEqual(3, result.deliveredCount);
        }

        [Test]
        public void ResetCombo_AlreadyZero_KeepsOtherFields()
        {
            ScoreData current = new ScoreData
            {
                score = 150,
                comboCount = 0,
                maxCombo = 2,
                deliveredCount = 1
            };

            ScoreData result = ScoreCalculator.ResetCombo(current);

            Assert.AreEqual(150, result.score);
            Assert.AreEqual(0, result.comboCount);
            Assert.AreEqual(2, result.maxCombo);
            Assert.AreEqual(1, result.deliveredCount);
        }

        [Test]
        public void ResetCombo_DoesNotModifyOriginalScoreData()
        {
            ScoreData current = new ScoreData
            {
                score = 300,
                comboCount = 4,
                maxCombo = 5,
                deliveredCount = 3
            };

            ScoreCalculator.ResetCombo(current);

            Assert.AreEqual(4, current.comboCount);
        }

        [Test]
        public void IsRecipeMatch_SameIngredientsDifferentOrder_ReturnsTrue()
        {
            Assert.IsTrue(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 2, 3 }, new[] { 3, 1, 2 }));
        }

        [Test]
        public void IsRecipeMatch_DifferentCountOrIngredient_ReturnsFalse()
        {
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 2, 3 }, new[] { 1, 2 }));
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 2, 3 }, new[] { 1, 2, 4 }));
        }

        [Test]
        public void IsRecipeMatch_HandlesDuplicateIngredientsAsMultiset()
        {
            Assert.IsTrue(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 1 }, new[] { 1, 1 }));
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 2 }, new[] { 1, 1 }));
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(
                new[] { 1, 1, 2 }, new[] { 1, 2, 2 }));
        }

        [Test]
        public void IsRecipeMatch_EmptyOrNull_ReturnsFalse()
        {
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(new int[0], new int[0]));
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(null, new[] { 1 }));
            Assert.IsFalse(ScoreCalculator.IsRecipeMatch(new[] { 1 }, null));
        }

        [Test]
        public void FindBestOrderIndex_PicksMatchingOrderWithLeastRemainingTime()
        {
            List<OrderData> orders = new List<OrderData>
            {
                new OrderData { orderId = 1, recipeIndex = 0, totalTime = 30f, remainingTime = 10f },
                new OrderData { orderId = 2, recipeIndex = 1, totalTime = 30f, remainingTime = 5f },
                new OrderData { orderId = 3, recipeIndex = 0, totalTime = 30f, remainingTime = 3f }
            };
            Dictionary<int, int[]> recipes = new Dictionary<int, int[]>
            {
                { 0, new[] { 1, 2 } },
                { 1, new[] { 1, 2, 3 } }
            };

            int index = ScoreCalculator.FindBestOrderIndex(
                orders, new[] { 2, 1 }, recipeIndex => recipes[recipeIndex]);

            Assert.AreEqual(2, index);
        }

        [Test]
        public void FindBestOrderIndex_SkipsExpiredAndReturnsMinusOneWhenNoMatch()
        {
            List<OrderData> orders = new List<OrderData>
            {
                new OrderData { orderId = 1, recipeIndex = 0, totalTime = 30f, remainingTime = 0f }
            };
            Dictionary<int, int[]> recipes = new Dictionary<int, int[]>
            {
                { 0, new[] { 1, 2 } }
            };

            Assert.AreEqual(-1, ScoreCalculator.FindBestOrderIndex(
                orders, new[] { 1, 2 }, recipeIndex => recipes[recipeIndex]));
            Assert.AreEqual(-1, ScoreCalculator.FindBestOrderIndex(
                orders, new[] { 9 }, recipeIndex => recipes[recipeIndex]));
            Assert.AreEqual(-1, ScoreCalculator.FindBestOrderIndex(
                new List<OrderData>(), new[] { 1, 2 }, recipeIndex => recipes[recipeIndex]));
        }

        [Test]
        public void FindBestOrderIndex_EqualRemainingTime_ReturnsFirstMatch()
        {
            List<OrderData> orders = new List<OrderData>
            {
                new OrderData { orderId = 1, recipeIndex = 0, totalTime = 30f, remainingTime = 10f },
                new OrderData { orderId = 2, recipeIndex = 0, totalTime = 30f, remainingTime = 10f }
            };

            int index = ScoreCalculator.FindBestOrderIndex(
                orders, new[] { 1, 2 }, _ => new[] { 1, 2 });

            Assert.AreEqual(0, index);
        }
    }
}
