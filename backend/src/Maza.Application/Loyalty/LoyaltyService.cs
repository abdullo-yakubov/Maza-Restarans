using Microsoft.Extensions.Options;

namespace Maza.Application.Loyalty;

public class LoyaltyException : Exception
{
    public LoyaltyException(string message) : base(message) { }
}

public class LoyaltyService
{
    /// <summary>Cashback points awarded per receipt/QR scan (placeholder flat amount pending real OCR/receipt-value parsing).</summary>
    private const int CashbackPointsPerScan = 50;

    private readonly ILoyaltyRepository _repository;
    private readonly LoyaltyOptions _options;

    public LoyaltyService(ILoyaltyRepository repository, IOptions<LoyaltyOptions> options)
    {
        _repository = repository;
        _options = options.Value;
    }

    public Task<LoyaltyAccountDto> GetAccountAsync(Guid userId, CancellationToken ct = default)
        => _repository.GetAccountAsync(userId, ct);

    public Task<LoyaltyAccountDto> ScanAsync(Guid userId, ScanReceiptRequest request, CancellationToken ct = default)
        => _repository.AddTransactionAsync(userId, CashbackPointsPerScan, "cashback", request.VenueId.ToString(), ct);

    /// <summary>
    /// Awards points for a successfully published review. Idempotent per reviewId: calling this
    /// more than once for the same review (e.g. retried message) has no further effect.
    /// </summary>
    public async Task AwardForPublishedReviewAsync(Guid userId, Guid reviewId, CancellationToken ct = default)
    {
        var refId = reviewId.ToString();
        if (await _repository.HasTransactionForRefAsync(userId, "earn", refId, ct))
        {
            return;
        }

        await _repository.AddTransactionAsync(userId, _options.PointsPerPublishedReview, "earn", refId, ct);
    }

    /// <summary>
    /// Awards points for a geo-verified visit. Idempotent per visitId.
    /// </summary>
    public async Task AwardForVerifiedVisitAsync(Guid userId, long visitId, CancellationToken ct = default)
    {
        var refId = visitId.ToString();
        if (await _repository.HasTransactionForRefAsync(userId, "earn", refId, ct))
        {
            return;
        }

        await _repository.AddTransactionAsync(userId, _options.PointsPerVerifiedVisit, "earn", refId, ct);
    }

    /// <summary>
    /// Validates and converts a requested points-to-redeem amount into a somoni discount for a
    /// booking, atomically deducting the points. Throws <see cref="LoyaltyException"/> if the
    /// amount exceeds the per-booking cap or the user's balance.
    /// </summary>
    public async Task<int> RedeemForBookingAsync(Guid userId, int pointsToRedeem, Guid bookingId, CancellationToken ct = default)
    {
        if (pointsToRedeem <= 0) return 0;

        if (pointsToRedeem > _options.MaxPointsRedeemedPerBooking)
        {
            throw new LoyaltyException($"Cannot redeem more than {_options.MaxPointsRedeemedPerBooking} points per booking.");
        }

        var redeemed = await _repository.TryRedeemAsync(userId, pointsToRedeem, bookingId.ToString(), ct);
        if (!redeemed)
        {
            throw new LoyaltyException("Insufficient points balance.");
        }

        return (int)Math.Round(pointsToRedeem * _options.SomoniPerPoint);
    }
}
