using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    public interface IEstadisticasService
    {
        int VisitasCatalogo { get; }
        void RegistrarVisita();
    }
}
