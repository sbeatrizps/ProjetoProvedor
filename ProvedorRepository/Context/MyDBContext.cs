using ProvedorDomain;
using ProvedorRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace ProvedorRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Plano> Plano { get; set; }
        public DbSet<Contrato> Contrato { get; set; }
        public DbSet<Fatura> Fatura { get; set; }
        public DbSet<FaturaItem> FaturaItem { get; set; }
        public DbSet<Equipamento> Equipamento { get; set; }
        public DbSet<Chamado> Chamado { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<Plano>(new PlanoMap().Configure);
            modelBuilder.Entity<Contrato>(new ContratoMap().Configure);
            modelBuilder.Entity<Fatura>(new FaturaMap().Configure);
            modelBuilder.Entity<FaturaItem>(new FaturaItemMap().Configure);
            modelBuilder.Entity<Equipamento>(new EquipamentoMap().Configure);
            modelBuilder.Entity<Chamado>(new ChamadoMap().Configure);
        }

    }
}
