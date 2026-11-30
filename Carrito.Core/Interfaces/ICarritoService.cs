using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    public interface ICarritoService
    {
        Task<object> ObtenerResumenCarritoAsync(int usuarioId);
        Task<bool> AgregarProductoAlCarritoAsync(int usuarioId, int productoId, int cantidad);
        Task<bool> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad);
        Task<bool> RemoverItemAsync(int usuarioId, int productoId);
    }
}
