using Edusist.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edusist.Infrastructure.Data.Configurations
{
    public class PadreAlumnoConfiguration : IEntityTypeConfiguration<PadreAlumno>
    {
        public void Configure(EntityTypeBuilder<PadreAlumno> builder)
        {
            builder
               .HasKey(x => x.id);

            builder
                .Property(x => x.padre_id)
                .IsRequired();

            builder
                .Property(x => x.alumno_id)
                .IsRequired();

            builder
               .Property(x => x.usuario)
               .HasMaxLength(50);

            builder
                .ToTable("padres_alumnos");
        }
    }
}
