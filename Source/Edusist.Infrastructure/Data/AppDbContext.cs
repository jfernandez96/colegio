using Edusist.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Edusist.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PadreConfiguration());
            modelBuilder.ApplyConfiguration(new AlumnoConfiguration());
            modelBuilder.ApplyConfiguration(new PadreAlumnoConfiguration());
            modelBuilder.ApplyConfiguration(new AsistenciaConfiguration());
            modelBuilder.ApplyConfiguration(new NotificacionConfiguration());
        }
    }
}
