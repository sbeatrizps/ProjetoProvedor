using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class PlanoMap : IEntityTypeConfiguration<Plano>
    {
        public void Configure(EntityTypeBuilder<Plano> builder)
        {
            builder.ToTable("Plano");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(50);
            builder.Property(x => x.VelocidadeDownload); 
            builder.Property(x => x.VelocidadeUpload);  
            builder.Property(x => x.Valor)
                .HasPrecision(10, 2);
            builder.Property(x => x.Tecnologia)
                .IsRequired(true)
                .HasMaxLength(20);
            builder.Property(x => x.Ativo);
        }
    }
}
