using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class ChamadoMap : IEntityTypeConfiguration<Chamado>
    {
        public void Configure(EntityTypeBuilder<Chamado> builder)
        {
            builder.ToTable("Chamado");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Contrato)
                .WithMany()
                .IsRequired(true);
            builder.Property(x => x.Tipo)
                .IsRequired(true)
                .HasMaxLength(30);
            builder.Property(x => x.Descricao)
                .IsRequired(true)
                .HasMaxLength(500);
            builder.Property(x => x.DataAbertura);
            builder.Property(x => x.DataFechamento)
                .IsRequired(false);
            builder.Property(x => x.Status)
                .IsRequired(true)
                .HasMaxLength(20)
                .HasDefaultValue("Aberto");
            builder.Property(x => x.Solucao)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Navigation(x => x.Contrato).AutoInclude();
        }
    }
}
