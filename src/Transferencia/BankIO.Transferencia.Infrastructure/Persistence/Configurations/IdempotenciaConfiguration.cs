using BankIO.Transferencia.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankIO.Transferencia.Infrastructure.Persistence.Configurations;

public class IdempotenciaConfiguration : IEntityTypeConfiguration<IdempotenciaEntity>
{
    public void Configure(EntityTypeBuilder<IdempotenciaEntity> builder)
    {
        builder.ToTable("IDEMPOTENCIA");

        builder.HasKey(x => x.ChaveIdempotencia);
        builder.Property(x => x.ChaveIdempotencia).HasColumnName("CHAVE_IDEMPOTENCIA");
        builder.Property(x => x.Requisicao).HasColumnName("REQUISICAO").HasMaxLength(1000);
        builder.Property(x => x.Resultado).HasColumnName("RESULTADO").HasMaxLength(1000);
    }
}
