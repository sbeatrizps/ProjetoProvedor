using ProvedorDomain;
using ProvedorRepository.Base;
using ProvedorService.Base;
using Microsoft.Extensions.DependencyInjection;
using ProvedorRepository.Context;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using ProvedorService.Validators;
using Microsoft.Extensions.Logging.Abstractions;
using FluentValidation;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProvedorTest
{
    [TestClass]
    public class TestProvedorService
    {
        private ServiceCollection services = new();

        public ServiceProvider ConfigureServices()
        {
            var conStr = $"Host=localhost;Port=5432;Database=ProvedorDB;" +
                         $"Username=postgres;Password=ifsp";

            services = new ServiceCollection();
            services.AddDbContext<MyDBContext>(options => options.UseNpgsql(conStr));

            services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            services.AddScoped<IBaseRepository<Plano>, BaseRepository<Plano>>();
            services.AddScoped<IBaseService<Plano>, BaseService<Plano>>();
            services.AddScoped<IBaseRepository<Contrato>, BaseRepository<Contrato>>();
            services.AddScoped<IBaseService<Contrato>, BaseService<Contrato>>();
            services.AddScoped<IBaseRepository<Fatura>, BaseRepository<Fatura>>();
            services.AddScoped<IBaseService<Fatura>, BaseService<Fatura>>();
            services.AddScoped<IBaseRepository<Equipamento>, BaseRepository<Equipamento>>();
            services.AddScoped<IBaseService<Equipamento>, BaseService<Equipamento>>();
            services.AddScoped<IBaseRepository<Chamado>, BaseRepository<Chamado>>();
            services.AddScoped<IBaseService<Chamado>, BaseService<Chamado>>();

            services.AddSingleton(new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Cliente, Cliente>();
                cfg.CreateMap<Plano, Plano>();
                cfg.CreateMap<Contrato, Contrato>();
                cfg.CreateMap<Fatura, Fatura>();
                cfg.CreateMap<FaturaItem, FaturaItem>();
                cfg.CreateMap<Equipamento, Equipamento>();
                cfg.CreateMap<Chamado, Chamado>();
            }, NullLoggerFactory.Instance).CreateMapper());

            return services.BuildServiceProvider();
        }

        private static string Json(object obj)
        {
            return JsonSerializer.Serialize(obj, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles });
        }

        private static string NovoCpf() => Random.Shared.NextInt64(10000000000, 99999999999).ToString();
        private static string NovoNumeroSerie() => "SN" + Guid.NewGuid().ToString("N")[..10].ToUpper();
        private static string NovoMac() => string.Join(":", Enumerable.Range(0, 6).Select(_ => Random.Shared.Next(256).ToString("X2")));

        private Contrato CriarContrato(ServiceProvider serviceProvider)
        {
            var clienteService = serviceProvider.GetRequiredService<IBaseService<Cliente>>();
            var planoService = serviceProvider.GetRequiredService<IBaseService<Plano>>();
            var contratoService = serviceProvider.GetRequiredService<IBaseService<Contrato>>();

            var cliente = new Cliente { Nome = "João Pereira", Documento = NovoCpf(), Email = "joao@email.com", Telefone = "(16) 97777-0000", DataCadastro = DateTime.Now };
            clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);

            var plano = new Plano { Nome = "Fibra 500", VelocidadeDownload = 500, VelocidadeUpload = 250, Valor = 99.90m, Tecnologia = "Fibra", Ativo = true };
            planoService.Create<Plano, Plano, PlanoValidator>(plano);

            var contrato = new Contrato { Cliente = cliente, Plano = plano, DataInicio = DateTime.Today, DiaVencimento = 10, ValorMensal = 99.90m, EnderecoInstalacao = "Av. São Carlos, 500", Status = "Ativo" };
            contratoService.Create<Contrato, Contrato, ContratoValidator>(contrato);
            return contrato;
        }

        [TestMethod]
        public void TestPlanoService()
        {
            var serviceProvider = ConfigureServices();
            var planoService = serviceProvider.GetRequiredService<IBaseService<Plano>>();
            var plano = new Plano { Nome = "Rádio 100", VelocidadeDownload = 100, VelocidadeUpload = 20, Valor = 69.90m, Tecnologia = "Rádio", Ativo = true };
            var result = planoService.Create<Plano, Plano, PlanoValidator>(plano);
            Console.WriteLine(Json(result));
            Assert.IsTrue(result.Id > 0);
        }

        [TestMethod]
        public void TestPlanoInvalido()
        {
            var serviceProvider = ConfigureServices();
            var planoService = serviceProvider.GetRequiredService<IBaseService<Plano>>();
            var plano = new Plano { Nome = "X", VelocidadeDownload = 0, VelocidadeUpload = 0, Valor = 0, Tecnologia = "Satélite" };
            var erro = Assert.ThrowsExactly<ValidationException>(() => planoService.Create<Plano, Plano, PlanoValidator>(plano));
            Console.WriteLine(erro.Message);
        }

        [TestMethod]
        public void TestClienteService()
        {
            var serviceProvider = ConfigureServices();
            var clienteService = serviceProvider.GetRequiredService<IBaseService<Cliente>>();
            var cliente = new Cliente { Nome = "Ana Costa", Documento = NovoCpf(), Email = "ana@email.com", DataCadastro = DateTime.Now };
            var result = clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);
            Console.WriteLine(Json(result));
            Assert.IsTrue(result.Id > 0);
        }

        [TestMethod]
        public void TestClienteDocumentoInvalido()
        {
            var serviceProvider = ConfigureServices();
            var clienteService = serviceProvider.GetRequiredService<IBaseService<Cliente>>();
            var cliente = new Cliente { Nome = "Ana Costa", Documento = "123", DataCadastro = DateTime.Now };
            Assert.ThrowsExactly<ValidationException>(() => clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente));
        }

        [TestMethod]
        public void TestContratoService()
        {
            var serviceProvider = ConfigureServices();
            var contrato = CriarContrato(serviceProvider);
            Console.WriteLine(Json(contrato));
            Assert.IsTrue(contrato.Id > 0);
        }

        [TestMethod]
        public void TestFaturaService()
        {
            var serviceProvider = ConfigureServices();
            var contrato = CriarContrato(serviceProvider);
            var faturaService = serviceProvider.GetRequiredService<IBaseService<Fatura>>();

            var fatura = new Fatura
            {
                Contrato = contrato,
                Competencia = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                DataVencimento = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 10),
                FormaPagamento = "PIX",
                Status = "Aberta",
                Itens = new List<FaturaItem>
                {
                    new FaturaItem { Descricao = "Mensalidade", Valor = 99.90m },
                    new FaturaItem { Descricao = "Desconto", Valor = -10.00m }
                }
            };
            fatura.ValorTotal = fatura.Itens.Sum(i => i.Valor);

            var result = faturaService.Create<Fatura, Fatura, FaturaValidator>(fatura);
            Console.WriteLine(Json(result));
            Assert.IsTrue(result.Id > 0);
        }

        [TestMethod]
        public void TestFaturaTotalErrado()
        {
            var serviceProvider = ConfigureServices();
            var faturaService = serviceProvider.GetRequiredService<IBaseService<Fatura>>();
            var fatura = new Fatura
            {
                Contrato = new Contrato(),
                Competencia = new DateTime(2026, 12, 1),
                DataVencimento = new DateTime(2026, 12, 10),
                FormaPagamento = "PIX",
                Status = "Aberta",
                ValorTotal = 500, 
                Itens = new List<FaturaItem> { new FaturaItem { Descricao = "Mensalidade", Valor = 99.90m } }
            };
            Assert.ThrowsExactly<ValidationException>(() => faturaService.Create<Fatura, Fatura, FaturaValidator>(fatura));
        }

        [TestMethod]
        public void TestEquipamentoService()
        {
            var serviceProvider = ConfigureServices();
            var contrato = CriarContrato(serviceProvider);
            var equipamentoService = serviceProvider.GetRequiredService<IBaseService<Equipamento>>();

            var equipamento = new Equipamento { Tipo = "ONU", Modelo = "Huawei HG8145", NumeroSerie = NovoNumeroSerie(), Mac = NovoMac(), Contrato = contrato };
            var result = equipamentoService.Create<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
            Console.WriteLine(Json(result));
            Assert.IsTrue(result.Id > 0);
        }

        [TestMethod]
        public void TestChamadoService()
        {
            var serviceProvider = ConfigureServices();
            var contrato = CriarContrato(serviceProvider);
            var chamadoService = serviceProvider.GetRequiredService<IBaseService<Chamado>>();

            var chamado = new Chamado { Contrato = contrato, Tipo = "Suporte", Descricao = "Internet lenta à noite", DataAbertura = DateTime.Now, Status = "Aberto" };
            chamadoService.Create<Chamado, Chamado, ChamadoValidator>(chamado);

            chamado.Status = "Concluído";
            chamado.DataFechamento = DateTime.Now;
            chamado.Solucao = "Troca do cabo drop";
            var result = chamadoService.Update<Chamado, Chamado, ChamadoValidator>(chamado);
            Console.WriteLine(Json(result));
            Assert.AreEqual("Concluído", result.Status);
        }

        [TestMethod]
        public void TestChamadoConcluidoSemSolucao()
        {
            var serviceProvider = ConfigureServices();
            var chamadoService = serviceProvider.GetRequiredService<IBaseService<Chamado>>();
            var chamado = new Chamado { Contrato = new Contrato(), Tipo = "Suporte", Descricao = "Sem sinal", DataAbertura = DateTime.Now, Status = "Concluído" };
            Assert.ThrowsExactly<ValidationException>(() => chamadoService.Create<Chamado, Chamado, ChamadoValidator>(chamado));
        }
    }
}
