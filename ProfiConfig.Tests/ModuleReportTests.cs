using NUnit.Framework;
using ProfiConfig.Exceptions;
using ProfiConfig.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class When_have_one_ModuleReport_instance
    {
        ModuleReport _instance;

        [OneTimeSetUp]
        public void Get_instance()
        {
            _instance = new ModuleReport(
                "ProductName",
                "12345.6789",
                new ManufacturerInfo("BestManufacturerEver", "BME"),
                12345,
                "V1.2.3",
                new ProfinetVendorIdDeviceId(1),
                new ProfinetVendorIdDeviceId(2),
                "asdf.xml",
                DateTime.Now,
                new SerialNumber(123),
                new MacAddress(1, 2, 3, 4, 5, 6),
                new MacAddress(1, 2, 3, 4, 5, 7),
                new MacAddress(1, 2, 3, 4, 5, 8)
                );
        }


        [Test]
        public void Should_be_Json_serializable()
        {
            Assert.DoesNotThrow(() => {
                string json = _instance.ToJson();
                Console.WriteLine(json);
            });
        }

        [Test]
        public void Should_be_Json_deserializable_after_serialization()
        {
            string json = _instance.ToJson();
            ModuleReport another = ModuleReport.FromJson(json);
            Assert.AreEqual(another.ToJson(), json);
        }
    }
}
