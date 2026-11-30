using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.DTOs
{
    public class RolCreateDTO
    {
        [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
    }
}
