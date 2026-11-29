
using HsqvLogistica.Models.DTOs.Garantia;
using HsqvLogistica.Models.DTOs.Garantias;
using HsqvLogistica.Models.Entities.Store;

namespace HsqvLogistica.Mappers
{
    public class GarantiaMapper
    {
        public GarantiaDto MapToDto(Garantium g)
        {
            return new GarantiaDto
            {
                Id = g.Id,

                // Cliente
                Cliente = g.Cliente,

                // Empresa de transporte
                EmpresaServicio = g.EmpServ,
                IdEmpServ = g.IdEmpServ,
                 
                // Nuevos campos
                NroOrden = g.NroOrden,
                CostoServicio = g.CostoServicio,
                Moneda = g.Moneda ?? "MN",

                // Fechas
                FechaDespacho = g.FechaDespacho,
                FechaEntrega = g.FechaEntrega,

                // Guia de transporte
                NroGuia = g.NroGuia,
                NroSerie = g.NroSerie,

                // Estado
                Estado = g.Estado,
                Activo = g.Activo ?? true,

                // Observaciones
                Detalles = g.Detalles,

                // Auditoria
                FechaModifica = g.FechaModifica,
                UsuaModifica = g.UsuaModifica,

                FechaCreacion = g.FechaCreacion
            };
        }

          }
}
