using ProvedorApp.Cadastros;
using ProvedorApp.Models;
using ProvedorDomain;
using AutoMapper;
using ProvedorRepository.Base;
using ProvedorRepository.Context;
using ProvedorService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace ProvedorApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services { get; private set; } = new();
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        public static void Configure()
        {
            Services = new ServiceCollection();

            #region Banco de Dados Injeção de Dependência
            var caminhoConfig = Path.Combine(AppContext.BaseDirectory, "Config", "ConfigDB.txt");
            var strCon = File.ReadAllText(caminhoConfig).Trim();
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<Plano>, BaseRepository<Plano>>();
            Services.AddScoped<IBaseRepository<Contrato>, BaseRepository<Contrato>>();
            Services.AddScoped<IBaseRepository<Fatura>, BaseRepository<Fatura>>();
            Services.AddScoped<IBaseRepository<Equipamento>, BaseRepository<Equipamento>>();
            Services.AddScoped<IBaseRepository<Chamado>, BaseRepository<Chamado>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<Plano>, BaseService<Plano>>();
            Services.AddScoped<IBaseService<Contrato>, BaseService<Contrato>>();
            Services.AddScoped<IBaseService<Fatura>, BaseService<Fatura>>();
            Services.AddScoped<IBaseService<Equipamento>, BaseService<Equipamento>>();
            Services.AddScoped<IBaseService<Chamado>, BaseService<Chamado>>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cliente, ClienteViewModel>();

                config.CreateMap<Plano, PlanoViewModel>();

                config.CreateMap<Contrato, ContratoViewModel>()
                    .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.Cliente.Id))
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ForMember(dest => dest.PlanoId, opt => opt.MapFrom(src => src.Plano.Id))
                    .ForMember(dest => dest.PlanoNome, opt => opt.MapFrom(src => src.Plano.Nome));

                config.CreateMap<Fatura, FaturaViewModel>()
                    .ForMember(dest => dest.ContratoId, opt => opt.MapFrom(src => src.Contrato.Id))
                    .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.Contrato.Cliente.Nome));

                config.CreateMap<Equipamento, EquipamentoViewModel>()
                    .ForMember(dest => dest.ContratoId, opt => opt.MapFrom(src => src.Contrato != null ? src.Contrato.Id : (int?)null))
                    .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src => src.Contrato != null ? src.Contrato.Cliente.Nome : "Em estoque"));

                config.CreateMap<Chamado, ChamadoViewModel>()
                    .ForMember(dest => dest.ContratoId, opt => opt.MapFrom(src => src.Contrato.Id))
                    .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.Contrato.Cliente.Nome));

            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());

            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroPlano>();
            Services.AddTransient<CadastroContrato>();
            Services.AddTransient<CadastroEquipamento>();
            Services.AddTransient<CadastroFatura>();
            Services.AddTransient<CadastroChamado>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
