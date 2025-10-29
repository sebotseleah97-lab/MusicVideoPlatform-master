using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IArtistService
    {
        Task<ArtistDto> CreateAsync(CreateArtistDto dto);
        Task<IEnumerable<ArtistDto>> GetAllAsync();
        Task<ArtistDto> GetAsync(Guid id);
    }

    public class ArtistService : IArtistService
    {
        private readonly IArtistRepository _repo;
        private readonly IMapper _mapper;

        public ArtistService(IArtistRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ArtistDto> CreateAsync(CreateArtistDto dto)
        {
            var existing = await _repo.GetByNameAsync(dto.Name);
            if (existing != null) throw new InvalidOperationException("Artist with same name exists.");

            var artist = new Artist(dto.Name, dto.Bio);
            await _repo.AddAsync(artist);
            return _mapper.Map<ArtistDto>(artist);
        }

        public async Task<IEnumerable<ArtistDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<ArtistDto>>(items);
        }

        public async Task<ArtistDto> GetAsync(Guid id)
        {
            var artist = await _repo.GetAsync(id);
            return _mapper.Map<ArtistDto>(artist);
        }
    }
}
