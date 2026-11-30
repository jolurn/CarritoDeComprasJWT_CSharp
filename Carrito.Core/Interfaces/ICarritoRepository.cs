using Carrito.Core.Models;
using CarritoModel = Carrito.Core.Models.Carrito;

namespace Carrito.Core.Interfaces
{
    public interface ICarritoRepository
    {
        // Dapper (Lectura)
        Task<IEnumerable<dynamic>> ObtenerItemsDapperAsync(int usuarioId);

        // EF Core (Escritura) - Usamos el alias CarritoModel
        Task<CarritoModel?> ObtenerCarritoConItemsAsync(int usuarioId);
        Task<CarritoItem?> ObtenerItemAsync(int usuarioId, int productoId);
        Task CrearCarritoAsync(CarritoModel carrito);
        Task ActualizarAsync();
        Task EliminarItemAsync(CarritoItem item);
    }
}
