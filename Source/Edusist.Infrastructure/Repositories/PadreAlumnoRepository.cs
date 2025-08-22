using Edusist.Core.Entities;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Data;

namespace Edusist.Infrastructure.Repositories
{
    public class PadreAlumnoRepository : BaseRepository<PadreAlumno>, IPadreAlumnoRepository
    {
        public PadreAlumnoRepository(AppDbContext context) : base(context) { }
    }
}
