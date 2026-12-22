using FluentValidation;
using Maza.Application.Admin;
using Maza.Application.Analytics;
using Maza.Application.Assistant;
using Maza.Application.Auth;
using Maza.Application.Bookings;
using Maza.Application.Loyalty;
using Maza.Application.Manage;
using Maza.Application.Media;
using Maza.Application.Reviews;
using Maza.Application.Users;
using Maza.Application.Venues;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Maza.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));
        services.Configure<ReviewOptions>(configuration.GetSection(ReviewOptions.SectionName));
        services.Configure<BookingOptions>(configuration.GetSection(BookingOptions.SectionName));
        services.Configure<LoyaltyOptions>(configuration.GetSection(LoyaltyOptions.SectionName));
        services.AddScoped<AuthService>();
        services.AddScoped<UserProfileService>();
        services.AddScoped<VenuesQueryService>();
        services.AddScoped<MediaService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<ManageService>();
        services.AddScoped<AdminService>();
        services.AddScoped<BookingService>();
        services.AddScoped<BanquetService>();
        services.AddScoped<OrderService>();
        services.AddScoped<LoyaltyService>();
        services.AddScoped<AssistantService>();
        services.AddScoped<AiGatewayService>();
        services.AddScoped<AnalyticsService>();
        return services;
    }
}
