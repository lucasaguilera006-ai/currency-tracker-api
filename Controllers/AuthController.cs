using CurrencyTrackerAPI.Data;
using CurrencyTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CurrencyTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public class AuthRequest
        {
            public string NombreUsuario { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
       [HttpPost("register")]
        public async Task<IActionResult> Register(AuthRequest request)
        {
            bool existe = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == request.NombreUsuario);
 
            if (existe)
                return BadRequest("Ese nombre de usuario ya existe.");
 
            var usuario = new Usuario
            {
                NombreUsuario = request.NombreUsuario,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
 
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
 
            return Ok("Usuario creado correctamente.");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == request.NombreUsuario);

                if (usuario == null)
                  return Unauthorized("Nombre de usuario o contraseña incorrectos.");
                
                bool passwordValida = BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash);

                if (!passwordValida)
                    return Unauthorized("Nombre de usuario o contraseña incorrectos.");
                
                string token = GenerarToken(usuario);

                return Ok(new { token });
        }
        private string GenerarToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())
            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}