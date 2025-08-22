using Edusist.Core.Entities;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Data;

namespace Edusist.Infrastructure.Repositories
{
    public class AlumnoRepository : BaseRepository<Alumno>, IAlumnoRepository
    {
        public AlumnoRepository(AppDbContext context) : base(context) { }
    }
}
