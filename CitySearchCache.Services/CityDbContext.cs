using Microsoft.EntityFrameworkCore;

namespace CitySearchCache.Services;

public class CityDbContext : DbContext
{
    public DbSet<City> Cities { get; set; }
    public class City
    {
        public int Id { get; set; }
        public required string FiasId { get; set; }
        public required string? Result {  get; set; }
        public required decimal? GeoLat { get; set; }
        public required decimal? GeoLon { get; set; }
        public required decimal? Timezone { get; set; }
    }
}
