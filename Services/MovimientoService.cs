using HsqvLogistica.Mappers;
using HsqvLogistica.Models.DTOs.Movimientos;
using HsqvLogistica.Repositories.Interfaces;
using HsqvLogistica.Services.Interfaces;

namespace HsqvLogistica.Services
{
    public class MovimientoService : IMovimientoService
    {
        private readonly IMovimientoRepository _repository;
        private readonly IArticuloStockService _articuloStockService;

        public MovimientoService(IMovimientoRepository repository, IArticuloStockService articuloStockService)
        {
            _repository = repository;
            _articuloStockService = articuloStockService;
        }

        public Task<MovimientoPagedResultDto> SearchAsync(
            MovimientoFilterDto filter,
            CancellationToken cancellationToken)
            => _repository.SearchAsync(filter, cancellationToken);

        public async Task<int> CreateAsync(MovimientoDto dto)
        {
            if (dto.Tipo == "SAL")
            {
                foreach (var detalle in dto.Detalles)
                {
                    await _articuloStockService.ValidarStockAsync(
                        detalle.IdArticulo,
                        detalle.Cantidad);
                }
            }

            var movimiento = MovimientoMapper.ToEntity(dto);

            return await _repository.CreateAsync(movimiento);
        }

        public async Task<bool> AnularMovimiento(int id, string usuarioModifica)
        => await _repository.AnularMovimiento(id, usuarioModifica);


        public async Task<MovimientoDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return MovimientoMapper.ToDto(entity);
        }


        public async Task<bool> UpdateDatosAdministrativosAsync(
            MovimientoEditarDto dto,
            string usuarioModifica)
        {
            if (dto.Id <= 0)
                throw new InvalidOperationException(
                    "El identificador del movimiento no es válido.");

            return await _repository.UpdateDatosAdministrativosAsync(
                dto,
                usuarioModifica);
        }

        public Task<bool> EstaFacturadoAsync(int idMovimiento)
        {
            return _repository.EstaFacturadoAsync(idMovimiento);
        }

    }

}
