using System.Text;
using AspNetCore.Identity.Mongo;
using Backend.Abstract;
using Backend.Entities;
using Backend.Repositories;
using Backend.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Mailjet.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using Swashbuckle.AspNetCore.SwaggerGen;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["Database:DefaultConnection"] ?? "mongodb://localhost:27017";
        var databaseName = configuration["Database:DatabaseName"];

        services.AddSingleton<IMongoClient>(provider =>
            new MongoClient(connectionString));

        services.AddScoped(provider =>
        {
            var client = provider.GetRequiredService<IMongoClient>();
            return client.GetDatabase(databaseName);
        });

        return services;
    }

    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["Database:DefaultConnection"] ?? "mongodb://localhost:27017";
        var databaseName = configuration["Database:DatabaseName"];

        services.AddIdentityMongoDbProvider<ApplicationUser, ApplicationRole>(
            identityOptions => { ConfigureIdentityOptions(identityOptions); },
            mongoIdentityOptions => { mongoIdentityOptions.ConnectionString = $"{connectionString}/{databaseName}"; });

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
                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidAudience = configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JWT:Secret"]!)),
                    ClockSkew = TimeSpan.FromMinutes(5) // Add some clock skew tolerance
                };
            });

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IPingRepository, PingRepository>();
        services.AddScoped<IPingService, PingService>();

        services.AddAutoMapper(typeof(Program).Assembly);

        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }

    public static IServiceCollection AddHttpServices(this IServiceCollection services)
    {
        services.AddCors(options =>
       {
           options.AddPolicy("AllowFrontend",
               policy =>
                policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
       });
        return services;
    }

    public static IServiceCollection AddValidationServices(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation()
               .AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }

    public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            ConfigureSwaggerOptions(options);
        });

        return services;
    }

    public static IServiceCollection AddMailjetServices(this IServiceCollection services, IConfiguration configuration)
    {
        var apiKey = configuration["Mailjet:ApiKey"];
        var secretKey = configuration["Mailjet:ApiSecret"];

        Console.WriteLine($"🔧 Registering Mailjet with API Key: {apiKey?.Substring(0, 8)}...");

        if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(secretKey))
        {
            throw new Exception("Mailjet API Key or Secret is missing from configuration");
        }

        // Register Mailjet client
        services.AddScoped<IMailjetClient>(provider =>
        {
            Console.WriteLine("🔧 Creating new MailjetClient instance...");
            return new MailjetClient(apiKey, secretKey);
        });

        services.AddScoped<IEmailService, EmailService>();

        return services;
    }

    private static void ConfigureIdentityOptions(IdentityOptions identityOptions)
    {
        identityOptions.Password.RequiredLength = 8;
        identityOptions.Password.RequireDigit = true;
        identityOptions.Password.RequireLowercase = true;
        identityOptions.Password.RequireUppercase = true;
        identityOptions.Password.RequireNonAlphanumeric = false;

        identityOptions.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        identityOptions.Lockout.MaxFailedAccessAttempts = 8;
        identityOptions.Lockout.AllowedForNewUsers = true;

        identityOptions.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        identityOptions.User.RequireUniqueEmail = true;

        identityOptions.SignIn.RequireConfirmedEmail = false;
    }

    private static void ConfigureSwaggerOptions(SwaggerGenOptions options)
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Secret Agent API",
            Version = "v1",
            Description = "MongoDB + Identity API for secret agents"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter 'Bearer' [space] and then your JWT token"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    }


    /// <summary>
    /// Initialize database indexes and any startup data operations
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        try
        {
            Console.WriteLine("🚀 Initializing Secret Agent Database...");

            using var scope = services.CreateScope();
            var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();

            await InitializeIndexesAsync(database);

            Console.WriteLine("✅ Database initialization completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Database initialization failed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    /// <summary>
    /// Create all indexes for collections
    /// </summary>
    private static async Task InitializeIndexesAsync(IMongoDatabase database)
    {
        try
        {
            // Create PingService and initialize its indexes
            var pingService = new PingRepository(database);
            await pingService.CreateIndexesAsync();

            Console.WriteLine("✅ Database indexes initialized successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Index creation Failed for Ping collection. Error: {ex.Message}");
            throw;
        }
    }
}