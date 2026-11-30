using Carrito.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> ObtenerCatalogoAsync();
        Task<bool> EliminarProductoAsync(int id);
        
    }
}
