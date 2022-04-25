using NUnit.Framework;
using ProfiConfig.Common.Model;
using System;

namespace ProfiConfig.Model
{
    [TestFixture]
    public class SerialNumberTests
    {
        [Test]
        [TestCase("1234567891234567", 1234567891234567)]
        [TestCase("0000001234567890", 1234567890)]
        [TestCase("7000001234567890", 7000001234567890)]
        [TestCase("0000000000000000", 0)]
        public void Should_be_parsable(string input, Int64 expectedResult)
        {
            Assert.That(SerialNumber.TryParse(input, out SerialNumber result), Is.True);
            Assert.That(result.ToInt(), Is.EqualTo(expectedResult));
        }

        [Test]
        [TestCase("234567891234567")]
        [TestCase("01234567891234567")]
        public void Should_not_be_parsable(string input)
        {
            Assert.That(SerialNumber.TryParse(input, out _), Is.False);
        }

        [Test]
        [TestCase(100, 111, 12)]
        [TestCase(111, 100, 0)]
        [TestCase(666, 666, 1)]
        public void Should_compute_free_serials(Int64 low, Int64 high, Int64 expectedFree)
        {
            var lower = new SerialNumber(low);
            var upper = new SerialNumber(high);
            Assert.That(SerialNumber.NumberOfFreeSerialNumbers(lower, upper), Is.EqualTo(expectedFree));
        }
    }
}
