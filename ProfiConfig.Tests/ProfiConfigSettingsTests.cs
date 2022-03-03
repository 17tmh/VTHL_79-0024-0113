using NUnit.Framework;
using ProfiConfig.Exceptions;
using ProfiConfig.Model;
using ProfiConfig.Services;
using System;

namespace ProfiConfig.Tests
{
    [TestFixture]
    public class When_have_one_ProfiConfigSettings_instance
    {
        ProfiConfigSettings _instance;
        int numOfModules = 100;

        [SetUp]
        public void Create_instance()
        {
            MacAddress macMin = new MacAddress(0x00, 0x0E, 0xCF, 0x0F, 0x70, 0x6F);
            MacAddress macMax = macMin.GetIncremented(3 * numOfModules - 1);
            Assert.AreEqual(3 * numOfModules, MacAddress.NumberOfFreeMacAddresses(macMin, macMax));

            SerialNumber serialMin = new SerialNumber(105);
            SerialNumber serialMax = serialMin.GetIncremented(numOfModules - 1);

            var now = DateTimeOffset.Now;

            _instance = new ProfiConfigSettings(
                now,
                now,
                ManufacturerInfoService.Manufacturer_Innotech,
                macMin,
                macMax,
                serialMin,
                serialMax,
                macMin,
                serialMin,
                @"c:\Program Files (x86)\Phoenix Contact Software\TPS Configurator\FS_PROG\FS_PROG.exe"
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

        [Test]
        public void Should_be_valid()
        {
            Assert.DoesNotThrow(() => _instance.ValidateMacSerialRatio());
        }

        [Test]
        public void Should_be_valid_after_one_update()
        {
            _instance.Update(DateTimeOffset.Now);
            Assert.DoesNotThrow(() => _instance.ValidateMacSerialRatio());
        }

        [Test]
        public void Should_be_one_left_after_numOfModules_minus_one_updates()
        {
            for (int i = 0; i < numOfModules - 1; i++)
            {
                _instance.Update(DateTimeOffset.Now);
            }
            Assert.AreEqual(1, _instance.SerialLeft);
        }

        [Test]
        public void Should_be_zero_left_after_numOfModules_updates()
        {
            for (int i = 0; i < numOfModules; i++)
            {
                _instance.Update(DateTimeOffset.Now);
            }
            Assert.AreEqual(0, _instance.SerialLeft);
        }

        [Test]
        public void Should_contain_valid_manufacturer()
        {
            Assert.DoesNotThrow(() => _instance.ValidateManufacturer(ManufacturerInfoService.Manufacturers));
        }

    }
}
