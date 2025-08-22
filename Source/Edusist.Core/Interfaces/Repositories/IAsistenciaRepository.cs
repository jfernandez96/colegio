using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;

namespace Edusist.Core.Interfaces.Repositories
{
    public interface IAsistenciaRepository : IBaseRepository<Asistencia>
    {
        Task<AsistenciaValidarResponse> ValidarTurno(int idalumno, DateTime fechahora);
    }
}
