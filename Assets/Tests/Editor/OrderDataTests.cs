using NUnit.Framework;

namespace KitchenChaos.Tests
{
    public class OrderDataTests
    {
        [Test]
        public void Equals_SameFieldValues_ReturnsTrue()
        {
            OrderData a = new OrderData
            {
                orderId = 1,
                recipeIndex = 2,
                totalTime = 30f,
                remainingTime = 12.5f
            };
            OrderData b = a;

            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(a.Equals((object)b));
        }

        [Test]
        public void Equals_AnyFieldDiffers_ReturnsFalse()
        {
            OrderData origin = new OrderData
            {
                orderId = 1,
                recipeIndex = 2,
                totalTime = 30f,
                remainingTime = 12.5f
            };

            OrderData differentOrderId = origin;
            differentOrderId.orderId = 2;
            OrderData differentRecipeIndex = origin;
            differentRecipeIndex.recipeIndex = 3;
            OrderData differentTotalTime = origin;
            differentTotalTime.totalTime = 20f;
            OrderData differentRemainingTime = origin;
            differentRemainingTime.remainingTime = 10f;

            Assert.IsFalse(origin.Equals(differentOrderId));
            Assert.IsFalse(origin.Equals(differentRecipeIndex));
            Assert.IsFalse(origin.Equals(differentTotalTime));
            Assert.IsFalse(origin.Equals(differentRemainingTime));
            Assert.IsFalse(origin.Equals(null));
        }
    }
}
