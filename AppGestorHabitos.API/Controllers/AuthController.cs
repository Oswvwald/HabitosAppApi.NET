using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.Entidades;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.API.DTOs;
using BCrypt.Net;
using Microsoft.CodeAnalysis.Scripting;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(ClienteCreateDto dto)
        {
            try
            {
                if (await _context.Clientes.AnyAsync(u => u.CorreoCliente == dto.CorreoCliente))
                    return BadRequest(new { mensaje = "El correo ya está registrado." });

                var cliente = new Cliente
                {
                    IdRol = 1,
                    NombresCliente = dto.NombresCliente,
                    ApellidosCliente = dto.ApellidosCliente,
                    CorreoCliente = dto.CorreoCliente,
                    ContraseniaCliente = BCrypt.Net.BCrypt.HashPassword(dto.ContraseniaCliente),
                    FechaIngresoCliente = DateTime.Now
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                var respuestaSimplificada = new ClienteSimpleResponseDto
                {
                    IdCliente = cliente.IdCliente,
                    NombresCliente = cliente.NombresCliente,
                    CorreoCliente = cliente.CorreoCliente
                };

                return CreatedAtAction("Register", new { id = cliente.IdCliente }, new
                {
                    mensaje = "Usuario registrado con éxito",
                    usuario = respuestaSimplificada
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno", detalle = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ClienteReadDto>> Login(LoginDto dto)
        {
            try
            {
                var usuario = await _context.Clientes
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.CorreoCliente == dto.Correo);

                if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.ContraseniaCliente))
                {
                    return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
                }

                return Ok(new ClienteReadDto
                {
                    IdCliente = usuario.IdCliente,
                    NombresCliente = usuario.NombresCliente,
                    ApellidosCliente = usuario.ApellidosCliente,
                    CorreoCliente = usuario.CorreoCliente,
                    NombreRol = usuario.Rol?.NombreRol ?? "Cliente",
                    FechaIngresoCliente = usuario.FechaIngresoCliente
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error en el servidor al procesar el login.", detalle = ex.Message });
            }
        }
    }
}