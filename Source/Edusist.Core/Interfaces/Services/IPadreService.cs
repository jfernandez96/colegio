using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;

namespace Edusist.Core.Interfaces.Services
{
    public interface IPadreService
    {
        Task<Padre> GetById(int id);
        Task<IEnumerable<Padre>> GetAll();
        Task<IEnumerable<Padre>> GetAsync(Padre request);
        Task<JsonResponse> Create(Padre request);
        Task<JsonResponse> Update(Padre request);
        Task Detele(int id);
    }
}
