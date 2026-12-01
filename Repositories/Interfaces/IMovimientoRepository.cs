using HsqvLogistica.Models.DTOs.Movimientos;
using HsqvLogistica.Models.Entities.Store;

namespace HsqvLogistica.Repositories.Interfaces
{
    public interface IMovimientoRepository
    {
        Task<MovimientoPagedResultDto> SearchAsync(
            MovimientoFilterDto filter,
            CancellationToken cancellationToken);
        Task<bool> AnularMovimiento(int id, string usuarioModifica);
        Task<int> CreateAsync(Movimiento movimiento);
        Task<Movimiento?> GetByIdAsync(int id);

        Task<bool> UpdateDatosAdministrativosAsync(MovimientoEditarDto dto, string usuarioModifica);

        Task<bool> EstaFacturadoAsync(int idMovimiento);
    }
}
