using NUnit.Framework;
using ProfiConfig.Common.Model;
using System.Diagnostics;

namespace ProfiConfig.Model
{
    [TestFixture]
    public class MacAddressTests
    {
        private MacAddress _mac1;
        private MacAddress _mac2;
        private MacAddress _mac3;
        private MacAddress _mac4;

        [SetUp]
        public void CreateInstances()
        {
            _mac1 = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
            _mac2 = new MacAddress(0x123456789ABC);
            _mac3 = new MacAddress(new byte[] { 0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC });
            _mac4 = new MacAddress(0x123456789AFF);
        }

        [Test]
        public void ShouldGetEqualMacAddresses()
        {
            Assert.That(_mac1, Is.EqualTo(_mac2));
            Assert.That(_mac2, Is.EqualTo(_mac3));
        }

        [Test]
        public void ShouldFormatCorrectly()
        {
            Assert.That(_mac1.ToString(), Is.EqualTo("12:34:56:78:9A:BC"));
        }

        [Test]
        public void ShouldFormatCorrectlyWithoutSeperator()
        {
            Assert.That(_mac1.ToStringNoSeperator(), Is.EqualTo("123456789ABC"));
        }

        [Test]
        public void ShouldGetNext()
        {
            Assert.That(_mac1.GetIncremented(1), Is.EqualTo(new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBD)));
        }

        [Test]
        public void ShouldNotBeEqual()
        {
            Assert.That(_mac1, Is.Not.EqualTo(_mac4));
        }

        [Test]
        public void ShouldBeComparable()
        {
            Assert.That(_mac1 < _mac4);
            Assert.That(_mac4 > _mac1);
        }

        [Test]
        public void ShouldGetNumberOfFreeMacAddresses()
        {
            Assert.That(MacAddress.NumberOfFreeMacAddresses(_mac1, _mac4), Is.EqualTo(67 + 1));
        }

        [Test]
        public void ShouldBeEqualAfterIncrement()
        {
            Assert.That(_mac1.GetIncremented(67), Is.EqualTo(_mac4));
        }

        [Test]
        public void ShouldGetOneFreeMacAddresses()
        {
            Assert.That(MacAddress.NumberOfFreeMacAddresses(_mac1, _mac2), Is.EqualTo(1));
        }

        [Test]
        [TestCase("FF:02:03:04:05:06")]
        [TestCase("FF:02:03:FF:FF:FF")]
        public void ShouldBeValidMacAddressString(string input)
        {
            Assert.That(MacAddress.TryParse(input, out MacAddress _), Is.True);
        }

        [Test]
        [TestCase("FF:02:03:04:05:06 ")]
        [TestCase("FF: 02:03:04:05:06")]
        [TestCase("FF:02:03 :04:05:06")]
        [TestCase("FF-02-03-04-05-06")]
        [TestCase("FF:02:03:04:05:0G")]
        public void ShouldNotBeValidMacAddressString(string input)
        {
            Assert.That(MacAddress.TryParse(input, out MacAddress _), Is.False);
        }

    }
}
