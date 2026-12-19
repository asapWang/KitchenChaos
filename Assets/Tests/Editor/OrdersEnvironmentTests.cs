using NUnit.Framework;

namespace KitchenChaos.Tests
{
    public class OrdersEnvironmentTests
    {
        [Test]
        public void ScoreCalculator_IsInOrdersAssembly()
        {
            string assemblyName = typeof(ScoreCalculator).Assembly.GetName().Name;
            Assert.AreEqual("KitchenChaos.Orders", assemblyName);
        }
    }
}
