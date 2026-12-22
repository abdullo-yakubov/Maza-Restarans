using Maza.Application.Loyalty;
using Maza.Domain.Loyalty;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Loyalty;

public class LoyaltyRepository : ILoyaltyRepository
{
    private readonly MazaDbContext _db;

    public LoyaltyRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<LoyaltyAccountDto> GetAccountAsync(Guid userId, CancellationToken ct = default)
    {
        var account = await _db.LoyaltyAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId, ct);
        var transactions = await _db.PointTransactions.AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(20)
            .Select(t => new PointTransactionDto(t.Id, t.Amount, t.Type, t.RefId, t.CreatedAt))
            .ToListAsync(ct);

        return new LoyaltyAccountDto(account?.PointsBalance ?? 0, transactions.ToArray());
    }

    public async Task<LoyaltyAccountDto> AddTransactionAsync(Guid userId, int amount, string type, string? refId, CancellationToken ct = default)
    {
        var account = await _db.LoyaltyAccounts.FirstOrDefaultAsync(a => a.UserId == userId, ct);
        if (account is null)
        {
            account = new LoyaltyAccount { UserId = userId, PointsBalance = 0 };
            _db.LoyaltyAccounts.Add(account);
        }

        account.PointsBalance += amount;
        _db.PointTransactions.Add(new PointTransaction { UserId = userId, Amount = amount, Type = type, RefId = refId });
        await _db.SaveChangesAsync(ct);

        return await GetAccountAsync(userId, ct);
    }

    public Task<int> GetBalanceAsync(Guid userId, CancellationToken ct = default)
        => _db.LoyaltyAccounts.AsNoTracking()
            .Where(a => a.UserId == userId)
            .Select(a => a.PointsBalance)
            .FirstOrDefaultAsync(ct);

    public async Task<bool> TryRedeemAsync(Guid userId, int amount, string refId, CancellationToken ct = default)
    {
        if (amount <= 0) return true;

        // Use a transaction + tracked read so the balance check and deduction happen as one
        // atomic unit, preventing a lost-update race if two redeem requests run concurrently
        // for the same user (EF Core's optimistic concurrency via SaveChanges still applies on
        // top of this, but the transaction also ensures the read+write pair is isolated).
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        var account = await _db.LoyaltyAccounts.FirstOrDefaultAsync(a => a.UserId == userId, ct);
        if (account is null || account.PointsBalance < amount)
        {
            await transaction.RollbackAsync(ct);
            return false;
        }

        account.PointsBalance -= amount;
        _db.PointTransactions.Add(new PointTransaction { UserId = userId, Amount = -amount, Type = "spend", RefId = refId });

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    public Task<bool> HasTransactionForRefAsync(Guid userId, string type, string refId, CancellationToken ct = default)
        => _db.PointTransactions.AsNoTracking()
            .AnyAsync(t => t.UserId == userId && t.Type == type && t.RefId == refId, ct);
}
