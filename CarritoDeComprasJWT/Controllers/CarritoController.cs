using Carrito.Core.Interfaces;
using CarritoDeComprasJWT.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarritoDeComprasJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // 👇 EL GUARDAESPALDAS (Sesión 1): Solo usuarios logueados con Rol "Cliente" pueden pasar.
    [Authorize(Roles = "Cliente")]
    public class CarritoController : ControllerBase
    {
        // [D] DIP: Dependemos de la interfaz del servicio.
        private readonly ICarritoService _carritoService;

        public CarritoController(ICarritoService carritoService) => _carritoService = carritoService;

        [HttpGet("mis-items")]
        public async Task<IActionResult> VerMiCarrito()
        {
            // 👇 EXTRAYENDO DATOS DEL TOKEN JWT (Sesión 1)
            // No le pedimos el ID al usuario en el JSON; lo sacamos del Token decodificado.
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // [S] SRP: Delegamos la lógica al servicio.
            return Ok(await _carritoService.ObtenerResumenCarritoAsync(usuarioId));
        }

        /// <summary>
        /// Agrega un producto al carrito del usuario autenticado.
        /// </summary>
        /// <param name="dto">El ID del producto y la cantidad a agregar.</param>
        /// <returns>Mensaje de confirmación.</returns>
        /// <response code="200">Producto agregado exitosamente.</response>
        /// <response code="400">Datos inválidos o stock insuficiente.</response>
        /// <response code="401">Token JWT ausente o expirado.</response>
        /// <response code="403">El usuario no tiene el rol de Cliente.</response>
        [HttpPost("agregar")]
        [ProducesResponseType(typeof(object), 200)] // Respuesta exitosa
        [ProducesResponseType(400)] // Bad Request
        [ProducesResponseType(401)] // Unauthorized
        [ProducesResponseType(403)] // Forbidden
        public async Task<IActionResult> AgregarProducto([FromBody] AgregarItemDTO dto)
        {
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // Delegamos la escritura y validación al servicio.
            await _carritoService.AgregarProductoAlCarritoAsync(usuarioId, dto.ProductoId, dto.Cantidad);
            return Ok(new { Mensaje = "Item agregado exitosamente." });
        }

        [HttpPut("actualizar-cantidad/{productoId}")]
        public async Task<IActionResult> ActualizarCantidad(int productoId, [FromBody] ActualizarItemDTO dto)
        {
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var exito = await _carritoService.ActualizarCantidadAsync(usuarioId, productoId, dto.NuevaCantidad);
            if (!exito) return NotFound("El producto no está en tu carrito.");
            return Ok(new { Mensaje = "Cantidad actualizada." });
        }

        [HttpDelete("remover/{productoId}")]
        public async Task<IActionResult> RemoverItem(int productoId)
        {
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var exito = await _carritoService.RemoverItemAsync(usuarioId, productoId);
            if (!exito) return NotFound("El producto no está en tu carrito.");
            return Ok(new { Mensaje = "Producto eliminado del carrito." });
        }

        // =========================================================
        // NUEVOS ENDPOINTS CON KEYED SERVICES (Inyección selectiva)
        // =========================================================

        [HttpPost("checkout-tarjeta")]
        public async Task<IActionResult> PagarConTarjeta(
            [FromKeyedServices("tarjeta")] IPasarelaPago pasarela) // 👈 Inyectamos la clave "tarjeta"
        {
            var resultado = await pasarela.ProcesarCobroAsync(150.00m);
            return Ok(new { Mensaje = resultado });
        }

        [HttpPost("checkout-yape")]
        public async Task<IActionResult> PagarConYape(
            [FromKeyedServices("yape")] IPasarelaPago pasarela) // 👈 Inyectamos la clave "yape"
        {
            var resultado = await pasarela.ProcesarCobroAsync(250.00m);
            return Ok(new { Mensaje = resultado });
        }
    }
}