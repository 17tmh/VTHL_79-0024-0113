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
    public class When_have_one_MacAddress
    {
        MacAddress _instance;

        [OneTimeSetUp]
        public void Create_new_instance()
        {
            _instance = new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC);
        }

        [Test]
        public void Should_get_proper_ToString()
        {
            Assert.AreEqual("12:34:56:78:9A:BC", _instance.ToString());
        }

        [Test]
        public void Should_get_proper_ToStringNoSeperator()
        {
            Assert.AreEqual("123456789ABC", _instance.ToStringNoSeperator());
        }

        [Test]
        public void Should_get_proper_incremented()
        {
            Assert.AreEqual(new MacAddress(0x12, 0x34, 0x56, 0x78, 0x9A, 0xBD), _instance.GetIncremented(1));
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
            Assert.IsFalse(_instance1Max.Equals(_instance2Min));
            // Should be the same:
            Assert.AreNotEqual(_instance1Max, _instance2Min);
        }

        [Test]
        public void Should_be_comparable01()
        {
            Assert.IsTrue(_instance1Max.CompareTo(_instance2Min) > 0);
        }

        [Test]
        public void Should_be_comparable02()
        {
            Assert.IsTrue(_instance2Min.CompareTo(_instance1Max) < 0);
        }

        [Test]
        public void Should_get_greater()
        {
            Assert.IsTrue(_instance1Max.IsGreaterThan(MacAddress.Min));
        }

        [Test]
        public void Should_compute_NumberOfFreeMacAddresses()
        {
            Assert.AreEqual(67 + 1, MacAddress.NumberOfFreeMacAddresses(_instance2Min, _instance1Max));
        }

        [Test]
        public void Should_be_equal_after_increment()
        {
            Assert.AreEqual(_instance1Max, _instance2Min.GetIncremented(67));
        }

        [Test]
        public void Should_return_no_FreeMacAddress()
        {
            Assert.AreEqual(0, MacAddress.NumberOfFreeMacAddresses(_instance1Max, _instance2Min));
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
            Assert.AreEqual(_instance1, _instance2);
        }

        [Test]
        public void Should_give_one_free_MacAddress()
        {
            Assert.AreEqual(1, MacAddress.NumberOfFreeMacAddresses(_instance1, _instance2));
        }
    }

        [TestFixture]
    public class When_have_a_Mac_string
    {
        [Test]
        public void Should_be_parsable01()
        {
            MacAddress.TryParse("FF:02:03:04:05:06", out MacAddress result);
            Assert.AreEqual("FF:02:03:04:05:06", result.ToString());
        }

        [Test]
        public void Should_be_parsable02()
        {
            MacAddress.TryParse("FF:02:03:FF:FF:FF", out MacAddress result);
            Assert.AreEqual("FF:02:03:FF:FF:FF", result.ToString());
        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing01()
        {
            Assert.IsFalse(MacAddress.TryParse("FF:02:03:04:05:06 ", out MacAddress result));
        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing02()
        {
            Assert.IsFalse(MacAddress.TryParse(" FF:02:03:04:05:06", out MacAddress result));
        }

        [Test]
        public void Should_not_accept_whitespace_when_parsing03()
        {
            Assert.IsFalse(MacAddress.TryParse("FF:02:03 :04:05:06", out MacAddress result));
        }

        [Test]
        public void Should_not_accept_different_seperator_when_parsing()
        {
            Assert.IsFalse(MacAddress.TryParse("FF-02-03-04-05-06", out MacAddress result));
        }

    }



    //[Test]
    //public void MacIsGreaterThan01()
    //{
    //    MacAddress max = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x01, 0x00);
    //    MacAddress min = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x00, 0xFF);
    //    Assert.IsTrue(max.IsGreaterThan(min));
    //}

    //[Test]
    //public void MacIsGreaterThan02()
    //{
    //    MacAddress max = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x01, 0x00);
    //    MacAddress min = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x00, 0xFF);
    //    Assert.IsFalse(min.IsGreaterThan(max));
    //}

    //[Test]
    //public void NumberOfFreeMacAddresses01()
    //{
    //    MacAddress max = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x01, 0x00);
    //    MacAddress min = new MacAddress(0xFF, 0xFF, 0xFF, 0xFF, 0x00, 0xFF);
    //    Assert.AreEqual(2, MacAddress.NumberOfFreeMacAddresses(min, max));
    //}

    //[Test]
    //public void NumberOfFreeMacAddresses02()
    //{
    //    MacAddress max = new MacAddress(0, 0, 0, 0, 0, 0xFF);
    //    MacAddress min = new MacAddress(0, 0, 0, 0, 0, 0);
    //    Assert.AreEqual(0x100, MacAddress.NumberOfFreeMacAddresses(min, max));
    //}

    //[Test]
    //public void NumberOfFreeMacAddresses03()
    //{
    //    MacAddress max = new MacAddress(0, 0, 0, 0, 0, 0);
    //    MacAddress min = new MacAddress(0, 0, 0, 0, 0, 0);
    //    Assert.AreEqual(1, MacAddress.NumberOfFreeMacAddresses(min, max));
    //}

    //[Test]
    //public void NumberOfFreeMacAddresses04()
    //{
    //    MacAddress max = new MacAddress(0, 0, 0, 0, 0, 0);
    //    MacAddress min = new MacAddress(0, 0, 0, 0, 0, 1);
    //    Assert.Throws<ArgumentException>(() => MacAddress.NumberOfFreeMacAddresses(min, max));
    //}
    //}
}
