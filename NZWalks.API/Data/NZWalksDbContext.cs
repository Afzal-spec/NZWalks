using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext: DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions): base(dbContextOptions)
        {
                
        }
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed the data for deifficulties
            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("de9fa70d-6ebb-4939-b090-2fecf66778e9"),
                    Name = "Easy",
                },
                new Difficulty()
                {
                    Id = Guid.Parse("e5882d88-25a0-4626-9f8e-30efc36cd179"),
                    Name = "Medium",
                },
                new Difficulty()
                {
                    Id = Guid.Parse("cdf4a43f-b3f4-4f3a-a81d-81a86cec2ac2"),
                    Name = "Hard",
                },
            };

            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            //seed data for regions
            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("0749e22f-8c81-4c8b-b872-9d7591596aa4"),
                    Code = "AKL",
                    Name = "Auckland",
                    RegionImageUrl = "https://example.com/images/auckland.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("1849f33f-9d92-4d9c-b982-1a8791597bb5"),
                    Code = "WLG",
                    Name = "Wellington",
                    RegionImageUrl = "https://example.com/images/wellington.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("2950a44a-0e03-4e0a-b093-2b9902698cc6"),
                    Code = "CHC",
                    Name = "Christchurch",
                    RegionImageUrl = "https://example.com/images/christchurch.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("3061b55b-1f14-4f1b-c104-3caa92719dd7"),
                    Code = "DUD",
                    Name = "Dunedin",
                    RegionImageUrl = "https://example.com/images/dunedin.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("4172c66c-2f25-4f2c-d215-4dbb0382aee8"),
                    Code = "HMT",
                    Name = "Hamilton",
                    RegionImageUrl = "https://example.com/images/hamilton.jpg"
                }


            };

            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
