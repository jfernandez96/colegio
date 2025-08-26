using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;

namespace Edusist.Core.Interfaces.Services
{
    public interface IAlumnoService
    {
        Task<Alumno> GetById(int id);
        Task<IEnumerable<Alumno>> GetAll();
        Task<IEnumerable<Alumno>> GetAsync(Alumno request);
        Task<JsonResponse> Create(Alumno request);
        Task<JsonResponse> Update(Alumno request);
        Task Detele(int id);
    }
}
