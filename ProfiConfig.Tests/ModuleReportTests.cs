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
    public class When_have_one_ProfiConfigSettings_instance
    {
        ProfiConfigSettings _instance;

        [OneTimeSetUp]
        public void Get_instance()
        {
            int numOfModules = 10;

            MacAddress macMin = new MacAddress(0x00, 0x0E, 0xCF, 0x0F, 0x70, 0x6F);
            MacAddress macMax = macMin.GetIncremented(3 * numOfModules - 1);
            Assert.AreEqual(3 * numOfModules, MacAddress.NumberOfFreeMacAddresses(macMin, macMax));

            SerialNumber serialMin = new SerialNumber(105);
            SerialNumber serialMax = serialMin.GetIncremented(numOfModules - 1);

            _instance = new ProfiConfigSettings(
                @"c:\Program Files (x86)\Phoenix Contact Software\TPS Configurator\FS_PROG\FS_PROG.exe",
                macMin,
                macMax,
                serialMin,
                serialMax,
                macMin,
                serialMin,
                DateTimeOffset.Now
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
            ProfiConfigSettings another = ProfiConfigSettings.FromJson(json);
            Assert.AreEqual(another.ToJson(), json);
        }
    }
}
