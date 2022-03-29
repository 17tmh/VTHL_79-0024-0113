using NUnit.Framework;
using ProfiConfig.Utils;
using System;
using ProfiConfig.Model;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class When_have_possible_Manufacturer_string
    {
        [Test]
        public void Should_be_parsable_1()
        {
            string input = "Manufacturer0001 (m1)";
            ManufacturerInfo.TryParse(input, out ManufacturerInfo result);
            Assert.AreEqual(input, result.ToString());
        }

        [Test]
        [TestCase("Manufacturer0001(m1)")]
        [TestCase(" Manufacturer0001 (m1)")]
        [TestCase("Manufacturer0001 (m1) ")]
        public void asdf(string input)
        {
            Assert.That(!ManufacturerInfo.TryParse(input, out ManufacturerInfo result));
        }
    }
}
