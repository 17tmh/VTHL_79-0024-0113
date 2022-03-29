using NUnit.Framework;
using ProfiConfig.Model;
using ProfiConfig.Services;
using System;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class OrderReportTests
    {
        [Test]
        public void Should_be_serializable()
        {
            var now = DateTimeOffset.Now;
            var instance = new OrderReport(now, now, ManufacturerInfo.Manufacturer_Innotech, 123456);
            string json = "";
            Assert.That(() => json = instance.ToJson(), Throws.Nothing);
            Console.WriteLine(json);
        }

        [Test]
        public void Shoulb_serialize_and_deserialize()
        {
            var now = DateTimeOffset.Now;
            var instance = new OrderReport(now, now, ManufacturerInfo.Manufacturer_Innotech, 123456);
            Assert.That(OrderReport.FromJson(instance.ToJson()), Is.EqualTo(instance));
        }
    }
}
