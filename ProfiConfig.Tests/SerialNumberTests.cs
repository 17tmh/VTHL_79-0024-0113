using NUnit.Framework;
using ProfiConfig.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class When_have_serialnumber_string
    {
        [Test]
        public void Should_be_parsable01()
        {
            SerialNumber.TryParse("1234567891234567", out SerialNumber result);
            Assert.AreEqual(1234567891234567, result.ToNumber());
        }

        [Test]
        public void Should_be_parsable02()
        {
            SerialNumber.TryParse("0000001234567890", out SerialNumber result);
            Assert.AreEqual(1234567890, result.ToNumber());
        }

        [Test]
        public void Should_be_parsable03()
        {
            SerialNumber.TryParse("7000001234567890", out SerialNumber result);
            Assert.AreEqual(7000001234567890, result.ToNumber());
        }

        [Test]
        public void Should_be_parsable04()
        {
            SerialNumber.TryParse("0000000000000000", out SerialNumber result);
            Assert.AreEqual(0, result.ToNumber());
        }

        [Test]
        public void Should_not_accept_less_than_16_characters()
        {
            Assert.IsFalse(SerialNumber.TryParse("234567891234567", out SerialNumber result));
        }

        [Test]
        public void Should_not_accept_more_than_16_characters()
        {
            Assert.IsFalse(SerialNumber.TryParse("01234567891234567", out SerialNumber result));
        }

    }
}
