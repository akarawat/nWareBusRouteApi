using System.Text.Json.Serialization;

namespace nWareBusRouteApi.Models
{
    public class City
    {
        public double? Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public double? Population { get; set; }
    }

    public class RawCity
    {
        public double? id { get; set; }
        public Coord coord { get; set; }
        public string country { get; set; }
        public GeoName geoname { get; set; }
        public List<Dictionary<string, string>> langs { get; set; }
        public string name { get; set; }
        public Stat stat { get; set; }
        public List<Station> stations { get; set; }
        public double? zoom { get; set; }
    }

    public class Coord
    {
        public double lon { get; set; }
        public double lat { get; set; }
    }

    public class GeoName
    {
        public string cl { get; set; }
        public string code { get; set; }
        public double? parent { get; set; }
    }

    public class Stat
    {
        public double? level { get; set; }
        public double? population { get; set; }
    }

    public class Station
    {
        public double? id { get; set; }
        public double? dist { get; set; }
        public double? kf { get; set; }
    }
}
