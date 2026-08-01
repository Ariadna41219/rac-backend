using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RAC.API.Hubs;
using RAC.Application.Interfaces;
using RAC.Application.Services;
using RAC.Infrastructure.Data;
using RAC.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos ──────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── JWT ────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key no configurada en appsettings.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer          = true,
            ValidIssuer             = builder.Configuration["Jwt:Issuer"],
            ValidateAudience        = true,
            ValidAudience           = builder.Configuration["Jwt:Audience"],
            ValidateLifetime        = true,
            ClockSkew               = TimeSpan.Zero
        };

        // Soporte JWT en querystring para SignalR
        opt.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ── SignalR ────────────────────────────────────────────────
builder.Services.AddSignalR();

// ── HttpClient factory (WhatsApp, MercadoPago) ─────────────
builder.Services.AddHttpClient();

// ── Servicios DI ───────────────────────────────────────────
builder.Services.AddScoped<IJwtService,          JwtService>();
builder.Services.AddScoped<IAuthService,         AuthService>();
builder.Services.AddScoped<IInquilinoService,    InquilinoService>();
builder.Services.AddScoped<IContratoService,     ContratoService>();
builder.Services.AddScoped<IAdminService,        AdminService>();
builder.Services.AddScoped<IForoService,         ForoService>();
builder.Services.AddScoped<IWhatsAppService,     WhatsAppService>();
builder.Services.AddScoped<IMercadoPagoService,  MercadoPagoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
// ── CORS ───────────────────────────────────────────────────
builder.Services.AddCors(opt => opt.AddPolicy("RACPolicy", policy =>
    policy
        .WithOrigins(
    "http://localhost:5173",
    "https://rac.com.ar",
    "https://rac-frontend-rac5.vercel.app"
)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));        // Requerido por SignalR

// ── Swagger ────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "RAC API",
        Version     = "v1",
        Description = "Registro de Antecedentes de Conducta — API para inmobiliarias"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "Bearer",
        BearerFormat = "JWT",
        In          = ParameterLocation.Header,
        Description = "Ingresá: Bearer {tu_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {{
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id   = "Bearer"
            }
        },
        Array.Empty<string>()
    }});
});

builder.Services.AddControllers();

// ══════════════════════════════════════════════════════════
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RAC API v1"));

app.UseCors("RACPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatZonaHub>("/hubs/chat-zona");
app.MapHub<ChatPrivadoHub>("/hubs/chat-privado");

// ── Auto EnsureCreated en desarrollo ──────────────────────
// En producción usar: dotnet ef database update
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
