using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Repositories;

namespace Edusist.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private PadreRepository _padreRepository;
        private AlumnoRepository _alumnoRepository;
        private PadreAlumnoRepository _padreAlumnoRepository;
        private AsistenciaRepository _asistenciaRepository;
        private NotificacionRepository _notificacionRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public IPadreRepository padreRepository => _padreRepository ??= new PadreRepository(_context);

        public IAlumnoRepository alumnoRepository => _alumnoRepository ??= new AlumnoRepository(_context);

        public IPadreAlumnoRepository padreAlumnoRepository => _padreAlumnoRepository ??= new PadreAlumnoRepository(_context);

        public IAsistenciaRepository asistenciaRepository => _asistenciaRepository ??= new AsistenciaRepository(_context);

        public INotificacionRepository notificacionRepository => _notificacionRepository ??= new NotificacionRepository(_context);

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
