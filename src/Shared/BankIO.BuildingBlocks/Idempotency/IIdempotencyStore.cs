namespace BankIO.BuildingBlocks.Idempotency;

public interface IIdempotencyStore
{
    Task<string?> GetResultAsync(Guid key, CancellationToken cancellationToken = default);

    Task SaveAsync(Guid key, string request, string result, CancellationToken cancellationToken = default);
}
