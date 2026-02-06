using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using PIPECAD.Application;
using PIPECAD.Infrastructure;
using PIPECAD.API.Middleware;
using PIPECAD.API.Auth;

var builder = WebApplication.CreateBuilder(args);

//  if we should use Development Auth (bypass Azure AD)
var useDevAuth = builder.Configuration.GetValue<bool>("UseDevAuth");

if (useDevAuth)
{
    Console.WriteLine("========================================");
    Console.WriteLine("  DEVELOPMENT MODE - Azure AD Bypassed");
    Console.WriteLine("  Use header: X-Dev-User-Email");
    Console.WriteLine("========================================");
    
    // Add Development Authentication (header-based)
    builder.Services.AddAuthentication(DevAuthHandler.SchemeName)
        .AddDevAuth();
}
else
{
    // Add Azure AD Authentication
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
}

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireClaim("Role", "ADMIN"));
    options.AddPolicy("HoDOrAdmin", policy => policy.RequireClaim("Role", "ADMIN", "HOD"));
    options.AddPolicy("ProjectLeadOrAbove", policy => policy.RequireClaim("Role", "ADMIN", "HOD", "PROJECT_LEAD"));
    options.AddPolicy("EngineerOrAbove", policy => policy.RequireClaim("Role", "ADMIN", "HOD", "PROJECT_LEAD", "ENGINEER"));
});

// Add Application Services
builder.Services.AddApplicationServices();

// Add Infrastructure Services
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add HttpContextAccessor for CurrentUserService
builder.Services.AddHttpContextAccessor();

// Add Controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PIPECAD API",
        Version = "v1",
        Description = useDevAuth 
            ? "PIPECAD API - DEVELOPMENT MODE (Use X-Dev-User-Email header)" 
            : "PIPECAD Engineering Platform API"
    });

    if (useDevAuth)
    {
        // Development mode: Use simple header authentication
        options.AddSecurityDefinition("DevAuth", new OpenApiSecurityScheme
        {
            Name = "X-Dev-User-Email",
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Description = "Enter dev user email (e.g., admin@pipecad.dev, hod@pipecad.dev, lead@pipecad.dev, engineer@pipecad.dev, designer@pipecad.dev)"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "DevAuth"
                    }
                },
                Array.Empty<string>()
            }
        });
    }
    else
    {
        // Production mode: Use Azure AD Bearer token
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your Azure AD access token"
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
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PIPECAD API v1");
        if (useDevAuth)
        {
            c.DocumentTitle = "PIPECAD API - DEV MODE";
        }
    });
}

// Add custom exception handling middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { 
    Status = "Healthy", 
    Timestamp = DateTime.UtcNow,
    Mode = useDevAuth ? "Development (No Azure AD)" : "Production (Azure AD)"
}))
   .WithName("HealthCheck")
   .WithTags("Health");

// Dev mode info endpoint
if (useDevAuth)
{
    app.MapGet("/dev-users", () => Results.Ok(new[] 
    {
        new { Email = "admin@pipecad.dev", Role = "ADMIN", Description = "Full access" },
        new { Email = "hod@pipecad.dev", Role = "HOD", Description = "Create projects, assign members" },
        new { Email = "lead@pipecad.dev", Role = "PROJECT_LEAD", Description = "Manage assigned projects" },
        new { Email = "engineer@pipecad.dev", Role = "ENGINEER", Description = "Upload files, view projects" },
        new { Email = "designer@pipecad.dev", Role = "DESIGNER", Description = "View only" }
    }))
       .WithName("DevUsers")
       .WithTags("Development")
       .AllowAnonymous();
}

app.Run();

// Make the Program class accessible for integration tests
public partial class Program { }
