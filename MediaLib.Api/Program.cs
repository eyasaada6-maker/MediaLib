
using System.Text;
using System.Threading.RateLimiting;
using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Api.Services;
using MediaLib.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// RATE LIMITING
// =====================================

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",

            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// =====================================
// CORS
// =====================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7068")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// =====================================
// DATABASE
// =====================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// =====================================
// IDENTITY
// =====================================

builder.Services
    .AddIdentity<Utilisateur, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// =====================================
// JWT AUTHENTICATION
// =====================================

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var jwtSettings =
            builder.Configuration.GetSection("Jwt");

        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException(
                "JWT SecretKey is missing.");

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

// =====================================
// AUTHORIZATION POLICIES
// =====================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PeutGererCatalogue", policy =>
        policy.RequireRole("Bibliothecaire", "Admin"));

    options.AddPolicy("PeutEmprunter", policy =>
        policy.RequireRole("Membre"));

    options.AddPolicy("EstAdmin", policy =>
        policy.RequireRole("Admin"));
});

// =====================================
// SERVICES
// =====================================

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmpruntService, EmpruntService>();
builder.Services.AddScoped<ILivreService, LivreService>();
builder.Services.AddScoped<IAuteurService, AuteurService>();
builder.Services.AddScoped<ICategorieService, CategorieService>();

// =====================================
// CONTROLLERS AND OPENAPI
// =====================================

// =====================================
// CONTROLLERS AND OPENAPI
// =====================================

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new Microsoft.OpenApi.OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, Microsoft.OpenApi.IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new Microsoft.OpenApi.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Entrer votre token JWT."
            };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var endpoint = context.Description.ActionDescriptor.EndpointMetadata;

        var requiresAuthorization =
            endpoint.OfType<Microsoft.AspNetCore.Authorization.IAuthorizeData>().Any()
            && !endpoint.OfType<Microsoft.AspNetCore.Authorization.IAllowAnonymous>().Any();

        if (requiresAuthorization)
        {
            operation.Security ??= new List<Microsoft.OpenApi.OpenApiSecurityRequirement>();

            operation.Security.Add(
                new Microsoft.OpenApi.OpenApiSecurityRequirement
                {
                    [
                        new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                            "Bearer",
                            context.Document)
                    ] = new List<string>()
                });
        }

        return Task.CompletedTask;
    });
});


// =====================================
// BUILD APPLICATION
// =====================================

var app = builder.Build();

// =====================================
// MIDDLEWARES
// =====================================

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("BlazorPolicy");

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

// =====================================
// OPENAPI
// =====================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// =====================================
// MAP CONTROLLERS
// =====================================

app.MapControllers();

// =====================================
// SEED ROLES
// =====================================

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedRolesAsync(
        scope.ServiceProvider);
}

app.Run();
