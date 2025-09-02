using Kuptsov.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kuptsov.API.Data
{
    public class TrainsApiDbContext : DbContext
    {
        public TrainsApiDbContext(DbContextOptions<TrainsApiDbContext> options) : base(options)
        {
            
        }
        public DbSet<Trains> TrainsAPI { get; set; }
        public DbSet<TrainTypes> TrainTypesAPI { get; set; }
    }
}
