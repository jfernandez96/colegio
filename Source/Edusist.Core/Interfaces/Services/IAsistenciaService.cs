using Edusist.Core.Entities;
using Edusist.Core.Entities.Request;
using Edusist.Core.Entities.Response;

namespace Edusist.Core.Interfaces.Services
{
    public interface IAsistenciaService
    {
        Task<Padre> GetById(int id);
        Task<IEnumerable<Asistencia>> GetAll();
        Task<IEnumerable<Asistencia>> GetAsync(Asistencia request);
        Task<AsistenciaResponse> Create(AsistenciaRequest request);
        Task<Asistencia> Update(Asistencia request);
        Task Detele(int id);
    }
}
