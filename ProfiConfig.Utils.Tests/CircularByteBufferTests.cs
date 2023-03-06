using System.Diagnostics.CodeAnalysis;
using NUnit.Framework;

namespace ProfiConfig.Utils
{
    [TestFixture]
    public class CircularByteBufferTests
    {
        [AllowNull]
        private CircularByteBuffer circularByteBuffer;

        [SetUp]
        public void CreateInstance()
        {
            circularByteBuffer = new CircularByteBuffer(10, '.');
        }

        [Test]
        public void ShouldBeCorrectlyInitizalized()
        {
            Assert.Multiple(() =>
            {
                Assert.That(circularByteBuffer.ContentAsString, Is.EqualTo(".........."));
                Assert.That(circularByteBuffer.InitValue, Is.EqualTo('.'));
                Assert.That(circularByteBuffer.Size, Is.EqualTo(10));
            });
        }

        [Test]
        [TestCase("123", "", "", ".......123")]
        [TestCase("123", "456", "", "....123456")]
        [TestCase("123", "456", "abcd", "123456abcd")]
        [TestCase("123", "456", "abcdefghijklmnopqrstuvw", "nopqrstuvw")]
        public void ShouldFillTheBuffer(string input1, string input2, string input3, string expectedContent)
        {
            circularByteBuffer.Write(input1);
            circularByteBuffer.Write(input2);
            circularByteBuffer.Write(input3);
            Assert.That(circularByteBuffer.ContentAsString, Is.EqualTo(expectedContent));
        }

        [Test]
        public void ShouldNotAcceptSizeZero()
        {
            Assert.That(() => new CircularByteBuffer(0, '.'), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }

}
