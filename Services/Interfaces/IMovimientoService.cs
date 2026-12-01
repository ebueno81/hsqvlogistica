using HsqvLogistica.Models.DTOs.Movimientos;
using Microsoft.EntityFrameworkCore.Internal;

namespace HsqvLogistica.Services.Interfaces
{
    public interface IMovimientoService
    {
        Task<MovimientoPagedResultDto> SearchAsync(
            MovimientoFilterDto filter,
            CancellationToken cancellationToken);

        Task<int> CreateAsync(MovimientoDto dto);
        Task<bool> AnularMovimiento(int id, string usuarioModifica);
        Task<MovimientoDto?> GetByIdAsync(int id);

        Task<bool> UpdateDatosAdministrativosAsync(MovimientoEditarDto dto, string usuarioModifica);


        Task<bool> EstaFacturadoAsync(int idMovimiento);

    }
}
