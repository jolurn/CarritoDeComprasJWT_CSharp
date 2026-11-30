using Carrito.Core.Interfaces;
using Carrito.Core.Models;
using Carrito.Infrastructure.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarritoModel = Carrito.Core.Models.Carrito; // Alias

namespace Carrito.Infrastructure.Repositories
{
    public class CarritoRepository : ICarritoRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public CarritoRepository(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<dynamic>> ObtenerItemsDapperAsync(int usuarioId)
        {
            // 👇 LECTURA MASIVA CON DAPPER (Sesión 8 - CQRS)
            // Abrimos conexión directa a SQL, hacemos INNER JOIN y mapeamos rápido.
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT p.Nombre AS Producto, ci.Cantidad, (ci.Cantidad * p.Precio) AS Subtotal
                FROM CarritoItems ci
                INNER JOIN Carritos c ON ci.CarritoId = c.Id
                INNER JOIN Productos p ON ci.ProductoId = p.Id
                WHERE c.UsuarioId = @UsuarioId";
            return await connection.QueryAsync(sql, new { UsuarioId = usuarioId });
        }

        public async Task<CarritoModel?> ObtenerCarritoConItemsAsync(int usuarioId)
        {
            // 👇 ESCRITURA/LECTURA CON ENTITY FRAMEWORK (Sesión 9 - Eager Loading)
            // Usamos Include para traer el carrito con sus ítems en una sola consulta.
            return await _context.Carritos.Include(c => c.Items).FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);
        }

        public async Task<CarritoItem?> ObtenerItemAsync(int usuarioId, int productoId)
        {
            return await _context.CarritoItems.Include(i => i.Carrito)
                .FirstOrDefaultAsync(i => i.ProductoId == productoId && i.Carrito.UsuarioId == usuarioId);
        }

        public async Task CrearCarritoAsync(CarritoModel carrito)
        {
            _context.Carritos.Add(carrito);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task EliminarItemAsync(CarritoItem item)
        {
            _context.CarritoItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}