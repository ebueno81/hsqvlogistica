using HsqvLogistica.Components;
using HsqvLogistica.Controllers.Integraciones;
using HsqvLogistica.Data;
using HsqvLogistica.Integrations.Auth;
using HsqvLogistica.Integrations.Clients;
using HsqvLogistica.Integrations.Clients.Interfaces;
using HsqvLogistica.Integrations.GoogleDrive;
using HsqvLogistica.Mappers;
using HsqvLogistica.Repositories;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services;
using HsqvLogistica.Services.Interfaces;
using HsqvLogistica.States;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MudBlazor.Services;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<MarketingApiKeyFilter>();

builder.Services.AddScoped<
    IUsuarioIntegracionService,
    UsuarioIntegracionService>();

// ==========================================================
// 1. INTERFAZ: BLAZOR Y MUDBLAZOR
// ==========================================================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// CreateBuilder ya carga appsettings.json,
// appsettings.Development.json y User Secrets (Development).

// ==========================================================
// 2. BASE DE DATOS
// ==========================================================
builder.Services.AddDbContextFactory<StoreDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CadenaSQL"));
});

// ==========================================================
// 3. REPOSITORIOS Y SERVICIOS DEL NEGOCIO
// ==========================================================
builder.Services.AddScoped<IAlmacenRepository, AlmacenRepository>();
builder.Services.AddScoped<IAlmacenService, AlmacenService>();
builder.Services.AddScoped<ILineaRepository, LineaRepository>();
builder.Services.AddScoped<ILineaService, LineaService>();
builder.Services.AddScoped<IArticuloRepository, ArticuloRepository>();
builder.Services.AddScoped<IArticuloService, ArticuloService>();
builder.Services.AddScoped<IMotivoRepository, MotivoRepository>();
builder.Services.AddScoped<IMotivoService, MotivoService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ITipoUsuarioService, TipoUsuarioService>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IMovimientoRepository, MovimientoRepository>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IGarantiaRepository, GarantiaRepository>();
builder.Services.AddScoped<IGarantiaService, GarantiaService>();
builder.Services.AddScoped<GarantiaMapper>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IUserSessionService, UserSessionService>();
builder.Services.AddScoped<IConfiguracionRepository, ConfiguracionRepository>();
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddSingleton<AlmacenMapper>();
builder.Services.AddScoped<ILoginStorageService, LoginStorageService>();
builder.Services.AddScoped<IArticuloDisponibilidadRepository, ArticuloDisponibilidadRepository>();
builder.Services.AddScoped<IArticuloDisponibilidadService, ArticuloDisponibilidadService>();
builder.Services.AddScoped<IArticuloStockService, ArticuloStockService>();
builder.Services.AddScoped<FiltroStateService>();

// ==========================================
// FACTURACIÓN DE SERVICIOS
// ==========================================
builder.Services.AddScoped<IFacturaServicioRepository, FacturaServicioRepository>();
builder.Services.AddScoped<IFacturaServicioService, FacturaServicioService>();

// Documentos adjuntos (SQL Server)
builder.Services.AddScoped<IDocumentoAdjuntoRepository, DocumentoAdjuntoRepository>();
builder.Services.AddScoped<IDocumentoAdjuntoService, DocumentoAdjuntoService>();
builder.Services.AddScoped<DocumentoAdjuntoUploadService>();

// ==========================================================
// 4. INTEGRACIÓN EXISTENTE CON API EXTERNA
// ==========================================================
builder.Services.AddSingleton<AuthTokenStore>();
builder.Services.AddScoped<AuthTokenHandler>();
builder.Services.AddScoped<RemoteLoginService>();

builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ExternalApis:SistemaPedidos:BaseUrl"]!);
});

builder.Services.AddHttpClient<IClienteApiClient, ClienteApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ExternalApis:SistemaPedidos:BaseUrl"]!);
}).AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<IEmpServApiClient, EmpServApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ExternalApis:SistemaPedidos:BaseUrl"]!);
}).AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<IEmpresaApiClient, EmpresaApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ExternalApis:SistemaPedidos:BaseUrl"]!);
}).AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient();

