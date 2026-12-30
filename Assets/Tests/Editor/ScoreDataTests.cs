using NUnit.Framework;

namespace KitchenChaos.Tests
{
    public class ScoreDataTests
    {
        [Test]
        public void Equals_SameFieldValues_ReturnsTrue()
        {
            ScoreData a = new ScoreData
            {
                score = 100,
                comboCount = 2,
                maxCombo = 3,
                deliveredCount = 4
            };
            ScoreData b = a;

            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(a.Equals((object)b));
        }

        [Test]
        public void Equals_AnyFieldDiffers_ReturnsFalse()
        {
            ScoreData origin = new ScoreData
            {
                score = 100,
                comboCount = 2,
                maxCombo = 3,
                deliveredCount = 4
            };

            ScoreData differentScore = origin;
            differentScore.score = 200;
            ScoreData differentComboCount = origin;
            differentComboCount.comboCount = 1;
            ScoreData differentMaxCombo = origin;
            differentMaxCombo.maxCombo = 5;
            ScoreData differentDeliveredCount = origin;
            differentDeliveredCount.deliveredCount = 5;

            Assert.IsFalse(origin.Equals(differentScore));
            Assert.IsFalse(origin.Equals(differentComboCount));
            Assert.IsFalse(origin.Equals(differentMaxCombo));
            Assert.IsFalse(origin.Equals(differentDeliveredCount));
            Assert.IsFalse(origin.Equals(null));
        }
    }
}
