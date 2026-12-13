using CinemaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaRepository.Mapping
{
    public class IngressoMap : IEntityTypeConfiguration<Ingresso>
    {
        public void Configure(EntityTypeBuilder<Ingresso> builder)
        {
            builder.ToTable("Ingresso");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Documento)
                .IsRequired(true)
                .HasMaxLength(20);
            builder.Property(x => x.DataCompra).IsRequired(true);
            builder.HasOne(x => x.Sessao)
                .WithMany()
                .IsRequired(true);
            builder.Property(x => x.ValorTotal).IsRequired(true);
            builder.Property(x => x.FormaPagamento)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.HasMany(x => x.IngressoItens)
                .WithOne(x => x.Ingresso)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class IngressoItemMap : IEntityTypeConfiguration<IngressoItem>
    {
        public void Configure(EntityTypeBuilder<IngressoItem> builder)
        {
            builder.ToTable("IngressoItem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Assento).IsRequired(true);
            builder.Property(x => x.Fileira).IsRequired(true);
            builder.Property(x => x.MeiaEntrada).IsRequired(true);
            builder.HasOne(x => x.Ingresso)
                .WithMany(x => x.IngressoItens)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
