using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;

namespace Edusist.Core.Interfaces.Services
{
    public interface IPadreAlumnoService
    {
        Task<Padre> GetById(int id);
        Task<IEnumerable<PadreAlumno>> GetAll();
        Task<IEnumerable<PadreAlumno>> GetAsync(PadreAlumno request);
        Task<JsonResponse> Create(PadreAlumno request);
        Task<JsonResponse> Update(PadreAlumno request);
        Task Detele(int id);
    }
}
