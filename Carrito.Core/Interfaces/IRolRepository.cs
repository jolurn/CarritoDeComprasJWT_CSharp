using Carrito.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    public interface IRolRepository
    {
        Task<IEnumerable<Rol>> ObtenerTodosAsync();
        Task<Rol?> ObtenerPorIdAsync(int id);
        Task<Rol> CrearAsync(Rol rol);
        Task<bool> ActualizarAsync(Rol rol);
        Task<bool> EliminarLogicoAsync(int id);
    }
}