// ==========================================================
// 5. GOOGLE DRIVE: SERVICIOS Y TOKEN CIFRADO
// ==========================================================
builder.Services.Configure<GoogleDriveOptions>(
    builder.Configuration.GetSection("GoogleDrive"));

builder.Services.AddScoped<IGoogleDriveService, GoogleDriveService>();
builder.Services.AddScoped<IGoogleDriveOAuthService, GoogleDriveOAuthService>();
builder.Services.AddSingleton<GoogleDriveTokenStore>();

var rutaClaves = builder.Configuration["GoogleDrive:DataProtectionKeysPath"];
if (!string.IsNullOrWhiteSpace(rutaClaves))
{
    builder.Services.AddDataProtection()
        .SetApplicationName("HSQV-Logistica-GoogleDrive")
        .PersistKeysToFileSystem(new DirectoryInfo(rutaClaves));
}

var app = builder.Build();



if (app.Environment.IsProduction())
{
    var rutas = new[]
    {
        app.Configuration["GoogleDrive:PrivateStoragePath"],
        app.Configuration["GoogleDrive:DataProtectionKeysPath"]
    };

    foreach (var ruta in rutas)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new InvalidOperationException(
                "Falta configurar una ruta privada de Google Drive.");
        }

        if (!Directory.Exists(ruta))
        {
            throw new DirectoryNotFoundException(
                $"No existe el directorio: {ruta}");
        }

        // Archivo temporal de diagnóstico
        var archivoPrueba = Path.Combine(
            ruta,
            "verificacion-hsqv.txt");

        File.WriteAllText(
            archivoPrueba,
            $"HSQV Logística - Verificación correcta: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

        app.Logger.LogInformation(
            "Directorio privado de Google Drive validado correctamente.");
    }
}


// ==========================================================
// 6. CULTURA PERUANA
// ==========================================================
var cultura = new CultureInfo("es-PE");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});

// ==========================================================
// 7. LOGIN INICIAL DE LA API EXTERNA (NO MODIFICAR)
// ==========================================================
using (var scope = app.Services.CreateScope())
{
    var loginService = scope.ServiceProvider
        .GetRequiredService<RemoteLoginService>();

    await loginService.EnsureTokenAsync();
}

// ==========================================================
// 8. MIDDLEWARE Y RUTAS
// ==========================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapControllers();

// ==========================================================
// 9. GOOGLE DRIVE: ENDPOINTS DE CONFIGURACIÓN OAUTH
// ==========================================================
// De momento son endpoints de configuración administrativa.
// Antes de habilitarlos en Somee, integrar autorización HTTP
// administrativa real y almacenamiento persistente protegido.
app.MapPost("/google-drive/oauth/authorize",
    (HttpContext http, IConfiguration config,
     IMemoryCache cache, IGoogleDriveOAuthService oauth) =>
    {
        if (!ValidarClaveDrive(http, config))
            return Results.Unauthorized();

        var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        cache.Set($"GoogleDriveOAuth:{state}", true,
            TimeSpan.FromMinutes(10));

        var url = oauth.CrearUrlAutorizacion(state);
        return Results.Ok(new { AuthorizationUrl = url });
    });

