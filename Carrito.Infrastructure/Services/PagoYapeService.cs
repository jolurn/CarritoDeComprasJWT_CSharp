using Carrito.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Infrastructure.Services
{
    // Adaptador 2: Pago con Yape
    public class PagoYapeService : IPasarelaPago
    {
        public async Task<string> ProcesarCobroAsync(decimal monto)
        {
            await Task.Delay(100); // Simulamos la llamada a la API de Yape
            return $"Cobro de S/ {monto} procesado exitosamente con YAPE.";
        }
    }
}
