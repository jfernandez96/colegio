using Edusist.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edusist.Infrastructure.Data.Configurations
{
    public class NotificacionConfiguration : IEntityTypeConfiguration<Notificacion>
    {
        public void Configure(EntityTypeBuilder<Notificacion> builder)
        {
            builder
              .HasKey(x => x.id);

            builder
                .Property(x => x.asistencia_id)
                .IsRequired();

            builder
                .Property(x => x.padre_id)
                .IsRequired();

            builder
                .Property(x => x.mensaje)
                .IsRequired()
                .HasMaxLength(500);

            builder
                .Property(x => x.estado)
                .IsRequired()
                .HasMaxLength(50);

            builder
                 .Property(x => x.fecha_envio)
                 .IsRequired();

            builder
                .Property(x => x.usuario);

            builder
                .ToTable("notificaciones");
        }
    }
}
