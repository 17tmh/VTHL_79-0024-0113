using ProfiConfig.Common.Model;
using System.Collections.Generic;

namespace ProfiConfig.Provider
{
    public class ManufacturerInfoProvider
    {
        public static readonly ManufacturerInfo Manufacturer_Rossmanith;
        public static readonly ManufacturerInfo Manufacturer_Innotech;

        private static readonly List<ManufacturerInfo> _manufacturers;

        static ManufacturerInfoProvider()
        {
            Manufacturer_Rossmanith = new ManufacturerInfo("Rossmanith", "1EA");
            Manufacturer_Innotech = new ManufacturerInfo("Innotech", "1UB");

            _manufacturers = new List<ManufacturerInfo>
            {
                Manufacturer_Rossmanith,
                Manufacturer_Innotech
            };
        }

        public static bool IsValidManufacturer(ManufacturerInfo manufacturerUnderTest)
        {
            foreach (var item in _manufacturers)
            {
                if (item.Equals(manufacturerUnderTest))
                {
                    manufacturerUnderTest = item;
                    return true;
                }
            }
            return false;
        }
    }
}
