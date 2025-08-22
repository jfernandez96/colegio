using Edusist.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edusist.Infrastructure.Data.Configurations
{
    public class AsistenciaConfiguration : IEntityTypeConfiguration<Asistencia>
    {
        public void Configure(EntityTypeBuilder<Asistencia> builder)
        {
            builder
              .HasKey(x => x.id);

            builder
                .Property(x => x.alumno_id)
                .IsRequired();

            builder
                .Property(x => x.fecha)
                .IsRequired();

            builder
                .Property(x => x.hora_ingreso)
                .IsRequired();

            builder
                .Property(x => x.hora_salida)
                .IsRequired();

            builder
                .Property(x => x.tipo_evento)
                .IsRequired()
                .HasMaxLength(10);

            builder
                .Property(x => x.registrado_por)
                .IsRequired()
                .HasMaxLength(100);

            builder
                 .Property(x => x.created_at)
                 .IsRequired();

            builder
                .Property(x => x.estado);

            builder
                .ToTable("asistencias");
        }
    }
}
