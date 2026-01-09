using nWareBusRouteApi.Converters;
using nWareBusRouteApi.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace nWareBusRouteApi.Services
{
    public class CityDatasetLoader
    {
        private readonly Dictionary<string, List<RawCity>> _citiesByLang = new();

        public void Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("City dataset not found", filePath);

            var json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                NumberHandling = JsonNumberHandling.AllowReadingFromString |
                     JsonNumberHandling.AllowNamedFloatingPointLiterals
            };

            options.Converters.Add(new NullableDoubleConverter());

            var rawData = JsonSerializer.Deserialize<List<RawCity>>(json, options);

            if (rawData == null) return;

            foreach (var city in rawData)
            {
                if (city.langs == null) continue;

                foreach (var langDict in city.langs)
                {
                    foreach (var kvp in langDict)
                    {
                        var lang = kvp.Key.Trim().ToLowerInvariant();
                        if (!_citiesByLang.ContainsKey(lang))
                            _citiesByLang[lang] = new List<RawCity>();

                        _citiesByLang[lang].Add(city);
                    }
                }
            }
        }

        public List<RawCity> GetCities(string lang)
        {
            lang = lang.Trim().ToLowerInvariant();
            return _citiesByLang.TryGetValue(lang, out var list) ? list : new List<RawCity>();
        }
        public IEnumerable<RawCity> GetAllCities()
        {
            return _citiesByLang.Values.SelectMany(x => x);
        }

    }
}
