using AutoMapper;
using CinemaDomain;
using CinemaRepository.Base;
using CinemaRepository.Context;
using CinemaService.Base;
using CinemaService.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace CinemaTest
{
    [TestClass]
    public class TestCinemaService
    {
        private static ServiceProvider ConfigureServices()
        {
            var conStr = "Host=localhost;Port=5432;Database=CinemaDB;Username=postgres;Password=ifsp";

            var services = new ServiceCollection();
            services.AddDbContext<MyDBContext>(options => options.UseNpgsql(conStr));
            services.AddScoped<IBaseRepository<Genero>, BaseRepository<Genero>>();
            services.AddScoped<IBaseService<Genero>, BaseService<Genero>>();
            services.AddSingleton(new MapperConfiguration(_ => { }, NullLoggerFactory.Instance).CreateMapper());

            return services.BuildServiceProvider();
        }

        [TestMethod]
        public void TestValidadores()
        {
            var genero = new Genero { Nome = "Ação" };
            Assert.IsTrue(new GeneroValidator().Validate(genero).IsValid);

            var filme = new Filme { Nome = "Up", Classificacao = "Livre", Genero = genero, Duracao = 96 };
            Assert.IsTrue(new FilmeValidator().Validate(filme).IsValid);

            var sala = new Sala { Numero = 1, Fileiras = 5, Assentos = 10, Capacidade = 50 };
            Assert.IsTrue(new SalaValidator().Validate(sala).IsValid);

            var sessao = new Sessao { Filme = filme, Sala = sala, Data = DateTime.Now.AddDays(1), Preco = 30m };
            Assert.IsTrue(new SessaoValidator().Validate(sessao).IsValid);

            var ingresso = new Ingresso
            {
                Documento = "12345678901",
                DataCompra = DateTime.Now,
                Sessao = sessao,
                FormaPagamento = "Pix",
                ValorTotal = 30m,
                IngressoItens = new List<IngressoItem>
                {
                    new() { Fileira = 1, Assento = 1, MeiaEntrada = false }
                }
            };
            Assert.IsTrue(new IngressoValidator().Validate(ingresso).IsValid);
        }

        [TestMethod]
        public void TestGeneroService()
        {
            var serviceProvider = ConfigureServices();
            var generoService = serviceProvider.GetRequiredService<IBaseService<Genero>>();
            var genero = new Genero { Nome = "Romance" };
            var result = generoService.Create<Genero, Genero, GeneroValidator>(genero);
            Console.WriteLine(JsonSerializer.Serialize(result));
            Assert.IsTrue(result.Id > 0);
        }
    }
}
