using Edusist.Core.Interfaces.Repositories;

namespace Edusist.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPadreRepository padreRepository { get; }
        IAlumnoRepository alumnoRepository { get; }
        IPadreAlumnoRepository padreAlumnoRepository { get; }
        IAsistenciaRepository asistenciaRepository { get; }
        INotificacionRepository notificacionRepository { get; }

        Task<int> CommitAsync();
    }
}
