using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Enums;
using BancoFamiliar.Commons.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text.Json;
using BancoFamiliar.Commons.Helpers.Errors;
using BancoFamiliar.Commons.Helpers.Http;
using BancoFamiliar.Core.Dependencies;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON snake_case
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        o.JsonSerializerOptions.DictionaryKeyPolicy  = JsonNamingPolicy.SnakeCaseLower;
    });

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bank Ito API",
        Version = "v1",
        Description = "Endpoints del backend BancoFamiliar"
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token como: Bearer {tu_token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// DbContext (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("Pg");
    options.UseNpgsql(cs, npgsql =>
    {
        npgsql.MapEnum<Role>("role_enum");
        npgsql.MapEnum<ContributionType>("contribution_type_enum");
        npgsql.MapEnum<NInstallments>("n_installments_enum");
        npgsql.MapEnum<LoanRequestStatus>("loan_request_status_enum");
        npgsql.MapEnum<PaymentMethod>("payment_method_enum");
        npgsql.MapEnum<LoanPaymentStatus>("loan_payment_status_enum");
        npgsql.MapEnum<NotificationStatus>("notification_status_enum");
    });
});

// AutoMapper (perfiles del proyecto Core)
builder.Services.AddAutoMapper(cfg => { }, typeof(BancoFamiliar.Core.Mapping.OnboardingServiceMapping).Assembly);

// PasswordHasher
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// CORS dev
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("dev", p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

// DI de la capa Core
builder.Services.AddCoreServices();

var app = builder.Build();

// --- Manejo global de excepciones (ProblemDetails uniforme) ---
app.UseExceptionHandler(handler =>
{
    handler.Run(async ctx =>
    {
        var feat = ctx.Features.Get<IExceptionHandlerPathFeature>();
        var ex   = feat?.Error;

        ApiError apiErr = ex switch
        {
            // Excepción de dominio (recomendada)
            AppException a => new ApiError
            {
                Status  = a.Status,
                Code    = a.Code,
                Message = a.Message,
                Errors  = a.Extra
            },

            // Mapear excepciones “legacy” por tipo/mensaje si aún existen
            InvalidOperationException ioe => ioe.Message switch
            {
                "email_already_exists"   => ApiErrorFactory.Conflict("El email ya está registrado."),
                "family_group_not_found" => ApiErrorFactory.NotFound("El grupo familiar no existe."),
                "family_group_full"      => ApiErrorFactory.Conflict("El grupo familiar ya alcanzó el máximo de miembros."),
                _                        => ApiErrorFactory.Conflict(ioe.Message)
            },

            KeyNotFoundException        => ApiErrorFactory.NotFound("Recurso no encontrado."),
            UnauthorizedAccessException => ApiErrorFactory.Unauthorized("No autorizado."),
            _                           => ApiErrorFactory.ServerError("Error inesperado.")
        };

        ctx.Response.StatusCode = apiErr.Status;
        await HelperErrorResponse.FromError(ctx, apiErr).ExecuteAsync(ctx);
    });
});

// Swagger solo en Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "BancoFamiliar API v1");
        c.RoutePrefix = "docs";
    });
    app.UseCors("dev");
}

// app.UseHttpsRedirection(); // habilitalo en prod si corresponde

app.MapControllers();
app.Run();


record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
