using AutoMapper;
using CinemaApp.Cadastros;
using CinemaApp.Models;
using CinemaDomain;
using CinemaRepository.Base;
using CinemaRepository.Context;
using CinemaService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace CinemaApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services = null!;
        public static IServiceProvider ServiceProvider = null!;

        public static void Configure()
        {
            Services = new ServiceCollection();

            var configPath = Path.Combine(AppContext.BaseDirectory, "Config", "ConfigDB.txt");
            var strCon = File.ReadAllText(configPath).Trim();
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));

            Services.AddScoped<IBaseRepository<Genero>, BaseRepository<Genero>>();
            Services.AddScoped<IBaseRepository<Filme>, BaseRepository<Filme>>();
            Services.AddScoped<IBaseRepository<Sala>, BaseRepository<Sala>>();
            Services.AddScoped<IBaseRepository<Sessao>, BaseRepository<Sessao>>();
            Services.AddScoped<IBaseRepository<Ingresso>, BaseRepository<Ingresso>>();
            Services.AddScoped<IBaseRepository<IngressoItem>, BaseRepository<IngressoItem>>();

            Services.AddScoped<IBaseService<Genero>, BaseService<Genero>>();
            Services.AddScoped<IBaseService<Filme>, BaseService<Filme>>();
            Services.AddScoped<IBaseService<Sala>, BaseService<Sala>>();
            Services.AddScoped<IBaseService<Sessao>, BaseService<Sessao>>();
            Services.AddScoped<IBaseService<Ingresso>, BaseService<Ingresso>>();
            Services.AddScoped<IBaseService<IngressoItem>, BaseService<IngressoItem>>();

            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Genero, GeneroViewModel>().ReverseMap();

                config.CreateMap<Filme, FilmeViewModel>()
                    .ForMember(dest => dest.GeneroId, opt => opt.MapFrom(src => src.Genero != null ? src.Genero.Id : 0))
                    .ForMember(dest => dest.GeneroNome, opt => opt.MapFrom(src => src.Genero != null ? src.Genero.Nome : string.Empty));

                config.CreateMap<Sala, SalaViewModel>().ReverseMap();

                config.CreateMap<Sessao, SessaoViewModel>()
                    .ForMember(dest => dest.FilmeId, opt => opt.MapFrom(src => src.Filme != null ? src.Filme.Id : 0))
                    .ForMember(dest => dest.FilmeNome, opt => opt.MapFrom(src => src.Filme != null ? src.Filme.Nome : string.Empty))
                    .ForMember(dest => dest.SalaId, opt => opt.MapFrom(src => src.Sala != null ? src.Sala.Id : 0))
                    .ForMember(dest => dest.SalaNumero, opt => opt.MapFrom(src => src.Sala != null ? src.Sala.Numero : 0));

                config.CreateMap<Ingresso, IngressoViewModel>()
                    .ForMember(dest => dest.SessaoId, opt => opt.MapFrom(src => src.Sessao != null ? src.Sessao.Id : 0))
                    .ForMember(dest => dest.SessaoDescricao, opt => opt.MapFrom(src =>
                        src.Sessao != null
                            ? $"{(src.Sessao.Filme != null ? src.Sessao.Filme.Nome : string.Empty)} - Sala {(src.Sessao.Sala != null ? src.Sessao.Sala.Numero.ToString() : string.Empty)} ({src.Sessao.Data:dd/MM/yyyy HH:mm})"
                            : string.Empty))
                    .ForMember(dest => dest.QuantidadeItens, opt => opt.MapFrom(src => src.IngressoItens != null ? src.IngressoItens.Count : 0));

                config.CreateMap<IngressoItem, IngressoItemViewModel>()
                    .ForMember(dest => dest.IngressoId, opt => opt.MapFrom(src => src.Ingresso != null ? src.Ingresso.Id : 0))
                    .ForMember(dest => dest.Valor, opt => opt.MapFrom(src =>
                        src.Ingresso != null && src.Ingresso.Sessao != null
                            ? (src.MeiaEntrada ? src.Ingresso.Sessao.Preco / 2m : src.Ingresso.Sessao.Preco)
                            : 0m));
            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());

            Services.AddTransient<CadastroGenero>();
            Services.AddTransient<CadastroFilme>();
            Services.AddTransient<CadastroSala>();
            Services.AddTransient<CadastroSessao>();
            Services.AddTransient<CadastroIngresso>();

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
