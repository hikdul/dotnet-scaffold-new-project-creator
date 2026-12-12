// #if IDENTITY
using System.Text;
// #endif
using __P__.API.Middlewares;
// #if IDENTITY
using __P__.API.Security;
// #else
using __P__.API.Services;
// #endif
using __P__.Application;
// #if !IDENTITY
using __P__.Application.Contracts.Identity;
// #endif
// #if IDENTITY
using __P__.Identity;
// #endif
using __P__.Persistence;
// #if IDENTITY
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
// #endif
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// #if IDENTITY
// Every endpoint requires an authenticated user unless it says [AllowAnonymous].
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});
// #else
// No authentication yet (scaffolded without --identity).
builder.Services.AddControllers();
// #endif

// Swagger / OpenAPI (Development only, see below)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "__P__ API", Version = "v1" });
// #if IDENTITY

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        }
    );
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
    });
    options.OperationFilter<SwaggerAuthOperationFilter>();
// #endif
});
// #if IDENTITY

builder
    .Services.AddAuthentication(options =>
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
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? string.Empty)),
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                return ApiAuthResponses.WriteUnauthorized(context.HttpContext);
            },
            OnForbidden = context => ApiAuthResponses.WriteForbidden(context.HttpContext),
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
// #endif

builder.Services.AddHealthChecks();

// Layers. Connection strings: appsettings / user-secrets ("ConnectionStrings:<name>").
builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(builder.Configuration.GetConnectionString("__P__DB") ?? string.Empty);
// #if IDENTITY
builder.Services.AddIdentityServices(builder.Configuration.GetConnectionString("__P__IdentityDB") ?? string.Empty);
// #else
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserService, HttpUserService>();
// #endif

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "__P__ API V1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseExceptionHandlerMiddleware();

// #if IDENTITY
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();
// #else
app.MapHealthChecks("/health");
// #endif
app.MapControllers();

app.Run();
