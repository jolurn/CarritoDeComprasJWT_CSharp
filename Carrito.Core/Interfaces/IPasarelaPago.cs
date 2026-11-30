using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    // [I] Interface Segregation: Interfaz dedicada solo a procesar pagos.
    public interface IPasarelaPago
    {
        Task<string> ProcesarCobroAsync(decimal monto);
    }
}
