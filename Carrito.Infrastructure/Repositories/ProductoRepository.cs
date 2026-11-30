using Carrito.Core.Interfaces;
using Carrito.Core.Models;
using Carrito.Infrastructure.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;



namespace Carrito.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public ProductoRepository(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Producto>> ObtenerCatalogoAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Producto>("SELECT Id, Nombre, Precio FROM Productos");
        }

        public async Task<bool> EliminarProductoAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return false;
            _context.Productos.Remove(producto);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
