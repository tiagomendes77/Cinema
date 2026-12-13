using CinemaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaRepository.Mapping
{
    public class SalaMap : IEntityTypeConfiguration<Sala>
    {
        public void Configure(EntityTypeBuilder<Sala> builder)
        {
            builder.ToTable("Sala");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Numero).IsRequired(true);
            builder.Property(x => x.Capacidade).IsRequired(true);
            builder.Property(x => x.Fileiras).IsRequired(true);
            builder.Property(x => x.Assentos).IsRequired(true);
        }
    }
}
