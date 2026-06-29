using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ParkingManagement.Auth;
using ParkingManagement.Data;
using ParkingManagement.Json;
using ParkingManagement.Middleware;
using ParkingManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC controllers. The friendly enum converter (de)serializes enums as their
// string names AND, on an invalid name, returns a clear message listing the
// allowed values instead of System.Text.Json's cryptic default.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new FriendlyEnumConverterFactory()));

// Swagger / OpenAPI — generates the interactive API explorer at /swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Adds the "Authorize" button so you can paste a JWT and call protected endpoints.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste ONLY your JWT token here (Swagger adds the 'Bearer ' prefix)."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// EF Core + MySQL (Pomelo). The fixed server version means migrations can be
// scaffolded without a live DB connection — change it to match your MySQL.
builder.Services.AddDbContext<ParkingDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))));

// Register the three fee strategies under the SAME interface. DI will hand
// all of them to the resolver as an IEnumerable<IFeeCalculator>.
builder.Services.AddScoped<IFeeCalculator, HourlyFeeCalculator>();
builder.Services.AddScoped<IFeeCalculator, DailyFeeCalculator>();
builder.Services.AddScoped<IFeeCalculator, FlatFeeCalculator>();


builder.Services.AddScoped<IFeeCalculatorResolver, FeeCalculatorResolver>();
builder.Services.AddScoped<IParkingService, ParkingService>();

// ---------- JWT authentication ----------
// Bind the "JwtSettings" config section so IOptions<JwtSettings> works.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // These rules define what makes an incoming token valid. They must line
        // up with how the token was created in JwtTokenGenerator.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,            // reject expired tokens
            ValidateIssuerSigningKey = true,    // reject tampered/wrong-key tokens
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Serve Swagger UI at /swagger. Enabled unconditionally here because the app
// runs in the Production environment by default (no ASPNETCORE_ENVIRONMENT set).
app.UseSwagger();
app.UseSwaggerUI();

// Order matters. The exception handler is registered FIRST so it sits
// outermost and can catch anything thrown further down the pipeline.
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// Authentication (who are you?) must run before Authorization (are you allowed?),
// and both before the endpoints they protect.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
