using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class ContratoMap : IEntityTypeConfiguration<Contrato>
    {
        public void Configure(EntityTypeBuilder<Contrato> builder)
        {
            builder.ToTable("Contrato");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Cliente)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Plano)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.DataInicio);
            builder.Property(x => x.DiaVencimento);
            builder.Property(x => x.ValorMensal)
                .HasPrecision(10, 2);
            builder.Property(x => x.EnderecoInstalacao)
                .IsRequired(true)
                .HasMaxLength(200);
            builder.Property(x => x.Status)
                .IsRequired(true)
                .HasMaxLength(20)
                .HasDefaultValue("Ativo");

            builder.Navigation(x => x.Cliente).AutoInclude();
            builder.Navigation(x => x.Plano).AutoInclude();
        }
    }
}
