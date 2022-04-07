using NUnit.Framework;
using System;

namespace ProfiConfig.Model
{
    [TestFixture]
    public class OrderReportTests
    {
        private OrderReport _orderReport;

        [SetUp]
        public void CreateInstance()
        {
            var now = DateTimeOffset.Now;
            _orderReport = new OrderReport(now, now, ManufacturerInfo.Manufacturer_Innotech, 123456);
        }

        [Test]
        public void ShouldBeJsonSerializable()
        {
            string json = "";
            Assert.That(() => json = _orderReport.ToJson(), Throws.Nothing);
            Console.WriteLine(json);
        }

        [Test]
        public void ShouldBeJsonDeserializableAfterSerialization()
        {
            Assert.That(OrderReport.FromJson(_orderReport.ToJson()), Is.EqualTo(_orderReport));
        }
    }
}
