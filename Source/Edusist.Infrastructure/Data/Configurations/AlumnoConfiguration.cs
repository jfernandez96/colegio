using Edusist.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edusist.Infrastructure.Data.Configurations
{
    public class AlumnoConfiguration  : IEntityTypeConfiguration<Alumno>
    {
        public void Configure(EntityTypeBuilder<Alumno> builder)
        {

            builder
                .HasKey(x => x.id);

            builder
                .Property(x => x.codigo)
                .IsRequired()
                .HasMaxLength(50);

            builder
                .Property(x => x.nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(x => x.apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(x => x.dni)
                .IsRequired()
                .HasMaxLength(15);

            builder
                .Property(x => x.idgrado)
                .IsRequired();

            builder
                .Property(x => x.idseccion);

            builder
                 .Property(x => x.qr_code)
                 .IsRequired()
                 .HasMaxLength(200);

            builder
                .Property(x => x.estado);

            builder
               .Property(x => x.usuario)
               .HasMaxLength(50);

            builder
                 .Property(x => x.created_at)
                 .IsRequired();

            builder
                .ToTable("alumnos");
        }
    }
}