app.MapGet("/google-drive/oauth/callback",
    async (HttpContext http, IMemoryCache cache,
           IGoogleDriveOAuthService oauth,
           GoogleDriveTokenStore tokenStore,
           ILogger<Program> logger) =>
    {
        var state = http.Request.Query["state"].ToString();
        var codigo = http.Request.Query["code"].ToString();
        var error = http.Request.Query["error"].ToString();

        if (!string.IsNullOrWhiteSpace(error))
            return Results.BadRequest("La autorización fue cancelada o rechazada.");

        if (string.IsNullOrWhiteSpace(state) ||
            string.IsNullOrWhiteSpace(codigo))
            return Results.BadRequest("Respuesta OAuth incompleta.");

        var claveEstado = $"GoogleDriveOAuth:{state}";
        if (!cache.TryGetValue(claveEstado, out bool estadoValido) ||
            !estadoValido)
            return Results.BadRequest("La autorización ha expirado o no es válida.");

        cache.Remove(claveEstado);

        try
        {
            var token = await oauth.IntercambiarCodigoAsync(
                codigo, http.RequestAborted);

            if (string.IsNullOrWhiteSpace(token.RefreshToken))
            {
                return Results.Content(
                    "Google autorizó la operación, pero no devolvió un Refresh Token. " +
                    "No se modificó la configuración.", "text/plain");
            }

            await tokenStore.GuardarAsync(
                token.RefreshToken, http.RequestAborted);

            return Results.Content(
                "Google Drive autorizado correctamente. " +
                "El token se guardó de forma protegida.", "text/plain");
        }
        catch (Exception ex)
        {
            logger.LogError("Error OAuth de Google Drive: {Tipo}",
                ex.GetType().Name);
            return Results.Problem(
                "No se pudo completar la autorización o guardar el token.");
        }
    });

// ==========================================================
// 10. PRUEBA DE CONEXIÓN: SOLO DEVELOPMENT
// ==========================================================

if (app.Environment.IsDevelopment())
{
    // ==========================================
    // 1. PROBAR CONEXION GOOGLE DRIVE
    // ==========================================

    app.MapPost("/google-drive/test/conexion",
        async (HttpContext http, IConfiguration config,
               IGoogleDriveService driveService,
               ILogger<Program> logger) =>
        {
            // CONSERVAR AQUÍ TODO TU CÓDIGO ACTUAL
            // DEL ENDPOINT DE CONEXIÓN
        });


    // ==========================================
    // 2. CREAR ESTRUCTURA GOOGLE DRIVE
    // ==========================================

    app.MapPost("/google-drive/test/estructura",
        async (
            HttpContext http,
            IConfiguration config,
            IGoogleDriveService driveService,
            ILogger<Program> logger
        ) =>
        {
            if (!ValidarClaveDrive(http, config))
                return Results.Unauthorized();

            try
            {
                var idServicios = await driveService
                    .ObtenerOCrearCarpetaAsync(
                        "ServiciosHosting", null,
                        http.RequestAborted);

                var idHsqv = await driveService
                    .ObtenerOCrearCarpetaAsync(
                        "HSQV", idServicios,
                        http.RequestAborted);

                var idLog = await driveService
                    .ObtenerOCrearCarpetaAsync(
                        "LOG", idHsqv,
                        http.RequestAborted);

                return Results.Ok(new
                {
                    Correcto = true,
                    Mensaje = "Estructura creada correctamente.",
                    RootFolderId = idLog
                });
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error al crear estructura Google Drive");

                return Results.Problem(
                    "No se pudo crear la estructura.",
                    statusCode: 500);
            }
        });
}

// ==========================================================
// 11. BLAZOR INTERACTIVE SERVER
// ==========================================================
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// ==========================================================
// FUNCIÓN COMPARTIDA: AUTORIZACIÓN ADMINISTRATIVA TEMPORAL
// ==========================================================
static bool ValidarClaveDrive(HttpContext http, IConfiguration configuration)
{
    var configurada = configuration["GoogleDriveSetup:AdminKey"];
    var recibida = http.Request.Headers["X-HSQV-Drive-Setup"].ToString();

    if (string.IsNullOrWhiteSpace(configurada) ||
        string.IsNullOrWhiteSpace(recibida))
        return false;

    var esperado = SHA256.HashData(Encoding.UTF8.GetBytes(configurada));
    var recibido = SHA256.HashData(Encoding.UTF8.GetBytes(recibida));

    return CryptographicOperations.FixedTimeEquals(esperado, recibido);
}
