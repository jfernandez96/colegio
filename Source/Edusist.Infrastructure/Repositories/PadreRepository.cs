using Edusist.Core.Entities;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Data;

namespace Edusist.Infrastructure.Repositories
{
    public class PadreRepository: BaseRepository<Padre>, IPadreRepository
    {
        public PadreRepository(AppDbContext context) : base(context) { }
    }
}
