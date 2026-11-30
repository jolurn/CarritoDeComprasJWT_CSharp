using Carrito.Core.Interfaces;
using Carrito.Infrastructure.Services;
using CarritoDeComprasJWT.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarritoDeComprasJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _repository;
        public ProductosController(IProductoRepository repository) => _repository = repository;

        [HttpGet("catalogo")]
        public async Task<IActionResult> GetProductos() => Ok(await _repository.ObtenerCatalogoAsync());
            

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var eliminado = await _repository.EliminarProductoAsync(id);
            if (!eliminado) return NotFound("Producto no encontrado");
            return Ok(new { Mensaje = $"Producto {id} eliminado exitosamente." });
        }

        //Temporal
        [HttpGet("estadisticas")]
        public IActionResult VerEstadisticas([FromServices] IEstadisticasService estadisticas, [FromServices] IFacturaService factura)
        {
            estadisticas.RegistrarVisita();
            return Ok(new
            {
                Mensaje = "Prueba de Ciclos de Vida",
                VisitasGlobales = estadisticas.VisitasCatalogo, // Singleton (se acumula)
                NumeroDeTicket = factura.GenerarNumeroFactura() // Transient (cambia en cada llamada)
            });
        }
    }
}
