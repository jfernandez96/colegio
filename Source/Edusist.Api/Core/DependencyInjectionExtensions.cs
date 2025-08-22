using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Core.Interfaces.Services;
using Edusist.Infrastructure.Data;
using Edusist.Infrastructure.Repositories;
using Edusist.Service;

namespace Edusist.Api.Core
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped(typeof(IPadreRepository), typeof(PadreRepository));
            services.AddScoped(typeof(IAlumnoRepository), typeof(AlumnoRepository));
            services.AddScoped(typeof(IPadreAlumnoRepository), typeof(PadreAlumnoRepository));
            services.AddScoped(typeof(IAsistenciaRepository), typeof(AsistenciaRepository));
            services.AddScoped(typeof(INotificacionRepository), typeof(NotificacionRepository));

            services.AddScoped(typeof(IPadreService), typeof(PadreService));
            services.AddScoped(typeof(IAlumnoService), typeof(AlumnoService));
            services.AddScoped(typeof(IAsistenciaService), typeof(AsistenciaService));
            services.AddScoped(typeof(INotificacionService), typeof(NotificacionService));
            // Agrega aquí más servicios según crezcan tus capas/repositorios
            return services;
        }
    }
}
