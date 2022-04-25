using NUnit.Framework;
using ProfiConfig.Common.Handlers;
using System;
using System.Diagnostics.CodeAnalysis;

namespace ProfiConfig.Common.Model
{
    [TestFixture]
    public class ProfiConfigSettingsTests
    {
        [AllowNull]
        private ProfiConfigSettings _settings;

        [AllowNull]
        private ManufacturerInfo _manufacturerInfo;
        private int _numOfModules;
        private SerialNumber _serialMin;
        private MacAddress _macMin;

        [SetUp]
        public void CreateInstance()
        {
            _manufacturerInfo = ManufacturerInfoProvider.Manufacturer_Innotech;
            _numOfModules = 100;
            _serialMin = new SerialNumber(105);
            _macMin = new MacAddress(0x00, 0x0E, 0xCF, 0x0F, 0x70, 0x6F);

            SerialNumber serialMax = _serialMin.GetIncremented(_numOfModules - 1);
            MacAddress macMax = _macMin.GetIncremented(3 * _numOfModules - 1);

            Assert.That(_numOfModules, Is.EqualTo(SerialNumber.NumberOfFreeSerialNumbers(_serialMin, serialMax)));
            Assert.That(3 * _numOfModules, Is.EqualTo(MacAddress.NumberOfFreeMacAddresses(_macMin, macMax)));

            var nowLocal = DateTimeOffset.UtcNow.ToLocalTime();

            _settings = new ProfiConfigSettings(
                nowLocal,
                nowLocal,
                _manufacturerInfo,
                _macMin,
                macMax,
                _serialMin,
                serialMax,
                _macMin,
                _serialMin,
                @"c:\Program Files (x86)\Phoenix Contact Software\TPS Configurator\FS_PROG\FS_PROG.exe"
                );
        }

        [Test]
        public void ShouldBeJsonSerializable()
        {
            string json = "";
            Assert.That(() => json = _settings.ToJson(), Throws.Nothing);
            Console.WriteLine(json);
        }

        [Test]
        public void ShouldBeJsonDeserializableAfterSerialization()
        {
            Assert.That(ProfiConfigSettings.FromJson(_settings.ToJson()), Is.EqualTo(_settings));
        }

        //[Test]
        //public void ShouldHaveValidateMacSerialRatio()
        //{
        //    Assert.That(() => _settings.ValidateMacSerialRatio(), Throws.Nothing);
        //}

        //[Test]
        //public void ShouldHaveValidateMacSerialRatioAfterUpdate()
        //{
        //    _settings.Update(DateTimeOffset.Now);
        //    Assert.That(() => _settings.ValidateMacSerialRatio(), Throws.Nothing);
        //}

        //[Test]
        //public void ShouldBeOneLeftAfterNumOfModulesMinusOneUpdates()
        //{
        //    for (int i = 0; i < _numOfModules - 1; i++)
        //    {
        //        _settings.Update(DateTimeOffset.Now);
        //    }
        //    Assert.That(_settings.SerialLeft, Is.EqualTo(1));
        //}

        //[Test]
        //public void ShouldBeZeroLeftAfterNumOfModulesUpdates()
        //{
        //    for (int i = 0; i < _numOfModules; i++)
        //    {
        //        _settings.Update(DateTimeOffset.Now);
        //    }
        //    Assert.That(_settings.SerialLeft, Is.EqualTo(0));
        //}

        [Test]
        public void ShouldHaveValidManufacturer()
        {
            Assert.That(ManufacturerInfoProvider.IsValidManufacturer(_settings.Manufacturer));
        }
    }
}
