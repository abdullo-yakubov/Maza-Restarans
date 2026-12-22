using Maza.Application.Admin;
using Maza.Application.Analytics;
using Maza.Application.Assistant;
using Maza.Application.Assistant.Chat;
using Maza.Application.Auth;
using Maza.Application.Bookings;
using Maza.Application.Collections;
using Maza.Application.Common;
using Maza.Application.DishRatings;
using Maza.Application.Favorites;
using Maza.Application.Feed;
using Maza.Application.Gamification;
using Maza.Application.Follows;
using Maza.Application.Geo;
using Maza.Application.GiftCertificates;
using Maza.Application.Loyalty;
using Maza.Application.Manage;
using Maza.Application.Media;
using Maza.Application.Notifications;
using Maza.Application.Payments;
using Maza.Application.Reviews;
using Maza.Application.Users;
using Maza.Application.Venues;
using Maza.Application.Visits;
using Maza.Application.Voting;
using Maza.Infrastructure.Admin;
using Maza.Infrastructure.Analytics;
using Maza.Infrastructure.Assistant;
using Maza.Infrastructure.Auth;
using Maza.Infrastructure.Bookings;
using Maza.Infrastructure.Collections;
using Maza.Infrastructure.Common;
using Maza.Infrastructure.DishRatings;
using Maza.Infrastructure.Events;
using Maza.Infrastructure.Favorites;
using Maza.Infrastructure.Feed;
using Maza.Infrastructure.Gamification;
using Maza.Infrastructure.Follows;
using Maza.Infrastructure.Geo;
using Maza.Infrastructure.GiftCertificates;
using Maza.Infrastructure.Loyalty;
using Maza.Infrastructure.Manage;
using Maza.Infrastructure.Media;
using Maza.Infrastructure.Notifications;
using Maza.Infrastructure.Options;
using Maza.Infrastructure.Payments;
using Maza.Infrastructure.Persistence;
using Maza.Infrastructure.Reviews;
using Maza.Infrastructure.Sms;
using Maza.Infrastructure.Users;
using Maza.Infrastructure.Venues;
using Maza.Infrastructure.Visits;
using Maza.Infrastructure.Voting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Maza.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        services.AddDbContext<MazaDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite())
                .UseSnakeCaseNamingConvention());

        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisConnectionString));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<LocalFileStorageOptions>(configuration.GetSection(LocalFileStorageOptions.SectionName));
        services.Configure<GoogleOAuthOptions>(configuration.GetSection(GoogleOAuthOptions.SectionName));
        services.Configure<AppleOAuthOptions>(configuration.GetSection(AppleOAuthOptions.SectionName));
        services.Configure<TelegramOptions>(configuration.GetSection(TelegramOptions.SectionName));
        services.Configure<SmsOptions>(configuration.GetSection(SmsOptions.SectionName));
        services.Configure<LoyaltyOptions>(configuration.GetSection(LoyaltyOptions.SectionName));
        services.Configure<AlifMobiOptions>(configuration.GetSection(AlifMobiOptions.SectionName));
        services.Configure<KortiMilliOptions>(configuration.GetSection(KortiMilliOptions.SectionName));

        services.AddScoped<ILlmNluService, OpenAiNluService>();
        services.AddScoped<IIntentClassifier, IntentClassifier>();
        services.AddScoped<IAiChatService, OpenAiChatService>();
        services.AddHttpClient(HttpSmsSender.HttpClientName);
        services.AddScoped<ISmsSender, HttpSmsSender>();
        services.AddScoped<IOtpStore, RedisOtpStore>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IOAuthProvider, GoogleOAuthProvider>();
        services.AddScoped<IOAuthProvider, AppleOAuthProvider>();
        services.AddScoped<IOAuthProvider, TelegramOAuthProvider>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IVenueQueryRepository, VenueQueryRepository>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IVisitRepository, VisitRepository>();
        services.AddScoped<IDishRatingRepository, DishRatingRepository>();
        services.AddScoped<IGamificationRepository, GamificationRepository>();
        services.AddScoped<IFeedRepository, FeedRepository>();
        services.AddScoped<FeedService>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IFilterPresetRepository, FilterPresetRepository>();

        services.AddSingleton<ChannelRatingRecalcQueue>();
        services.AddSingleton<IRatingRecalcQueue>(sp => sp.GetRequiredService<ChannelRatingRecalcQueue>());
        services.AddHostedService<RatingRecalcBackgroundService>();

        services.AddScoped<IManageRepository, ManageRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();

        services.AddScoped<IPaymentProvider, FakePaymentProvider>();
        services.AddScoped<IPaymentProvider, AlifMobiPaymentProvider>();
        services.AddScoped<IPaymentProvider, KortiMilliPaymentProvider>();
        services.AddScoped<IPaymentProviderResolver, PaymentProviderResolver>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBanquetRepository, BanquetRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddHostedService<BookingReminderBackgroundService>();

        services.AddScoped<ICollectionsRepository, CollectionsRepository>();
        services.AddScoped<IGeoDictionaryRepository, GeoDictionaryRepository>();
        services.AddScoped<ILoyaltyRepository, LoyaltyRepository>();
        services.AddScoped<IFollowsRepository, FollowsRepository>();
        services.AddScoped<IGiftCertificateRepository, GiftCertificateRepository>();
        services.AddScoped<IVotingRepository, VotingRepository>();

        services.AddSingleton<BufferedEventTracker>();
        services.AddSingleton<IEventTracker>(sp => sp.GetRequiredService<BufferedEventTracker>());
        services.AddHostedService<EventFlushBackgroundService>();

        services.AddSingleton<QueuedAnalyticsTracker>();
        services.AddSingleton<IAnalyticsTracker>(sp => sp.GetRequiredService<QueuedAnalyticsTracker>());
        services.AddHostedService<AnalyticsFlushBackgroundService>();
        services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();

        services.AddHostedService<VenuePriceHistoryBackgroundService>();

        return services;
    }
}
