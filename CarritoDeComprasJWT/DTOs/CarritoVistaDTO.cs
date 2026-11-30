namespace CarritoDeComprasJWT.DTOs
{
    public class CarritoVistaDTO
    {
        public string ProductoNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
