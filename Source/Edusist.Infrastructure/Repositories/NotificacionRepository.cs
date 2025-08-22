using Edusist.Core.Entities;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Data;

namespace Edusist.Infrastructure.Repositories
{
    public class NotificacionRepository : BaseRepository<Notificacion>, INotificacionRepository
    {
        public NotificacionRepository(AppDbContext context) : base(context) { }
    }
}
