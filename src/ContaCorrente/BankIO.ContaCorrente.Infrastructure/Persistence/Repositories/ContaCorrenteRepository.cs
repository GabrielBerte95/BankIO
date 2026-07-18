using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Infrastructure.Mapping;
using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Infrastructure.Persistence.Repositories;

public sealed class ContaCorrenteRepository(ContaCorrenteDbContext context, ContaCorrenteMapper mapper) : IContaCorrenteRepository
{
    public async Task<Conta?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.ContasCorrentes
            .AsNoTracking()
            .FirstOrDefaultAsync(conta => conta.Id == id, cancellationToken);

        return entity is null ? null : mapper.ToDomain(entity);
    }

    public async Task<Conta?> ObterPorNumeroAsync(int numero, CancellationToken cancellationToken = default)
    {
        var entity = await context.ContasCorrentes
            .AsNoTracking()
            .FirstOrDefaultAsync(conta => conta.Numero == numero, cancellationToken);

        return entity is null ? null : mapper.ToDomain(entity);
    }

    public async Task AdicionarAsync(Conta conta, CancellationToken cancellationToken = default)
    {
        var entity = mapper.ToEntity(conta);
        context.ContasCorrentes.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Conta conta, CancellationToken cancellationToken = default)
    {
        var entity = await context.ContasCorrentes
            .FirstOrDefaultAsync(registro => registro.Id == conta.Id, cancellationToken);

        if (entity is null)
            return;

        entity.Nome = conta.Nome;
        entity.Ativo = conta.Ativo;

        await context.SaveChangesAsync(cancellationToken);
    }
}
