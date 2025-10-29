using Application.DTOs;
using Application.Services;
using AutoMapper;
using Infrastructure.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Xunit;

namespace tests.UnitTests
{
    public class ArtistServiceTests
    {
        private readonly IArtistService _service;
        private readonly AppDbContext _db;

        public ArtistServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            _db = new AppDbContext(options);
            var repo = new ArtistRepository(_db);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(Application.Mappings.ArtistProfile).Assembly);
            });
            var mapper = mapperConfig.CreateMapper();

            _service = new ArtistService(repo, mapper);
        }

        [Fact]
        public async Task CreateAsync_AddsArtist()
        {
            var dto = new CreateArtistDto { Name = "UnitTest Artist", Bio = "bio" };
            var created = await _service.CreateAsync(dto);
            Assert.NotNull(created);
            Assert.Equal(dto.Name, created.Name);
        }
    }
}
