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
    public class MacAddressTests
    {
        MacAddress _macHigh;
        MacAddress _macLow;

        [SetUp]
        public void CreateTwoInstances()
        {
            _macHigh = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xFF);
            _macLow = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
        }

        [Test]
        public void ShoudlFormatCorrectly()
        {
            Assert.That(_macHigh.ToString(), Is.EqualTo("12:34:56:78:9A:FF"));
        }

        [Test]
        public void ShouldFormatCorrectlyWithoutSeperator()
        {
            Assert.That(_macHigh.ToStringNoSeperator(), Is.EqualTo("123456789AFF"));
        }

        [Test]
        public void ShouldGetNext()
        {
            Assert.That(_macHigh.GetIncremented(1), Is.EqualTo(new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9B, 0x00)));
        }

    }

    [TestFixture]
    public class When_have_two_different_MacAdresses
    {
        MacAddress _instance1Max;
        MacAddress _instance2Min;

        [OneTimeSetUp]
        public void Create_new_instance()
        {
            _instance1Max = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xFF);
            _instance2Min = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
        }

        [Test]
        public void Should_not_be_equal()
        {
            Assert.That(_instance1Max != _instance2Min);
            Assert.That(_instance1Max, Is.Not.EqualTo(_instance2Min));
        }

        [Test]
        public void Should_be_comparable01()
        {
            Assert.That(_instance1Max > _instance2Min);
        }

        [Test]
        public void Should_be_comparable02()
        {
            Assert.That(_instance2Min < _instance1Max);
        }

        [Test]
        public void Should_get_greater()
        {
            Assert.That(_instance1Max > MacAddress.Min);
        }

        [Test]
        public void Should_compute_NumberOfFreeMacAddresses()
        {
            Assert.That(MacAddress.NumberOfFreeMacAddresses(_instance2Min, _instance1Max), Is.EqualTo(67 + 1));
        }

        [Test]
        public void Should_be_equal_after_increment()
        {
            Assert.That(_instance2Min.GetIncremented(67), Is.EqualTo(_instance1Max));
        }

        [Test]
        public void Should_return_no_FreeMacAddress()
        {
            Assert.That(MacAddress.NumberOfFreeMacAddresses(_instance1Max, _instance2Min), Is.EqualTo(0));
        }
    }

    [TestFixture]
    public class When_have_two_equal_MacAdresses
    {
        MacAddress _instance1;
        MacAddress _instance2;

        [OneTimeSetUp]
        public void Create_new_instance()
        {
            _instance1 = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
            _instance2 = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
        }

        [Test]
        public void Should_be_equal()
        {
            Assert.That(_instance1, Is.EqualTo(_instance2));
        }

        [Test]
        public void Should_give_one_free_MacAddress()
        {
            Assert.That(MacAddress.NumberOfFreeMacAddresses(_instance1, _instance2), Is.EqualTo(1));
        }
    }

        [TestFixture]
    public class When_have_a_Mac_string
    {
        [Test]
        public void Should_be_parsable01()
        {
            MacAddress.TryParse("FF:02:03:04:05:06", out MacAddress result);
            Assert.That(result.ToString(), Is.EqualTo("FF:02:03:04:05:06"));
        }

        [Test]
        public void Should_be_parsable02()
        {
            MacAddress.TryParse("FF:02:03:FF:FF:FF", out MacAddress result);
            Assert.That(result.ToString(), Is.EqualTo("FF:02:03:FF:FF:FF"));

        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing01()
        {
            Assert.That(MacAddress.TryParse("FF:02:03:04:05:06 ", out MacAddress result), Is.False);
        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing02()
        {
            Assert.That(MacAddress.TryParse(" FF:02:03:04:05:06", out MacAddress result), Is.False);
        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing03()
        {
            Assert.That(MacAddress.TryParse("FF:02:03 :04:05:06", out MacAddress result), Is.False);
        }

        [Test]
        public void Should_not_accept_different_seperator_when_parsing()
        {
            Assert.That(MacAddress.TryParse("FF-02-03-04-05-06", out MacAddress result), Is.False);
        }

    }

}
