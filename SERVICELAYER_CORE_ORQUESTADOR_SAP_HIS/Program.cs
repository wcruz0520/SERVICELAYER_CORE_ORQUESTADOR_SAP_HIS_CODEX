using Application.Abstractions;
using Application.Configuration;
//using Application.DTO;
using Application.Interfaces;
using Application.Interfaces.API;
using Application.Interfaces.HANA;
//using Application.Services;
//using Application.UseCases.API;
using Domain.Configuration;
//using Domain.Drivin;
using Infrastructure;
using Infrastructure.API;
using Infrastructure.DataProtection;
using Infrastructure.HANA;
using Infrastructure.Helper;
using Infrastructure.Logging;
using Infrastructure.Services;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Polly;
using Polly.Extensions.Http;
using SERVICELAYERCORE_ORQUESTADORSAPDRIVIN.Controllers;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Configurar para ejecutar como servicio de Windows
builder.Host.UseWindowsService();
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
});

// Obtener la ruta de las keys desde configuración o usar ruta relativa al ejecutable
var keysPath = builder.Configuration["DataProtection:KeysDirectory"];

if (string.IsNullOrWhiteSpace(keysPath))
{
    // Si no está configurado, usar ruta relativa al directorio del ejecutable
    keysPath = Path.Combine(AppContext.BaseDirectory, "Key");
}
else if (!Path.IsPathRooted(keysPath))
{
    // Si es una ruta relativa, combinarla con el directorio del ejecutable
    keysPath = Path.Combine(AppContext.BaseDirectory, keysPath);
}

var keysDirectory = new DirectoryInfo(keysPath);
if (!keysDirectory.Exists)
{
    keysDirectory.Create();
}

builder.Services.AddDataProtection()
    .SetApplicationName("SapWorker")
    .PersistKeysToFileSystem(keysDirectory)
    .SetDefaultKeyLifetime(TimeSpan.FromDays(360) * 5);

// ==========================
// Secret Protector
// ==========================
builder.Services.AddSingleton<ISecretProtector, DataProtectionSecretProtector>();

// ==========================
// Build temporary service provider para desencriptar
// ==========================
var tempServiceProvider = builder.Services.BuildServiceProvider();
var secretProtector = tempServiceProvider.GetRequiredService<ISecretProtector>();

// Crear logger temporal para decriptación
var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
var tempLogger = loggerFactory.CreateLogger("Program");

// ==========================
// Helper para desencriptar valores
// ==========================
static string DecryptIfNeeded(string? value, ISecretProtector protector, ILogger logger, string keyName)
{
    if (string.IsNullOrWhiteSpace(value))
        return string.Empty;

    if (!value.StartsWith("enc:", StringComparison.OrdinalIgnoreCase))
        return value;

    try
    {
        return protector.Decrypt(value);
    }
    catch (CryptographicException ex)
    {
        logger.LogWarning(ex, "Error al desencriptar valor para {KeyName}. Se usará valor vacío.", keyName);
        return string.Empty;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error inesperado al desencriptar valor para {KeyName}. Se usará valor vacío.", keyName);
        return string.Empty;
    }
}

// Helper para valores nullable (como password de HANA)
static string? DecryptIfNeededNullable(string? value, ISecretProtector protector, ILogger logger, string keyName)
{
    if (string.IsNullOrWhiteSpace(value))
        return null;

    if (!value.StartsWith("enc:", StringComparison.OrdinalIgnoreCase))
        return value;

    try
    {
        return protector.Decrypt(value);
    }
    catch (CryptographicException ex)
    {
        logger.LogWarning(ex, "Error al desencriptar valor para {KeyName}. Se usará null.", keyName);
        return null;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error inesperado al desencriptar valor para {KeyName}. Se usará null.", keyName);
        return null;
    }
}


// ==========================
// Desencriptar valores en Program.cs (buena práctica)
// ==========================
var secretsSection = builder.Configuration.GetSection("ExternalServices:OptionSecretsSL:Drivin");
var decryptedSecrets = new OptionSecretsSL
{
    ApiBaseURL = DecryptIfNeeded(secretsSection["ApiBaseURL"], secretProtector, tempLogger, "ApiBaseURL"),
    EndPointCreateOrder = DecryptIfNeeded(secretsSection["EndPointCreateOrder"], secretProtector, tempLogger, "EndPointCreateOrder"),
    //SchemaToken = DecryptIfNeeded(secretsSection["SchemaToken"], secretProtector, tempLogger, "SchemaToken"),
    ApiKey = DecryptIfNeeded(secretsSection["ApiKey"], secretProtector, tempLogger, "ApiKey")
   
};

