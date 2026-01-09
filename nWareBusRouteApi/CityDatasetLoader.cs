using System.Text.Json;

namespace nWareBusRouteApi
{
    public class CityDatasetLoader
    {
        private readonly Dictionary<string, List<RawCity>> _citiesByLang = new();

        public void Load(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var rawData = JsonSerializer.Deserialize<List<RawCity>>(json);

            // normalize languages
            foreach (var city in rawData)
            {
                if (city.Lang == null) continue;

                var lang = city.Lang.Trim().ToLowerInvariant(); // normalize

                if (!_citiesByLang.ContainsKey(lang))
                    _citiesByLang[lang] = new List<RawCity>();

                _citiesByLang[lang].Add(city);
            }
        }

        public List<RawCity> GetCities(string lang)
        {
            lang = lang.Trim().ToLowerInvariant();
            return _citiesByLang.TryGetValue(lang, out var list) ? list : new List<RawCity>();
        }
    }


}
