using NUnit.Framework;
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

            var nowLocal = DateTimeOffset.UtcNow.ToLocalTime();

            _instance = new ProfiConfigSettings(
                nowLocal,
                nowLocal,
                ManufacturerInfo.Manufacturer_Innotech,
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
            string json = "";
            Assert.That(() => json = _instance.ToJson(), Throws.Nothing);
            Console.WriteLine(json);
        }

        [Test]
        public void Should_be_Json_deserializable_after_serialization()
        {
            Assert.That(ProfiConfigSettings.FromJson(_instance.ToJson()), Is.EqualTo(_instance));
        }

        [Test]
        public void Should_be_valid()
        {
            Assert.That(() => _instance.ValidateMacSerialRatio(), Throws.Nothing);
        }

        [Test]
        public void Should_be_valid_after_one_update()
        {
            _instance.Update(DateTimeOffset.Now);
            Assert.That(() => _instance.ValidateMacSerialRatio(), Throws.Nothing);
        }

        [Test]
        public void Should_be_one_left_after_numOfModules_minus_one_updates()
        {
            for (int i = 0; i < numOfModules - 1; i++)
            {
                _instance.Update(DateTimeOffset.Now);
            }
            Assert.That(_instance.SerialLeft, Is.EqualTo(1));
        }

        [Test]
        public void Should_be_zero_left_after_numOfModules_updates()
        {
            for (int i = 0; i < numOfModules; i++)
            {
                _instance.Update(DateTimeOffset.Now);
            }
            Assert.That(_instance.SerialLeft, Is.EqualTo(0));
        }

        [Test]
        public void Should_contain_valid_manufacturer()
        {
            Assert.That(ManufacturerInfo.IsValidManufacturer(_instance.Manufacturer));
        }

    }
}
