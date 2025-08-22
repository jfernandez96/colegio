using Edusist.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edusist.Infrastructure.Data.Configurations
{
    public class PadreConfiguration : IEntityTypeConfiguration<Padre>
    {
        public void Configure(EntityTypeBuilder<Padre> builder)
        {

            builder
                .HasKey(x => x.id);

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
                .Property(x => x.telefono)
                .IsRequired()
                .HasMaxLength(20);

            builder
                .Property(x => x.email)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(x => x.estado);

            builder
               .Property(x => x.usuario)
               .HasMaxLength(50);

            builder
                 .Property(x => x.created_at)
                 .IsRequired();

            builder
                .ToTable("padres");
        }
    }
}
