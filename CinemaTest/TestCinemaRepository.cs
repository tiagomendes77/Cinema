using System.Text.Json;
using CinemaDomain;
using CinemaRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace CinemaTest
{
    [TestClass]
    public class TestCinemaRepository
    {
        private static MyDBContext CreateContext()
        {
            var conStr = "Host=localhost;Port=5432;Database=CinemaDB;Username=postgres;Password=ifsp";
            var options = new DbContextOptionsBuilder<MyDBContext>()
                .UseNpgsql(conStr)
                .Options;

            return new MyDBContext(options);
        }

        [TestMethod]
        public void CriarBanco()
        {
            using var db = CreateContext();
            Assert.IsNotNull(db);
        }

        [TestMethod]
        public void InsertGenero()
        {
            using var db = CreateContext();
            db.Genero.AddRange(
                new Genero { Nome = "Comédia" },
                new Genero { Nome = "Terror" },
                new Genero { Nome = "Ação" }
            );
            db.SaveChanges();
        }

        [TestMethod]
        public void ListarGenero()
        {
            using var db = CreateContext();
            foreach (var item in db.Genero)
            {
                Console.WriteLine(JsonSerializer.Serialize(item));
            }
        }
    }
}
