using Maza.Domain.Analytics;
using Maza.Domain.Bookings;
using Maza.Domain.Cabinet;
using Maza.Domain.Catalog;
using Maza.Domain.Content;
using Maza.Domain.Gamification;
using Maza.Domain.Geo;
using Maza.Domain.Identity;
using Maza.Domain.Loyalty;
using Maza.Domain.Media;
using Maza.Domain.Menu;
using Maza.Domain.Reviews;
using Maza.Domain.Social;
using Maza.Domain.SystemEntities;
using Maza.Domain.UserActions;
using Maza.Domain.Venues;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Persistence;

public class MazaDbContext : DbContext
{
    public MazaDbContext(DbContextOptions<MazaDbContext> options) : base(options)
    {
    }

    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<UserAuthMethod> UserAuthMethods => Set<UserAuthMethod>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ExpertVerificationRequest> ExpertVerificationRequests => Set<ExpertVerificationRequest>();

    // Geo
    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();

    // Catalog
    public DbSet<VenueCategory> VenueCategories => Set<VenueCategory>();
    public DbSet<Cuisine> Cuisines => Set<Cuisine>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<DishRating> DishRatings => Set<DishRating>();

    // Venues
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<VenueCuisine> VenueCuisines => Set<VenueCuisine>();
    public DbSet<VenueFeature> VenueFeatures => Set<VenueFeature>();
    public DbSet<VenueHours> VenueHours => Set<VenueHours>();
    public DbSet<VenueMedia> VenueMedia => Set<VenueMedia>();

    // Menu
    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    // Reviews
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewMedia> ReviewMedia => Set<ReviewMedia>();
    public DbSet<ReviewTag> ReviewTags => Set<ReviewTag>();
    public DbSet<ReviewLike> ReviewLikes => Set<ReviewLike>();
    public DbSet<ReviewReply> ReviewReplies => Set<ReviewReply>();
    public DbSet<ReviewReport> ReviewReports => Set<ReviewReport>();

    // User actions
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Follow> Follows => Set<Follow>();

    // Gamification
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<UserBadge> UserBadges => Set<UserBadge>();
    public DbSet<GastroPassportEntry> GastroPassportEntries => Set<GastroPassportEntry>();

    // Media
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();

    // System
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ModerationQueue> ModerationQueue => Set<ModerationQueue>();
    public DbSet<Translation> Translations => Set<Translation>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<PushToken> PushTokens => Set<PushToken>();
    public DbSet<FilterPreset> FilterPresets => Set<FilterPreset>();

    // Cabinet
    public DbSet<Vacancy> Vacancies => Set<Vacancy>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<PromotionCampaign> PromotionCampaigns => Set<PromotionCampaign>();
    public DbSet<VenueStatsDaily> VenueStatsDaily => Set<VenueStatsDaily>();
    public DbSet<VenuePriceHistory> VenuePriceHistory => Set<VenuePriceHistory>();
    public DbSet<VenueStaff> VenueStaff => Set<VenueStaff>();

    // Bookings
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BanquetRequest> BanquetRequests => Set<BanquetRequest>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AvailabilityBlock> AvailabilityBlocks => Set<AvailabilityBlock>();

    // Content
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionItem> CollectionItems => Set<CollectionItem>();
    public DbSet<Banner> Banners => Set<Banner>();

    // Loyalty
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
    public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();
    public DbSet<GiftCertificate> GiftCertificates => Set<GiftCertificate>();

    // Social
    public DbSet<VotingRoom> VotingRooms => Set<VotingRoom>();
    public DbSet<VotingCandidate> VotingCandidates => Set<VotingCandidate>();
    public DbSet<Vote> Votes => Set<Vote>();

    // Analytics
    public DbSet<AnalyticsEvent> AnalyticsEvents => Set<AnalyticsEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.HasPostgresExtension("pg_trgm");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MazaDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
