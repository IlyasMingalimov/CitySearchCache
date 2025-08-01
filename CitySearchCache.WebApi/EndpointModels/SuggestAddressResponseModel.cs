#nullable disable
using System.Text.Json.Serialization;

namespace CitySearchCache.WebApi.EndpointModels;

public class SuggestAddressResponseModel
{
    [JsonPropertyName("fias_id")] public string FiasId { get; set; }
    [JsonPropertyName("region_with_type")] public string RegionWithType { get; set; }
    [JsonPropertyName("city_with_type")] public string CityWithType { get; set; }
    [JsonPropertyName("street_with_type")] public string StreetWithType { get; set; }
    [JsonPropertyName("house")] public string House { get; set; }
    [JsonPropertyName("flat")] public string Flat { get; set; }

    [JsonPropertyName("city_fias_id")] public string CityFiasId { get; set; }
    [JsonPropertyName("result")] public string Result { get; set; }
    [JsonPropertyName("geo_lat")] public decimal GeoLat { get; set; }
    [JsonPropertyName("geo_lon")] public decimal GeoLon { get; set; }
    [JsonPropertyName("timezone")] public string Timezone { get; set; }
}
