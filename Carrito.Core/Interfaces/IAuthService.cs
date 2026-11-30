using System;
using System.Collections.Generic;
using System.Text;

namespace Carrito.Core.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegistrarUsuarioAsync(string email, string password, int rolId);
        Task<string?> LoginAsync(string email, string password);
    }
}
