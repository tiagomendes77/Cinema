using System.Diagnostics;
using System.Text.Json;
using CinemaDomain;

namespace CinemaTest
{
    [TestClass]
    public sealed class TestCinemaDomain
    {
        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions { WriteIndented = true };
        }

        [TestMethod]
        public void TestGenero()
        {
            var genero = new Genero { Id = 1, Nome = "Suspense" };
            var generoJson = JsonSerializer.Serialize(genero, OptionsJson());
            Debug.WriteLine(generoJson);
            Assert.IsNotNull(generoJson);
        }

        [TestMethod]
        public void TestFilme()
        {
            var genero = new Genero { Id = 1, Nome = "Suspense" };
            var filme = new Filme { Id = 1, Nome = "Jurassic Park", Genero = genero, Classificacao = "18+", Duracao = 120 };
            var filmeJson = JsonSerializer.Serialize(filme, OptionsJson());
            Debug.WriteLine(filmeJson);
            Assert.IsNotNull(filmeJson);
        }

        [TestMethod]
        public void TestSala()
        {
            var sala = new Sala { Id = 1, Numero = 1, Fileiras = 10, Assentos = 15, Capacidade = 150 };
            var salaJson = JsonSerializer.Serialize(sala, OptionsJson());
            Debug.WriteLine(salaJson);
            Assert.IsNotNull(salaJson);
        }

        [TestMethod]
        public void TestSessao()
        {
            var sessao = new Sessao { Data = DateTime.Now.AddDays(1), Preco = 35m };
            var sessaoJson = JsonSerializer.Serialize(sessao, OptionsJson());
            Debug.WriteLine(sessaoJson);
            Assert.IsNotNull(sessaoJson);
        }

        [TestMethod]
        public void TestIngresso()
        {
            var sala = new Sala { Id = 1, Numero = 1, Fileiras = 5, Assentos = 10, Capacidade = 50 };
            var sessao = new Sessao { Id = 1, Data = DateTime.Now.AddDays(1), Sala = sala, Preco = 30m };
            var ingresso = new Ingresso
            {
                Id = 1,
                Documento = "12345678901",
                DataCompra = DateTime.Now,
                Sessao = sessao,
                FormaPagamento = "Pix",
                ValorTotal = 45m,
                IngressoItens = new List<IngressoItem>
                {
                    new() { Fileira = 1, Assento = 1, MeiaEntrada = false },
                    new() { Fileira = 1, Assento = 2, MeiaEntrada = true }
                }
            };

            var ingressoJson = JsonSerializer.Serialize(ingresso, OptionsJson());
            Debug.WriteLine(ingressoJson);
            Assert.IsNotNull(ingressoJson);
        }
    }
}
