using Carrito.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Infrastructure.Services
{
    public class EstadisticasService : IEstadisticasService
    {
        public int VisitasCatalogo { get; private set; }
        public void RegistrarVisita() => VisitasCatalogo++;
    }
}