// Configurar OptionSecretsSL con valores ya desencriptados
builder.Services.Configure<OptionSecretsSL>(options =>
{
    options.ApiBaseURL = decryptedSecrets.ApiBaseURL;
    options.EndPointCreateOrder = decryptedSecrets.EndPointCreateOrder;
    //options.SchemaToken = decryptedSecrets.SchemaToken;
    options.ApiKey = decryptedSecrets.ApiKey;
});

// Desencriptar configuración HANA si es necesario
var hanaSection = builder.Configuration.GetSection("OdbcSettings:HANA");
var decryptedHanaServer = DecryptIfNeededNullable(hanaSection["Server"], secretProtector, tempLogger, "Server");
var decryptedHanaDatabase = DecryptIfNeededNullable(hanaSection["Database"], secretProtector, tempLogger, "Database");
var decryptedHanaUserId = DecryptIfNeededNullable(hanaSection["UserId"], secretProtector, tempLogger, "UserId");
var decryptedHanaPassword = DecryptIfNeededNullable(hanaSection["Password"], secretProtector, tempLogger, "HanaPassword");


// ==========================
// JWT Configuration
// ==========================
var jwtSection = builder.Configuration.GetSection("JwtSettings");
var decryptedJwtSecret = DecryptIfNeeded(
    jwtSection["SecretKey"], 
    secretProtector, 
    tempLogger, 
    "JwtSecretKey");

var jwtSettings = new JwtSettings
{
    SecretKey = decryptedJwtSecret,
    Issuer = jwtSection["Issuer"] ?? "",
    Audience = jwtSection["Audience"] ?? "",
    ExpirationJWT = jwtSection.GetValue<int>("ExpirationJWT", 0)
};

// Desencriptar credenciales del worker
var workerAuthSection = builder.Configuration.GetSection("WorkerAuth");
var decryptedWorkerAuth = new WorkerAuth
{
    ClientId = DecryptIfNeeded(
        workerAuthSection["ClientId"], 
        secretProtector, 
        tempLogger, 
        "WorkerClientId"),
    ClientSecret = DecryptIfNeeded(
        workerAuthSection["ClientSecret"], 
        secretProtector, 
        tempLogger, 
        "WorkerClientSecret")
};

// Liberar el service provider temporal
(tempServiceProvider as IDisposable)?.Dispose();
loggerFactory.Dispose();

// ==========================
// Configuración desde appsettings.json
// ==========================
// Configurar RetentionDaysConfig y FileLoggerConfig directamente desde la raíz
builder.Services.Configure<RetentionDaysConfig>(
    builder.Configuration.GetSection("RetentionDaysConfig"));
builder.Services.Configure<FileLoggerConfig>(
    builder.Configuration.GetSection("FileLoggerConfig"));

// Combinar todas las configuraciones en WorkerSettings
builder.Services.Configure<WorkerSettings>(settings =>
{
    // Leer configuraciones individuales
    var retentionConfig = builder.Configuration.GetSection("RetentionDaysConfig").Get<RetentionDaysConfig>();
    var fileLoggerConfig = builder.Configuration.GetSection("FileLoggerConfig").Get<FileLoggerConfig>();
    
    settings.RetentionDaysConfig = retentionConfig ?? new RetentionDaysConfig { RetentionDays = 7 };
    settings.FileLoggerConfig = fileLoggerConfig ?? new FileLoggerConfig { LogLevel = "Information" };
    
    // Mantener otras configuraciones si existen
    var appWorkerSettings = builder.Configuration.GetSection("AppWorkerSettings").Get<WorkerSettings>();
    if (appWorkerSettings != null)
    {
        settings.Worker = appWorkerSettings.Worker;
        settings.DocumentStockTransfer = appWorkerSettings.DocumentStockTransfer;
        settings.DocumentDeliveryNotes = appWorkerSettings.DocumentDeliveryNotes;
    }
});

// ==========================
// Configurar File Logger
// ==========================
var projectName = Assembly.GetExecutingAssembly().GetName().Name;
var logDirectory = Path.Combine(AppContext.BaseDirectory, "LOGS" + "_" + projectName);
builder.Services.AddSingleton<ILoggerProvider>(serviceProvider =>
{
    var workerSettings = serviceProvider.GetRequiredService<IOptions<WorkerSettings>>();
    return new FileLoggerProvider(logDirectory, workerSettings);
});

