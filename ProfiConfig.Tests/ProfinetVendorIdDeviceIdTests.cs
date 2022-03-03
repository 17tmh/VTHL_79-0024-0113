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
    public class When_have_a_ProfinetVendorIdDeviceId_string
    {
        [Test]
        public void Should_be_parsable01()
        {
            ProfinetId.TryParse("0x1234", out ProfinetId result);
            Assert.AreEqual(0x1234, result.ToNumber());
        }

        [Test]
        public void Should_be_parsable02()
        {
            ProfinetId.TryParse("0x0004", out ProfinetId result);
            Assert.AreEqual(4, result.ToNumber());
        }

        [Test]
        public void Should_not_be_parsable_if_less_than_four_digits()
        {
            Assert.IsFalse(ProfinetId.TryParse("0x004", out ProfinetId result));
        }

        [Test]
        public void Should_not_be_parsable_if_hex_prefix_missing()
        {
            Assert.IsFalse(ProfinetId.TryParse("0004", out ProfinetId result));
        }
    }
}
