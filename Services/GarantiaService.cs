using HsqvLogistica.Mappers;
using HsqvLogistica.Models.DTOs.Garantia;
using HsqvLogistica.Models.DTOs.Garantias;
using HsqvLogistica.Models.Entities.Store;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services.Interfaces;

namespace HsqvLogistica.Services;

public class GarantiaService : IGarantiaService
{
    private readonly IGarantiaRepository _repository;
    private readonly INotificationService _notificationService;
    private readonly GarantiaMapper _mapper;

    public GarantiaService(
        IGarantiaRepository repository,
        GarantiaMapper mapper,
        INotificationService notificationService)
    {
        _repository = repository;
        _mapper = mapper;
        _notificationService = notificationService;
    }


    public async Task<GarantiaPagedResultDto> SearchAsync(
        GarantiaFilterDto filter)
    {
        // ==========================================
        // 1. CONSULTAR GARANTÍAS
        // ==========================================

        var (items, total) = await _repository.SearchAsync(
            filter.Cliente,
            filter.Estado,
            filter.FechaDesde,
            filter.FechaHasta,
            filter.Page,
            filter.PageSize);

        // ==========================================
        // 2. OBTENER IDS DE GARANTÍAS
        // ==========================================

        var idsGarantias = items
            .Select(x => x.Id)
            .ToList();

        // ==========================================
        // 3. CONSULTAR FACTURAS ASOCIADAS
        // ==========================================

        var facturas = await _repository
            .ObtenerFacturasPorGarantiasAsync(idsGarantias);

        // ==========================================
        // 4. CONVERTIR ENTIDADES A DTO
        // ==========================================

        var garantiasDto = items
            .Select(garantia =>
            {
                // Conservar el mapper que ya utilizamos
                var dto = _mapper.MapToDto(garantia);

                // ==================================
                // COSTO INDIVIDUAL DE LA GARANTÍA
                // ==================================

                dto.CostoServicio = garantia.CostoServicio;
                dto.Moneda = garantia.Moneda?.Trim() ?? "MN";

                // ==================================
                // FACTURA ASOCIADA
                // ==================================

                if (facturas.TryGetValue(
                    garantia.Id,
                    out var factura))
                {
                    dto.IdFactura = factura.IdFactura;
                    dto.NroFactura = factura.NroFactura;
                }
                else
                {
                    dto.IdFactura = null;
                    dto.NroFactura = null;
                }

                return dto;
            })
            .ToList();

        // ==========================================
        // 5. RETORNAR RESULTADO PAGINADO
        // ==========================================

        return new GarantiaPagedResultDto
        {
            Items = garantiasDto,
            TotalItems = total
        };
    }


    public async Task<GarantiaDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return null;

        return _mapper.MapToDto(entity);
    }


    public async Task<int> CreateAsync(GarantiaCreateDto dto)
    {
        var garantia = new Garantium
        {
            NroOrden = dto.NroOrden,
            IdCliente = dto.IdCliente,
            Cliente = dto.Cliente,
            IdEmpServ = dto.IdEmpServ ?? 0,
            EmpServ = dto.EmpServ,
            CostoServicio = dto.CostoServicio,
            Moneda = "MN",
            FechaDespacho = dto.FechaDespacho,
            FechaEntrega = dto.FechaEntrega,
            NroSerie = dto.NroSerie,
            NroGuia = dto.NroGuia,
            Detalles = dto.Detalles,
            UsuaCreacion = dto.UsuaCreacion,
            FechaCreacion = dto.FechaCreacion
        };

        // Guardar garantía
        await _repository.AddAsync(garantia);
        await _repository.SaveChangesAsync();

        // Enviar notificación
        try
        {
            await _notificationService.NotificarGarantiaCreadaAsync(
                garantia.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Error notificando garantía {garantia.Id}: {ex}");
        }

        return garantia.Id;
    }


    public async Task UpdateAsync(int id, GarantiaUpdateDto dto)
    {
        // 1. Recuperar entidad con seguimiento
        var entity = await _repository.GetByIdForUpdateAsync(id)
            ?? throw new Exception("Garantía no encontrada.");

        // 2. Validar estado
        if (entity.Estado)
        {
            throw new Exception(
                "La garantía está cerrada y no puede modificarse.");
        }

        // 3. Validar costo
        if (dto.CostoServicio.HasValue &&
            dto.CostoServicio.Value < 0)
        {
            throw new Exception(
                "El costo del servicio no puede ser negativo.");
        }

        // 4. Validar fechas
        if (dto.FechaDespacho.HasValue &&
            dto.FechaEntrega.HasValue &&
            dto.FechaEntrega.Value < dto.FechaDespacho.Value)
        {
            throw new Exception(
                "La fecha de entrega no puede ser anterior al despacho.");
        }

        // 5. Actualizar los datos permitidos
        entity.NroOrden = dto.NroOrden?.Trim().ToUpperInvariant();
        entity.CostoServicio = dto.CostoServicio;

        entity.FechaDespacho = dto.FechaDespacho;
        entity.FechaEntrega = dto.FechaEntrega;

        entity.IdEmpServ = dto.IdEmpServ ?? 0;
        entity.EmpServ = dto.EmpServ?.Trim();


        entity.NroSerie = dto.NroSerie?.Trim().ToUpperInvariant();
        entity.NroGuia = dto.NroGuia?.Trim().ToUpperInvariant();

        entity.Detalles = dto.Detalles?.Trim();

        // 6. Auditoría
        entity.UsuaModifica = dto.UsuaModifica;
        entity.FechaModifica = DateTime.Now;

        // 7. Guardar modificaciones
        await _repository.SaveChangesAsync();
    }


    public async Task CloseAsync(int id, string usuario)
    {
        var entity = await _repository.GetByIdAsync(id)
            ?? throw new Exception("Garantía no encontrada");

        entity.Estado = true;
        entity.UsuaModifica = usuario;
        entity.FechaModifica = DateTime.Now;

        await _repository.SaveChangesAsync();
        try
        {
            await _notificationService.NotificarGarantiaCerradaAsync(id);
        }
        catch
        {
            // No impedir el registro si falla el correo
        }
    }

    public async Task AnularAsync(int id, string usuario)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return;

        if (!entity.Estado) return;

        entity.Activo = false;
        entity.UsuaModifica = usuario;
        entity.FechaModifica = DateTime.Now;

        await _repository.UpdateAsync(entity);
    }

    public async Task ActivarAsync(int id, string usuario)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return;

        entity.Activo = true;
        entity.UsuaModifica = usuario;
        entity.FechaModifica = DateTime.Now;

        await _repository.UpdateAsync(entity);
    }

}