// Configurar OdbcSettings con valores desencriptados
builder.Services.Configure<OdbcSettings>(options =>
{
    var hanaSection = builder.Configuration.GetSection("OdbcSettings:HANA");

    if (options.HANA == null)
        options.HANA = new HanaOdbcConfig();

    options.HANA.Driver = hanaSection["Driver"];
    options.HANA.Server = decryptedHanaServer;
    options.HANA.Database = decryptedHanaDatabase;
    options.HANA.UserId = decryptedHanaUserId;
    options.HANA.Password = decryptedHanaPassword; // Usar valor desencriptado
    options.HANA.CommandTimeout = hanaSection.GetValue<int>("CommandTimeout", 30);
   
});

// Configurar JWT Settings
builder.Services.Configure<JwtSettings>(options =>
{
    options.SecretKey = jwtSettings.SecretKey;
    options.Issuer = jwtSettings.Issuer;
    options.Audience = jwtSettings.Audience;
    options.ExpirationJWT = jwtSettings.ExpirationJWT;
});

// Configurar Worker Auth
builder.Services.Configure<WorkerAuth>(options =>
{
    options.ClientId = decryptedWorkerAuth.ClientId;
    options.ClientSecret = decryptedWorkerAuth.ClientSecret;
});

// Configurar autenticación JWT
builder.Services.AddAuthentication(options =>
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
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.Zero // Sin margen de tiempo para expiración
    };
});

// Registrar servicio de generación de tokens
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

// ==========================
// UseCases
// ==========================
//builder.Services.AddScoped<ProcessDocumentsSapUseCase>();
//builder.Services.AddScoped<OrdersController>();
//builder.Services.AddScoped<ProcessWebHookDrivinUseCase>();
//builder.Services.AddScoped<ExternalApiController>();

// ==========================
// Método para configurar retry policy con Polly
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                var statusCode = outcome.Result?.StatusCode ?? HttpStatusCode.InternalServerError;
                var exception = outcome.Exception;
                
                // Usar Console para logging ya que no tenemos acceso al logger aquí
                if (exception != null)
                {
                    Console.WriteLine(
                        $"Retry {retryCount} después de {timespan.TotalSeconds:F2}s. Excepción: {exception.GetType().Name} - {exception.Message}");
                }
                else
                {
                    Console.WriteLine(
                        $"Retry {retryCount} después de {timespan.TotalSeconds:F2}s. StatusCode: {statusCode}");
                }
            });
}

// Servicios de Infrastructure
// ==========================
builder.Services.AddSingleton<IHanaConnectionFactory, HanaConnectionFactory>();
builder.Services.AddScoped<IHanaRepository, HanaRepository>();
builder.Services.AddScoped<ExecuteStoredProcedureHanaAsync>();

// API Client con retry policy usando Polly
builder.Services.AddHttpClient<IApiClient, ApiClient>()
    .AddPolicyHandler(GetRetryPolicy());

// ==========================
// Mapster Configuration
// ==========================
var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
MapsterConfig.ConfigureMappings();
builder.Services.AddSingleton(typeAdapterConfig);
builder.Services.AddScoped<IMapper, ServiceMapper>();

// ==========================
// Command Handlers
// ==========================
//builder.Services.AddScoped<
//    ICommandHandler<Application.Commands.GetPendingDocumentsCommand, CreateOrderDrivin>,
//    Application.Handlers.GetPendingDocumentsCommandHandler>();

//builder.Services.AddScoped<
//    ICommandHandler<Application.Commands.SendDocumentsToApiCommand, DrivinApiResponse>,
//    Application.Handlers.SendStockDocumentsToApiCommandHandler>();

//builder.Services.AddScoped<
//    ICommandHandler<Application.Commands.InsertWebHookCommand, bool>,
//    Application.Handlers.InsertWebHookCommandHandler>();



// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (builder.Environment.IsDevelopment())
{
    builder.Logging.SetMinimumLevel(LogLevel.Debug);

}
else
{
    builder.Logging.SetMinimumLevel(LogLevel.Information);
}

var app = builder.Build();

var assembly = Assembly.GetExecutingAssembly();
var assemblyName = assembly.GetName().Name;
var assemblyVersion = assembly.GetName().Version?.ToString() ?? "0.0.0";
app.Logger.LogInformation(
    "Aplicación iniciada | {Service} | Versión: {Version} | Ambiente: {Environment}",
    assemblyName,
    assemblyVersion,
    app.Environment.EnvironmentName
);

app.Logger.LogInformation(
    $"Ambiente activo: { app.Environment.EnvironmentName}");
// Configure the HTTP request pipeline.
var swaggerEnabled = app.Environment.IsDevelopment()
    || app.Configuration.GetValue<bool>("Swagger:Enabled");
if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (app.Environment.IsDevelopment())
{
    //app.UseHttpsRedirection();

}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
    
}

app.UseAuthentication(); // Agregar ANTES de UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
