namespace Maza.Application.Loyalty;

public record PointTransactionDto(long Id, int Amount, string Type, string? RefId, DateTimeOffset CreatedAt);
public record LoyaltyAccountDto(int PointsBalance, PointTransactionDto[] RecentTransactions);
public record ScanReceiptRequest(string QrOrReceipt, Guid VenueId);

public interface ILoyaltyRepository
{
    Task<LoyaltyAccountDto> GetAccountAsync(Guid userId, CancellationToken ct = default);
    Task<LoyaltyAccountDto> AddTransactionAsync(Guid userId, int amount, string type, string? refId, CancellationToken ct = default);

    /// <summary>
    /// Returns the current points balance without tracking, used for pre-flight validation
    /// (e.g. surfacing a friendly error before attempting a booking).
    /// </summary>
    Task<int> GetBalanceAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Atomically checks that the user has at least <paramref name="amount"/> points and, if so,
    /// deducts them and records a "spend" point_transactions row in a single SaveChanges call
    /// (guarding against a lost-update race between concurrent redeem attempts).
    /// Returns false if the balance was insufficient (no rows changed).
    /// </summary>
    Task<bool> TryRedeemAsync(Guid userId, int amount, string refId, CancellationToken ct = default);

    /// <summary>
    /// Returns true only the first time it is called for a given (userId, type, refId) triple —
    /// used to make earn-on-review / earn-on-visit idempotent (e.g. safe against retries or
    /// double-invocation) by checking for an existing point_transactions row before crediting.
    /// </summary>
    Task<bool> HasTransactionForRefAsync(Guid userId, string type, string refId, CancellationToken ct = default);
}
