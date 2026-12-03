using ProvedorDomain;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProvedorTest
{
    [TestClass]
    public class TestProvedorRepository
    {
        public partial class MyDBContext : DbContext
        {
            public DbSet<Cliente> Cliente { get; set; }
            public DbSet<Plano> Plano { get; set; }
            public DbSet<Contrato> Contrato { get; set; }
            public DbSet<Fatura> Fatura { get; set; }
            public DbSet<FaturaItem> FaturaItem { get; set; }
            public DbSet<Equipamento> Equipamento { get; set; }
            public DbSet<Chamado> Chamado { get; set; }

            public MyDBContext()
            {
                AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
                Database.EnsureCreated();
            }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                base.OnConfiguring(optionsBuilder);
                var server = "localhost";
                var port = "5432";
                var username = "postgres";
                var password = "ifsp";
                var database = "ProvedorDB";
                var conStr = $"Host={server};Port={port};Database={database};" +
                             $"Username={username};Password={password}";

                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseNpgsql(conStr);
                }
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProvedorRepository.Mapping.ClienteMap).Assembly);
            }
        }

        private static string NovoCpf()
        {
            return Random.Shared.NextInt64(10000000000, 99999999999).ToString();
        }

        private static string Json(object obj)
        {
            return JsonSerializer.Serialize(obj, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles });
        }

        [TestMethod]
        public void CriarBanco()
        {
            using (var db = new MyDBContext())
            {
                Assert.IsNotNull(db);
            }
        }

        [TestMethod]
        public void InsertPlano()
        {
            using (var db = new MyDBContext())
            {
                db.Plano.Add(new Plano { Nome = "Fibra 300", VelocidadeDownload = 300, VelocidadeUpload = 150, Valor = 79.90m, Tecnologia = "Fibra", Ativo = true });
                db.Plano.Add(new Plano { Nome = "Fibra 600", VelocidadeDownload = 600, VelocidadeUpload = 300, Valor = 109.90m, Tecnologia = "Fibra", Ativo = true });
                db.Plano.Add(new Plano { Nome = "Rádio 50", VelocidadeDownload = 50, VelocidadeUpload = 10, Valor = 59.90m, Tecnologia = "Rádio", Ativo = true });
                db.SaveChanges();
                Assert.IsTrue(db.Plano.Count() >= 3);
            }
        }

        [TestMethod]
        public void ListarPlano()
        {
            using (var db = new MyDBContext())
            {
                foreach (var item in db.Plano)
                {
                    Console.WriteLine(Json(item));
                }
            }
        }

        [TestMethod]
        public void InsertContratoComFatura()
        {
            using (var db = new MyDBContext())
            {
                var cliente = new Cliente { Nome = "Maria Silva", Documento = NovoCpf(), Email = "maria@email.com", Telefone = "(16) 98888-0000", DataCadastro = DateTime.Now };
                var plano = new Plano { Nome = "Fibra 500", VelocidadeDownload = 500, VelocidadeUpload = 250, Valor = 99.90m, Tecnologia = "Fibra", Ativo = true };
                var contrato = new Contrato { Cliente = cliente, Plano = plano, DataInicio = DateTime.Today, DiaVencimento = 10, ValorMensal = 99.90m, EnderecoInstalacao = "Rua A, 10", Status = "Ativo" };
                var fatura = new Fatura
                {
                    Contrato = contrato,
                    Competencia = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                    DataVencimento = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 10),
                    FormaPagamento = "Boleto",
                    Status = "Aberta",
                    Itens = new List<FaturaItem>
                    {
                        new FaturaItem { Descricao = "Mensalidade", Valor = 99.90m },
                        new FaturaItem { Descricao = "Taxa de instalação", Valor = 50.00m }
                    }
                };
                fatura.ValorTotal = fatura.Itens.Sum(i => i.Valor);

                db.Fatura.Add(fatura); 
                db.SaveChanges();

                Assert.IsTrue(fatura.Id > 0);
                Assert.AreEqual(2, db.FaturaItem.Count(i => i.Fatura.Id == fatura.Id));
            }
        }

        [TestMethod]
        public void ListarFatura()
        {
            using (var db = new MyDBContext())
            {
                var faturas = db.Fatura
                    .Include(f => f.Itens)
                    .Include(f => f.Contrato).ThenInclude(c => c.Cliente)
                    .ToList();
                foreach (var item in faturas)
                {
                    Console.WriteLine(Json(item));
                }
            }
        }
    }
}
