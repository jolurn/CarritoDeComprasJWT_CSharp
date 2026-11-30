using Carrito.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Infrastructure.Services
{
    public class FacturaService : IFacturaService
    {
        public string GenerarNumeroFactura() => $"FAC-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}
