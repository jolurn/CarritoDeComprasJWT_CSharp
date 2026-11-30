using Carrito.Core.Interfaces;
using Carrito.Core.Models;
using CarritoDcompras = Carrito.Core.Models.Carrito; // Alias para evitar choque de nombres

namespace Carrito.Infrastructure.Services
{
    public class CarritoService : ICarritoService
    {
        // [D] DIP: Depende de las interfaces del repositorio.
        private readonly ICarritoRepository _repository;
        private readonly IProductoRepository _productoRepository;

        public CarritoService(ICarritoRepository repository, IProductoRepository productoRepository)
        {
            _repository = repository;
            _productoRepository = productoRepository;
        }

        public async Task<object> ObtenerResumenCarritoAsync(int usuarioId)
        {
            // 👇 LECTURA CON DAPPER (CQRS - Sesión 8)
            // Usamos Dapper para traer los datos rápido sin rastreo de EF Core.
            var items = await _repository.ObtenerItemsDapperAsync(usuarioId);
            var listaItems = items.ToList();

            if (listaItems.Count == 0) return new { Mensaje = "Tu carrito está vacío." };

            // [S] SRP: El servicio hace el cálculo del total (regla de negocio).
            decimal total = 0;
            foreach (var item in listaItems) total += (decimal)item.Subtotal;

            return new { TotalAPagar = total, Detalle = listaItems };
        }

        public async Task<bool> AgregarProductoAlCarritoAsync(int usuarioId, int productoId, int cantidad)
        {
            // 1. Buscamos si el usuario ya tiene un carrito (EF Core).
            var carrito = await _repository.ObtenerCarritoConItemsAsync(usuarioId);

            // 2. Si no tiene, se lo creamos.
            if (carrito == null)
            {
                carrito = new CarritoDcompras { UsuarioId = usuarioId };
                await _repository.CrearCarritoAsync(carrito);
            }

            // 3. Lógica de negocio: Si el producto ya está en el carrito, sumamos la cantidad.
            var itemExistente = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                carrito.Items.Add(new CarritoItem { ProductoId = productoId, Cantidad = cantidad });
            }

            // 4. Guardamos cambios.
            await _repository.ActualizarAsync();
            return true;
        }

        public async Task<bool> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad)
        {
            var item = await _repository.ObtenerItemAsync(usuarioId, productoId);
            if (item == null) return false;

            item.Cantidad = nuevaCantidad;
            await _repository.ActualizarAsync();
            return true;
        }

        public async Task<bool> RemoverItemAsync(int usuarioId, int productoId)
        {
            var item = await _repository.ObtenerItemAsync(usuarioId, productoId);
            if (item == null) return false;

            await _repository.EliminarItemAsync(item);
            return true;
        }
    }
}