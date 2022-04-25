using NUnit.Framework;
using System;
using System.Diagnostics;

namespace ProfiConfig.Common.Model
{
    [TestFixture]
    public class ManufacturerInfoTest
    {
        [Test]
        [TestCase("Manufacturer0001 (m1)")]
        public void ShouldBeValidManufacturerInfo(string input)
        {
            Assert.That(ManufacturerInfo.TryParse(input, out ManufacturerInfo _), Is.True);
        }

        [Test]
        [TestCase("Manufacturer0001(m1)")]
        [TestCase(" Manufacturer0001 (m1)")]
        [TestCase("Manufacturer0001 (m1) ")]
        public void ShouldNotBeValidManufacturerInfo(string input)
        {
            Assert.That(ManufacturerInfo.TryParse(input, out ManufacturerInfo _), Is.False);
        }
    }
}
