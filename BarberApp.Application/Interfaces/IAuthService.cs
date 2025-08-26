using BarberApp.Application.DTOs;
using BarberApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequestDto request);
        Task<Usuario> RegisterAsync(RegisterRequestDto request);
        string GenerateJwtToken(Usuario usuario);
    }
}
