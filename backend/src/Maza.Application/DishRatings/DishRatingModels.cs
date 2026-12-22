namespace Maza.Application.DishRatings;

public record DishRatingDto(
    long DishId,
    string Code,
    string NameRu,
    string NameTj,
    string NameEn,
    double AverageRating,
    int RatingsCount,
    short? MyRating);

public interface IDishRatingRepository
{
    Task<DishRatingDto> RateAsync(Guid userId, Guid venueId, long dishId, short rating, CancellationToken ct = default);

    Task<IReadOnlyList<DishRatingDto>> GetForVenueAsync(Guid venueId, Guid? currentUserId, CancellationToken ct = default);
}
