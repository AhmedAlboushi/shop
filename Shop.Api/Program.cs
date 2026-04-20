using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Shop.Api.Middlewares;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Core.Interfaces.IServices;
using Shop.Core.Services;
using Shop.Infrastructure;
using Shop.Infrastructure.Data;
using Shop.Infrastructure.Repositories;
using System.Text;





var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IMerchantRepository, MerchantRepository>();
builder.Services.AddScoped<IMerchantService, MerchantService>();

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

builder.Services.AddScoped<IMerchantApplicationRepository, MerchantApplicationRepository>();
builder.Services.AddScoped<IMerchantApplicationService, MerchantApplicationService>();

builder.Services.AddScoped<ICompanyTypeRepository, CompanyTypeRepository>();
builder.Services.AddScoped<ICompanyTypeService, CompanyTypeService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddScoped<IPermissionService, PermissionService>();

builder.Services.AddMemoryCache();

builder.Services.AddControllers();


// Configures OpenAPI (Scalar) to support JWT Bearer tokens
// and automatically shows the auth prompt only on endpoints with [Authorize].
builder.Services.AddOpenApi(options =>
{
    // 1. Add the Security Scheme globally to the document components
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Name = "Authorization",
            Description = "Enter: Bearer {your JWT token}"
        };

        return Task.CompletedTask;
    });

    // 2. Add the Security Requirement ONLY to operations that need Authorization
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        // Get the metadata (attributes) for the current endpoint
        var endpointMetadata = context.Description.ActionDescriptor.EndpointMetadata;

        // Check if the endpoint has [Authorize] (or .RequireAuthorization())
        var requiresAuth = endpointMetadata.OfType<IAuthorizeData>().Any();

        // Check if the endpoint has [AllowAnonymous] (or .AllowAnonymous())
        var allowsAnonymous = endpointMetadata.OfType<IAllowAnonymous>().Any();

        // If it requires auth and isn't explicitly allowing anonymous access
        if (requiresAuth && !allowsAnonymous)
        {
            // Create a reference to the scheme defined in the DocumentTransformer
            var schemeReference = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            // Add the lock icon to this specific endpoint
            operation.Security.Add(new OpenApiSecurityRequirement
        {
            { schemeReference, new List<string>() }
        });

            // Extract role information from [Authorize(Roles = "...")]
            var roles = endpointMetadata
                .OfType<AuthorizeAttribute>()
                .Select(a => a.Roles)
                .Where(r => !string.IsNullOrEmpty(r));

            // If roles exist, display them in Scalar documentation
            if (roles.Any())
            {
                operation.Description += $"\n\n Roles: {string.Join(", ", roles)}";
            }
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddDbContext<ShopContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("StoreApiDb")));


builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                //Change allowed origins here
                "https://localhost:7217",
                "http://localhost:5215"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // TokenValidationParameters define how incoming JWTs will be validated.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Ensures the token was issued by a trusted issuer.
            ValidateIssuer = true,


            // Ensures the token is intended for this API (audience check).
            ValidateAudience = true,


            // Ensures the token has not expired.
            ValidateLifetime = true,


            // Ensures the token signature is valid and was signed by the API.
            ValidateIssuerSigningKey = true,


            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],


            ValidAudience = builder.Configuration["JwtSettings:Audience"],


            // The secret key used to validate the JWT signature.
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT_SECRET_KEY"]))

    
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}
app.UseMiddleware<ExceptionMiddleware>();


app.UseHttpsRedirection();

app.UseCors("CorsPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
