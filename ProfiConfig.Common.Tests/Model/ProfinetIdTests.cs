using NUnit.Framework;

namespace ProfiConfig.Common.Model
{
    [TestFixture]
    public class ProfinetIdTests
    {
        [Test]
        [TestCase("0x1234")]
        [TestCase("0x0004")]
        public void ShouldBeValidProfinetId(string input)
        {
            Assert.That(ProfinetId.TryParse(input, out ProfinetId _), Is.True);
        }

        [Test]
        [TestCase("0x004")]
        [TestCase("0004")]
        public void ShouldNotBeValidProfinetId(string input)
        {
            Assert.That(ProfinetId.TryParse(input, out ProfinetId _), Is.False);
        }
    }
}
