using HsqvLogistica.Data;
using HsqvLogistica.Models.DTOs.Integraciones;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace HsqvLogistica.Services;

public class UsuarioIntegracionService
    : IUsuarioIntegracionService
{
    private readonly IDbContextFactory<StoreDbContext>
        _contextFactory;

    private readonly IConfiguration _configuration;

    public UsuarioIntegracionService(
        IDbContextFactory<StoreDbContext> contextFactory,
        IConfiguration configuration)
    {
        _contextFactory = contextFactory;
        _configuration = configuration;
    }

    // ==========================================
    // 1. VERIFICAR USUARIO EN LOGÍSTICA
    // ==========================================

    public async Task<MarketingUsuarioVerificacionDto>
        VerificarAsync(
            string usuario,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ArgumentException(
                "Debe indicar el usuario.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        var login = usuario.Trim();

        var usuarioLogistica = await context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Usuario1 == login,
                cancellationToken);

        if (usuarioLogistica == null)
        {
            return new MarketingUsuarioVerificacionDto
            {
                Existe = false,
                VinculadoMarketing = false,
                RequiereConfirmacion = false,
                Mensaje = "El usuario no existe en Logística."
            };
        }

        bool vinculado =
            usuarioLogistica.IdUsuarioMarketing.HasValue;

        return new MarketingUsuarioVerificacionDto
        {
            Existe = true,

            IdUsuarioLogistica = usuarioLogistica.Id,

            VinculadoMarketing = vinculado,

            RequiereConfirmacion = !vinculado,

            Mensaje = vinculado
                ? "El usuario ya está vinculado con Marketing."
                : "El usuario ya existe en Logística. " +
                  "Se requiere confirmar la vinculación."
        };
    }

    // ==========================================
    // 2. SINCRONIZAR DESDE MARKETING
    // ==========================================

    public async Task<MarketingUsuarioSyncResultadoDto>
        SincronizarAsync(
            int idUsuarioMarketing,
            MarketingUsuarioSyncDto dto,
            CancellationToken cancellationToken = default)
    {
        if (idUsuarioMarketing <= 0)
        {
            throw new ArgumentException(
                "El identificador de Marketing no es válido.");
        }

        if (string.IsNullOrWhiteSpace(dto.Usuario) ||
            string.IsNullOrWhiteSpace(dto.Nombres))
        {
            throw new ArgumentException(
                "El usuario y los nombres son obligatorios.");
        }

        var login = dto.Usuario.Trim();
        var nombres = dto.Nombres.Trim();
        var correo = dto.Correo?.Trim();

        if (login.Length > 20 ||
            nombres.Length > 100 ||
            (correo?.Length ?? 0) > 50)
        {
            throw new ArgumentException(
                "Los datos superan las longitudes permitidas.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // ======================================
        // 3. BUSCAR POR ID DE MARKETING
        // ======================================

        var usuarioLogistica = await context.Usuarios
            .FirstOrDefaultAsync(
                x => x.IdUsuarioMarketing ==
                     idUsuarioMarketing,
                cancellationToken);

        // ======================================
        // 4. USUARIO YA VINCULADO
        // ======================================

        if (usuarioLogistica != null)
        {
            // No permitir que otro usuario tenga
            // el mismo login.
            var loginOcupado = await context.Usuarios
                .AnyAsync(
                    x => x.Usuario1 == login &&
                         x.Id != usuarioLogistica.Id,
                    cancellationToken);

            if (loginOcupado)
            {
                return Conflicto(
                    "El login ya pertenece a otra " +
                    "cuenta de Logística.");
            }

            // Solo modificar datos autorizados.
            if (dto.AccesoLogistica)
            {
                usuarioLogistica.Usuario1 = login;
                usuarioLogistica.Nombres = nombres;
                usuarioLogistica.Correo = correo;
            }

            // No reactivar cuentas sin mecanismo
            // de autenticación configurado.
            usuarioLogistica.Activo =
                dto.AccesoLogistica &&
                dto.Activo &&
                !string.IsNullOrWhiteSpace(
                    usuarioLogistica.Clave);

            usuarioLogistica.FechaSincronizacion =
                DateTime.UtcNow;

            await context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);

            return new MarketingUsuarioSyncResultadoDto
            {
                Correcto = true,

                Estado = !dto.AccesoLogistica
                    ? "ACCESO_REVOCADO"
                    : "ACTUALIZADO",

                IdUsuarioLogistica =
                    usuarioLogistica.Id,

                Mensaje = !dto.AccesoLogistica
                    ? "Acceso a Logística revocado."
                    : "Usuario actualizado correctamente."
            };
        }

        // ======================================
        // 5. USUARIO SIN ACCESO A LOGÍSTICA
        // ======================================

        // Si todavía no existe una vinculación,
        // no debemos modificar cuentas locales.

        if (!dto.AccesoLogistica)
        {
            return new MarketingUsuarioSyncResultadoDto
            {
                Correcto = true,
                Estado = "SIN_ACCESO",
                Mensaje =
                    "El usuario no tiene acceso a Logística."
            };
        }

        // ======================================
        // 6. BUSCAR CUENTA LOCAL POR LOGIN
        // ======================================

        var usuarioExistente = await context.Usuarios
            .FirstOrDefaultAsync(
                x => x.Usuario1 == login,
                cancellationToken);

        if (usuarioExistente != null)
        {
            // Si pertenece a otro ID de Marketing,
            // no se puede reemplazar.
            if (usuarioExistente.IdUsuarioMarketing.HasValue)
            {
                return Conflicto(
                    "La cuenta ya está vinculada " +
                    "a otro usuario de Marketing.",
                    usuarioExistente.Id);
            }

            // Requiere confirmación del administrador
            // tras verificar que es la misma persona.
            if (!dto.ConfirmarVinculacion ||
                dto.IdUsuarioLogisticaConfirmado !=
                    usuarioExistente.Id)
            {
                return Conflicto(
                    "El usuario ya existe en Logística. " +
                    "Confirme la vinculación para continuar.",
                    usuarioExistente.Id);
            }

            // ==================================
            // 7. VINCULAR USUARIO EXISTENTE
            // ==================================

            usuarioExistente.IdUsuarioMarketing =
                idUsuarioMarketing;

            usuarioExistente.Nombres = nombres;
            usuarioExistente.Correo = correo;

            // Mantener Clave e IdTipo existentes.
            // Conservar el ID y sus registros históricos.

            usuarioExistente.Activo = dto.Activo &&
                !string.IsNullOrWhiteSpace(
                    usuarioExistente.Clave);

            usuarioExistente.FechaSincronizacion =
                DateTime.UtcNow;

            await context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);

            return new MarketingUsuarioSyncResultadoDto
            {
                Correcto = true,
                Estado = "VINCULADO",
                IdUsuarioLogistica =
                    usuarioExistente.Id,
                Mensaje =
                    "Usuario existente vinculado correctamente."
            };
        }

        // ======================================
        // 8. OBTENER PERFIL DE MARKETING
        // ======================================

        if (!dto.IdTipoMarketing.HasValue)
        {
            throw new ArgumentException(
                "Debe indicar el tipo de usuario de Marketing.");
        }

        int idTipoLogistica = ObtenerIdTipoLogistica(
            dto.IdTipoMarketing.Value);

        var nuevoUsuario = new Usuario
        {
            Usuario1 = login,
            Nombres = nombres,
            Correo = correo,

            // PERFIL EQUIVALENTE DE MARKETING
            IdTipo = idTipoLogistica,

            IdUsuarioMarketing = idUsuarioMarketing,

            FechaSincronizacion = DateTime.UtcNow,

            // Pendiente de homologar autenticación
            Clave = null,
            Activo = false
        };

        await context.Usuarios.AddAsync(
            nuevoUsuario,
            cancellationToken);

        await context.SaveChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);


        return new MarketingUsuarioSyncResultadoDto
        {
            Correcto = true,
            Estado = "CREADO",
            IdUsuarioLogistica = nuevoUsuario.Id,
            Mensaje =
                "Usuario registrado en Logística. " +
                "Pendiente de habilitación de autenticación."
        };
    }

    // ==========================================
    // RESPUESTA ESTÁNDAR DE CONFLICTO
    // ==========================================

    private static MarketingUsuarioSyncResultadoDto
        Conflicto(
            string mensaje,
            int? idUsuarioLogistica = null)
    {
        return new MarketingUsuarioSyncResultadoDto
        {
            Correcto = false,
            Estado = "CONFLICTO",
            IdUsuarioLogistica = idUsuarioLogistica,
            Mensaje = mensaje
        };
    }


    private static int ObtenerIdTipoLogistica(int idTipoMarketing)
    {
        return idTipoMarketing switch
        {
            0 => 1, // Logística
            1 => 2, // Vendedor
            2 => 3, // Supervisor
            3 => 4, // Administrador

            _ => throw new ArgumentException(
                "Tipo de usuario de Marketing no válido.")
        };
    }

}
