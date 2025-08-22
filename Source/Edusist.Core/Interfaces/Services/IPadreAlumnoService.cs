using Edusist.Core.Entities;

namespace Edusist.Core.Interfaces.Services
{
    public interface IPadreAlumnoService
    {
        Task<Padre> GetById(int id);
        Task<IEnumerable<Padre>> GetAll();
        Task<IEnumerable<Padre>> GetAsync(Padre request);
        Task<Padre> Create(Padre participante);
        Task<Padre> Update(Padre participante);
        Task Detele(int id);
    }
}
