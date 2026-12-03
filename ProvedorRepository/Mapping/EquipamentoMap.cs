using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class EquipamentoMap : IEntityTypeConfiguration<Equipamento>
    {
        public void Configure(EntityTypeBuilder<Equipamento> builder)
        {
            builder.ToTable("Equipamento");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Tipo)
                .IsRequired(true)
                .HasMaxLength(20);
            builder.Property(x => x.Modelo)
                .IsRequired(true)
                .HasMaxLength(50);
            builder.Property(x => x.NumeroSerie)
                .IsRequired(true)
                .HasMaxLength(50);
            builder.HasIndex(x => x.NumeroSerie)
                .IsUnique();
            builder.Property(x => x.Mac)
                .IsRequired(true)
                .HasMaxLength(17);
            builder.HasOne(x => x.Contrato)
                .WithMany()
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Navigation(x => x.Contrato).AutoInclude();
        }
    }
}
