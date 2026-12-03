using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class FaturaMap : IEntityTypeConfiguration<Fatura>
    {
        public void Configure(EntityTypeBuilder<Fatura> builder)
        {
            builder.ToTable("Fatura");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Contrato)
                .WithMany()
                .IsRequired(true);
            builder.Property(x => x.Competencia);
            builder.Property(x => x.DataVencimento);
            builder.Property(x => x.DataPagamento)
                .IsRequired(false);
            builder.Property(x => x.ValorTotal)
                .HasPrecision(10, 2);
            builder.Property(x => x.FormaPagamento)
                .HasMaxLength(20);
            builder.Property(x => x.Status)
                .IsRequired(true)
                .HasMaxLength(20)
                .HasDefaultValue("Aberta");
            builder.HasMany(x => x.Itens).WithOne(x => x.Fatura).OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Contrato).AutoInclude();
            builder.Navigation(x => x.Itens).AutoInclude();
        }
    }
}
