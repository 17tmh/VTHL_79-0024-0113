using NUnit.Framework;
using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class When_new_CircularByteBuffer_is_instantiated
    {
        private ICircularByteBuffer _instance;

        [OneTimeSetUp]
        public void Creating_an_instance()
        {
            _instance = new CircularByteBuffer(10, '.');
        }

        [Test]
        public void Should_have_proper_AsString()
        {
            Assert.AreEqual("..........", _instance.ContentAsString);
        }

        [Test]
        public void Should_have_proper_InitByte()
        {
            Assert.AreEqual('.', _instance.InitValue);
        }

        [Test]
        public void Should_have_proper_Size()
        {
            Assert.AreEqual(10, _instance.Size);
        }
    }

    [TestFixture]
    public class When_CircularByteBuffer_size_is_zero
    {
        [Test]
        public void Should_throw_exception_in_ctor()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                ICircularByteBuffer instance = new CircularByteBuffer(0, '.');
            });
        }
    }

    [TestFixture]
    public class When_CircularBuyteBuffer_is_written_to
    {
        ICircularByteBuffer _instance;

        [SetUp]
        public void Creating_an_instance()
        {
            _instance = new CircularByteBuffer(10, '.');
        }

        [Test]
        public void Should_fill_the_buffer_01()
        {
            _instance.WriteString("123");
            Assert.AreEqual(".......123", _instance.ContentAsString);
        }

        [Test]
        public void Should_fill_the_buffer_02()
        {
            _instance.WriteString("123");
            _instance.WriteString("456");
            Assert.AreEqual("....123456", _instance.ContentAsString);
        }

        [Test]
        public void Should_fill_the_buffer_03()
        {
            _instance.WriteString("123");
            _instance.WriteString("456");
            _instance.WriteString("abcd");
            Assert.AreEqual("123456abcd", _instance.ContentAsString);
        }

        [Test]
        public void Should_fill_the_buffer_04()
        {
            _instance.WriteString("123");
            _instance.WriteString("456");
            _instance.WriteString("abcd");
            _instance.WriteString("abcdefghijklmnopqrstuvw");
            Assert.AreEqual("nopqrstuvw", _instance.ContentAsString);
        }

        [Test]
        public void Should_have_no_effect_when_string_is_empty()
        {
            _instance.WriteString("123");
            _instance.WriteString("456");
            _instance.WriteString("abcd");
            _instance.WriteString("abcdefghijklmnopqrstuvw");
            _instance.WriteString(string.Empty);
            Assert.AreEqual("nopqrstuvw", _instance.ContentAsString);
        }
    }



}
