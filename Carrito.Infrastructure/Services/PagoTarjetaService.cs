using Carrito.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Infrastructure.Services
{
    // Adaptador 1: Pago con Tarjeta
    public class PagoTarjetaService : IPasarelaPago
    {
        public async Task<string> ProcesarCobroAsync(decimal monto)
        {
            await Task.Delay(100); // Simulamos la llamada a la API del banco
            return $"Cobro de S/ {monto} procesado exitosamente con TARJETA DE CRÉDITO.";
        }
    }
    
}
