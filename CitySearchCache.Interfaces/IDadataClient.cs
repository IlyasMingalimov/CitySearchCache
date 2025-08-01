using Dadata.Model;

namespace CitySearchCache.Interfaces;

public interface IDadataClient
{
    Task<SuggestResponse<Address>> FindAddress(string query, CancellationToken cancellationToken = default);
}
