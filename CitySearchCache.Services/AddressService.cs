
using CitySearchCache.Interfaces;

namespace CitySearchCache.Services;

public class AddressService(IDadataClient dadataClient, CityDbContext cityDb) : IAddressService
{
    public async Task<IEnumerable<IAddressService.Address>> SuggestAddressAsync(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("The address cannot be null or an empty string", nameof(address));
        }

        var addresses = await FindAddress(address);
        var cities = addresses.Where(r => r.FiasId == r.CityFiasId && !string.IsNullOrWhiteSpace(r.FiasId));
        await UpdateCitiesInDb(cities);
        addresses = EnrichAddressesByDb(addresses);
        return addresses;
    }

    private async Task<IEnumerable<IAddressService.Address>> FindAddress(string address)
    {
        var response = await dadataClient.FindAddress(address);

        if (response?.suggestions is not null && response.suggestions.Any())
        {
            return response.suggestions.Select(s => new IAddressService.Address(
                FiasId: s.data.fias_id,
                RegionWithType: s.data.region_with_type,
                CityWithType: s.data.city_with_type,
                StreetWithType: s.data.street_with_type,
                House: s.data.house,
                Flat: s.data.flat,
                CityFiasId: s.data.city_fias_id,
                Result: s.value,
                GeoLat: s.data.geo_lat != null ? decimal.Parse(s.data.geo_lat) : null,
                GeoLon: s.data.geo_lon != null ? decimal.Parse(s.data.geo_lon) : null,
                Timezone: s.data.timezone != null ? decimal.Parse(s.data.timezone) : null));
        }
        else
        {
            return [];
        }
    }

    private async Task UpdateCitiesInDb(IEnumerable<IAddressService.Address> cities) 
    {
        var savedCities = cityDb.Cities.Where(c => cities.Select(x => x.FiasId).Contains(c.FiasId));

        foreach (var dbCity in savedCities)
        {
            var city = cities.FirstOrDefault(c => c.FiasId == dbCity.FiasId);

            if(city is not null) 
            {
                dbCity.Result = city.Result;
                dbCity.GeoLat = city.GeoLat;
                dbCity.GeoLon = city.GeoLon;
                dbCity.Timezone = city.Timezone;
            }
        }

        var newCities = cities
            .Where(c => !savedCities.Select(s => s.FiasId).Contains(c.FiasId))
            .Select(c => 
                new CityDbContext.City {
                    FiasId = c.FiasId!,
                    Result = c.Result,
                    GeoLat = c.GeoLat,
                    GeoLon = c.GeoLon,
                    Timezone = c.Timezone });

        await cityDb.Cities.AddRangeAsync(newCities);

        await cityDb.SaveChangesAsync();
    }

    private IEnumerable<IAddressService.Address> EnrichAddressesByDb(IEnumerable<IAddressService.Address> addresses) 
    {
        var cities = cityDb.Cities.Where(c => addresses.Select(a => a.CityFiasId).Distinct().Contains(c.FiasId));

        foreach(var address in addresses) 
        {
            var city = cities.FirstOrDefault(c => c.FiasId == address.CityFiasId);
            if (city == null) 
            {
                yield return address;
            }
            else 
            {
                yield return address with 
                {
                    Result = city.Result,
                    GeoLat = city.GeoLat,
                    GeoLon = city.GeoLon,
                    Timezone = city.Timezone
                };
            }
        }
        yield break;
    }
}