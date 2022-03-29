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
        [TestCase("0x1234")]
        [TestCase("0x0004")]
        public void Should_be_parsable(string input)
        {
            Assert.That(ProfinetId.TryParse(input, out ProfinetId result), Is.True);
        }

        [Test]
        [TestCase("0x004")]
        [TestCase("0004")]
        public void Should_not_be_parsable(string input)
        {
            Assert.That(ProfinetId.TryParse(input, out ProfinetId result), Is.False);
        }
    }
}
