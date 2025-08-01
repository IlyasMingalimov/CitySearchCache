namespace CitySearchCache.Interfaces;

public interface IAddressService
{
    Task<IEnumerable<Address>> SuggestAddressAsync(string address);
    public record Address(
    string? FiasId,
    string? RegionWithType,
    string? CityWithType,
    string? StreetWithType,
    string? House,
    string? Flat,
    string? CityFiasId,
    string? Result,
    decimal? GeoLat,
    decimal? GeoLon,
    decimal? Timezone);
}