using ProfiConfig.Common.Model;

namespace ProfiConfig.Common.Handlers
{
    public static class ManufacturerInfoProvider
    {
        public static readonly Manufacturer Rossmanith;
        public static readonly Manufacturer Innotech;

        private static readonly List<Manufacturer> _manufacturers;

        static ManufacturerInfoProvider()
        {
            Rossmanith = new Manufacturer("Rossmanith", "1EA");
            Innotech = new Manufacturer("Innotech", "1UB");

            _manufacturers = new List<Manufacturer>
            {
                Rossmanith,
                Innotech
            };
        }

        public static bool IsValidManufacturer(Manufacturer manufacturerUnderTest)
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
