using System;

namespace CountriesAndCitiesApi.Models
{
    public class City
    {
        public int Id { get; set; }
        public string CityCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
