using CitySearchCache.Interfaces;
using Dadata;
using Dadata.Model;
using Microsoft.Extensions.Configuration;

namespace CitySearchCache.Services;

public class DadataClient(IConfiguration configuration) : IDadataClient
{
    public async Task<SuggestResponse<Address>> FindAddress(string query, CancellationToken cancellationToken = default)
    {
        var token = configuration["Dadata:token"];
        var api = new SuggestClientAsync(token);
        return await api.SuggestAddress(query, cancellationToken: cancellationToken);
    }
}
