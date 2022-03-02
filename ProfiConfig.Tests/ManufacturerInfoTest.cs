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
        public void Should_not_be_parsable_1()
        {
            string input = "Manufacturer0001(m1)";
            Assert.IsFalse(ManufacturerInfo.TryParse(input, out ManufacturerInfo result));
        }

        [Test]
        public void Should_not_be_parsable_2()
        {
            string input = "Manufacturer0001(m1)";
            Assert.IsFalse(ManufacturerInfo.TryParse(input, out ManufacturerInfo result));
        }

        [Test]
        public void Should_not_be_parsable_3()
        {
            string input = " Manufacturer0001 (m1)";
            Assert.IsFalse(ManufacturerInfo.TryParse(input, out ManufacturerInfo result));
        }

        [Test]
        public void Should_not_be_parsable_4()
        {
            string input = "Manufacturer0001 (m1) ";
            Assert.IsFalse(ManufacturerInfo.TryParse(input, out ManufacturerInfo result));
        }
    }
}
