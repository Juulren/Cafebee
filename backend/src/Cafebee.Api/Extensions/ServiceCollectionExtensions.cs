using System.Text.Json.Serialization;
using Cafebee.Api.Localization;
using Cafebee.Api.Validation;
using Microsoft.AspNetCore.Mvc;
using Cafebee.Api.Middleware;
using Cafebee.Api.Models;
using Cafebee.Api.Options;
using Cafebee.Api.Repositories;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Extensions;

/// <summary>
/// Composition root: the only place that knows which concrete class implements each interface
/// (Dependency Inversion). Controllers and services only ever see the interfaces.
/// </summary>
public static class ServiceCollectionExtensions
{
    public const string FrontendCorsPolicy = "Frontend";

    public static IServiceCollection AddCafebeeRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IMenuItemRepository, MenuItemRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    public static IServiceCollection AddCafebeeServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CafeOptions>(configuration.GetSection(CafeOptions.SectionName));
        services.Configure<AdminOptions>(configuration.GetSection(AdminOptions.SectionName));
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ICafeClock, CafeClock>();
        services.AddSingleton<IStockNotifier, StockNotifier>();

        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMenuItemService, MenuItemService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReservationPolicy, ReservationPolicy>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IContactMessageService, ContactMessageService>();
        services.AddScoped<IStatsService, StatsService>();
        return services;
    }

    public static IServiceCollection AddCafebeeWeb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRouting(options => options.LowercaseUrls = true);
        services.AddControllers(options =>
            {
                // Validation messages in the request's language (Validation/BuiltInMessages.cs)
                options.ModelMetadataDetailsProviders.Add(new TranslatedValidationMetadataProvider());
                BuiltInMessages.Configure(options.ModelBindingMessageProvider);
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                // Broken JSON gets "Enter a valid value." instead of the parser's English text and internal type names.
                options.AllowInputFormatterExceptionMessages = false;
            });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            var buildResponse = options.InvalidModelStateResponseFactory;
            options.InvalidModelStateResponseFactory = context =>
            {
                BuiltInMessages.TidyUnreadableBody(context);
                return buildResponse(context);
            };
        });

        // Error titles ("One or more validation errors occurred.") in the request's language too.
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            if (context.ProblemDetails.Title is { } title) context.ProblemDetails.Title = Messages.Get(title);
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi();

        // Lets the frontend run on another port (e.g. VS Code Live Server) during development.
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy =>
            policy.WithOrigins(origins)
                  .AllowAnyMethod()
                  .WithHeaders("Content-Type", "Accept-Language", AdminOptions.HeaderName)));

        return services;
    }
}
