using nWareBusRouteApi.Models;

namespace nWareBusRouteApi.Services
{
    public class CitySearchService
    {
        private readonly CityDatasetLoader _loader;

        public CitySearchService(CityDatasetLoader loader)
        {
            _loader = loader;
        }
        public List<City> Search(string query, string lang = "en", int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<City>();

            lang = lang.Trim().ToLowerInvariant();

            var cities = _loader.GetCities(lang);

            if (cities.Count == 0 && lang != "en")
                cities = _loader.GetCities("en");

            if (cities.Count == 0)
                cities = _loader.GetAllCities().ToList();

            var result = cities
                .Where(c => c.name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Take(limit)
                .Select(c => new City
                {
                    Id = c.id,
                    Name = c.name,
                    Country = c.country,
                    State = c.stat?.level.ToString(),
                    Lat = c.coord?.lat ?? 0,
                    Lon = c.coord?.lon ?? 0,
                    Population = c.stat?.population ?? 0
                })
                .ToList();

            return result;
        }

    }
}
