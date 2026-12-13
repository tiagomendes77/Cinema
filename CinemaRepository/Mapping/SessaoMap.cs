using CinemaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaRepository.Mapping
{
    public class SessaoMap : IEntityTypeConfiguration<Sessao>
    {
        public void Configure(EntityTypeBuilder<Sessao> builder)
        {
            builder.ToTable("Sessao");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Filme)
                .WithMany()
                .IsRequired(true);
            builder.Property(x => x.Data).IsRequired(true);
            builder.HasOne(x => x.Sala)
                .WithMany()
                .IsRequired(true);
            builder.Property(x => x.Preco).IsRequired(true);
        }
    }
}
