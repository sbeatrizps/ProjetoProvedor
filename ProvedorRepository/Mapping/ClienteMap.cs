using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProvedorRepository.Mapping
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Cliente");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.Documento)
                .IsRequired(true)
                .HasMaxLength(18);
            builder.HasIndex(x => x.Documento)
                .IsUnique(); 
            builder.Property(x => x.Email)
                .IsRequired(false)
                .HasMaxLength(100);
            builder.Property(x => x.Telefone)
                .IsRequired(false)
                .HasMaxLength(20);
            builder.Property(x => x.DataCadastro);
        }
    }
}
