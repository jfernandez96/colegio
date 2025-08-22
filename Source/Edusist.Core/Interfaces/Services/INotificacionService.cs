using Edusist.Core.Entities;

namespace Edusist.Core.Interfaces.Services
{
    public interface INotificacionService
    {
        Task<Padre> GetById(int id);
        Task<IEnumerable<Padre>> GetAll();
        Task<IEnumerable<Padre>> GetAsync(Padre request);
        Task<Padre> Create(Padre participante);
    }
}
