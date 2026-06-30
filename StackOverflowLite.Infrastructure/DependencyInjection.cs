using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using StackOverflowLite.Application.Interfaces;
using StackOverflowLite.Infrastructure.Authentication;
using StackOverflowLite.Infrastructure.Services;

namespace StackOverflowLite.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Redis Setup for standard IDistributedCache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("RedisConnection") ?? "localhost:6379";
            options.InstanceName = "StackOverflowLite_";
        });
        
        // Redis Setup for direct ConnectionMultiplexer (used for INCR)
        services.AddSingleton<IConnectionMultiplexer>(sp => 
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection") ?? "localhost:6379"));
        
        // Register View Tracker
        services.AddSingleton<IQuestionViewTracker, RedisQuestionViewTracker>();
        
        // Register JWT Provider
        services.AddScoped<IJwtProvider, JwtProvider>();
        
        // Authentication Configuration
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secret = jwtSettings["Secret"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong12345!";
        
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"] ?? "StackOverflowLite",
                ValidAudience = jwtSettings["Audience"] ?? "StackOverflowLiteUsers",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
            };
        });

        return services;
    }
}
