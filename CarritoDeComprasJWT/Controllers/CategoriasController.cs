using Carrito.Core.Interfaces;
using Carrito.Core.Models;
using CarritoDeComprasJWT.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarritoDeComprasJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repository;

        public CategoriasController(ICategoriaRepository repository) => _repository = repository;

        /// <summary>
        /// Obtiene la lista de todas las categorías activas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoriaReadDTO>), 200)]
        public async Task<IActionResult> Get()
        {
            var categorias = await _repository.ObtenerTodasAsync();
            var dtos = categorias.Select(c => new CategoriaReadDTO { Id = c.Id, Nombre = c.Nombre, Descripcion = c.Descripcion });
            return Ok(dtos);
        }

        /// <summary>
        /// Crea una nueva categoría (Solo Administradores).
        /// </summary>
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Post([FromBody] CategoriaCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var categoria = new Categoria { Nombre = dto.Nombre, Descripcion = dto.Descripcion };
            await _repository.CrearAsync(categoria);

            return Ok(new { Mensaje = "Categoría creada exitosamente", Id = categoria.Id });
        }

        /// <summary>
        /// Actualiza una categoría existente (Solo Administradores).
        /// </summary>
        /// <param name="id">ID de la categoría a actualizar.</param>
        /// <param name="dto">Nuevos datos de la categoría.</param>
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        [ProducesResponseType(204)] // 204 significa "No Content" (Éxito sin devolver datos)
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Put(int id, [FromBody] CategoriaCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // 1. Verificamos si la categoría existe antes de intentar actualizarla
            var categoriaExistente = await _repository.ObtenerPorIdAsync(id);
            if (categoriaExistente == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            // 2. Mapeamos manualmente los nuevos datos del DTO a la entidad
            categoriaExistente.Nombre = dto.Nombre;
            categoriaExistente.Descripcion = dto.Descripcion;

            // 3. Guardamos los cambios usando el repositorio
            var actualizado = await _repository.ActualizarAsync(categoriaExistente);

            if (!actualizado)
                return BadRequest(new { mensaje = "No se pudo actualizar la categoría." });

            return NoContent(); // Retornamos 204 (Actualizado con éxito)
        }

        /// <summary>
        /// Elimina lógicamente una categoría (Solo Administradores).
        /// </summary>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _repository.EliminarLogicoAsync(id);
            if (!eliminado) return NotFound("Categoría no encontrada");

            return Ok(new { Mensaje = "Categoría desactivada correctamente." });
        }
    }
}
