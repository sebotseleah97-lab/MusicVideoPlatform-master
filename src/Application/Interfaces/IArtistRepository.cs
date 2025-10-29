using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IArtistRepository : IRepository<Artist>
    {
        Task<Artist?> GetByNameAsync(string name);
        Task<IEnumerable<Artist>> SearchByNameAsync(string name);
    }
}
