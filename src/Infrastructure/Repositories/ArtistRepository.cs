using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly AppDbContext _db;

        public ArtistRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Artist entity)
        {
            await _db.Artists.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var e = await _db.Artists.FindAsync(id);
            if (e == null) return;
            _db.Artists.Remove(e);
            await _db.SaveChangesAsync();
        }

        public async Task<Artist?> GetAsync(Guid id) =>
            await _db.Artists.FindAsync(id);

        public async Task<IEnumerable<Artist>> GetAllAsync() =>
            await _db.Artists.AsNoTracking().ToListAsync();

        public async Task UpdateAsync(Artist entity)
        {
            _db.Artists.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<Artist?> GetByNameAsync(string name) =>
            await _db.Artists.FirstOrDefaultAsync(x => x.Name == name);

        public async Task<IEnumerable<Artist>> SearchByNameAsync(string name) =>
            await _db.Artists.Where(a => a.Name.Contains(name)).ToListAsync();
    }
}
