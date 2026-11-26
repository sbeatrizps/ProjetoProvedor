using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class FaturaItemMap : IEntityTypeConfiguration<FaturaItem>
    {
        public void Configure(EntityTypeBuilder<FaturaItem> builder)
        {
            builder.ToTable("FaturaItem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Descricao) 
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.Valor) 
                .HasPrecision(10, 2);
            builder.HasOne(x => x.Fatura).WithMany(x => x.Itens).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
