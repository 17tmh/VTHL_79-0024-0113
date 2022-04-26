using NUnit.Framework;

namespace ProfiConfig.Common.Model
{
    [TestFixture]
    public class ManufacturerInfoTest
    {
        [Test]
        [TestCase("Manufacturer0001 (m1)")]
        public void ShouldBeValidManufacturerInfo(string input)
        {
            Assert.That(Manufacturer.TryParse(input, out Manufacturer _), Is.True);
        }

        [Test]
        [TestCase("Manufacturer0001(m1)")]
        [TestCase(" Manufacturer0001 (m1)")]
        [TestCase("Manufacturer0001 (m1) ")]
        public void ShouldNotBeValidManufacturerInfo(string input)
        {
            Assert.That(Manufacturer.TryParse(input, out Manufacturer _), Is.False);
        }
    }
}
