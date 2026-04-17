using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.Entidades;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.API.DTOs;
using BCrypt.Net;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteReadDto>>> GetUsuarios()
        {
            try
            {
                var usuarios = await _context.Clientes.Include(c => c.Rol).ToListAsync();
                return Ok(usuarios.Select(u => MapToReadDto(u)));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al listar usuarios.", detalle = ex.Message });
            }
        }

        [HttpGet("buscar-correo/{correo}")]
        public async Task<ActionResult<ClienteReadDto>> GetByCorreo(string correo)
        {
            var u = await _context.Clientes.Include(c => c.Rol)
                .FirstOrDefaultAsync(x => x.CorreoCliente == correo);

            if (u == null) return NotFound(new { mensaje = "Usuario no encontrado" });
            return MapToReadDto(u);
        }


        [HttpPut("perfil/{id}")]
        public async Task<IActionResult> UpdatePerfil(int id, ClientePerfilUpdateDto dto)
        {
            try
            {
                var usuario = await _context.Clientes.FindAsync(id);
                if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado" });

                if (await _context.Clientes.AnyAsync(u => u.CorreoCliente == dto.CorreoCliente && u.IdCliente != id))
                    return BadRequest(new { mensaje = "El correo ya está en uso." });

                usuario.NombresCliente = dto.NombresCliente;
                usuario.ApellidosCliente = dto.ApellidosCliente;
                usuario.CorreoCliente = dto.CorreoCliente;

                if (!string.IsNullOrWhiteSpace(dto.ContraseniaCliente))
                    usuario.ContraseniaCliente = BCrypt.Net.BCrypt.HashPassword(dto.ContraseniaCliente);

                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Perfil actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar perfil", detalle = ex.Message });
            }
        }

        [HttpPut("admin/gestion/{id}")]
        public async Task<IActionResult> UpdateUsuarioAdmin(int id, ClienteAdminUpdateDto dto)
        {
            try
            {
                var usuario = await _context.Clientes.FindAsync(id);
                if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado" });

                if (!await _context.Roles.AnyAsync(r => r.IdRol == dto.IdRol))
                    return BadRequest(new { mensaje = "El Rol especificado no existe." });

                usuario.NombresCliente = dto.NombresCliente;
                usuario.ApellidosCliente = dto.ApellidosCliente;
                usuario.CorreoCliente = dto.CorreoCliente;
                usuario.IdRol = dto.IdRol;

                if (!string.IsNullOrWhiteSpace(dto.ContraseniaCliente))
                    usuario.ContraseniaCliente = BCrypt.Net.BCrypt.HashPassword(dto.ContraseniaCliente);

                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Usuario actualizado por el administrador." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error en la gestión administrativa", detalle = ex.Message });
            }
        }

        [HttpPatch("admin/cambiar-rol/{id}")]
        public async Task<IActionResult> UpdateRol(int id, [FromBody] int nuevoIdRol)
        {
            try
            {
                var usuario = await _context.Clientes.FindAsync(id);
                if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado" });

                if (!await _context.Roles.AnyAsync(r => r.IdRol == nuevoIdRol))
                    return BadRequest(new { mensaje = "El ID de Rol no es válido." });

                usuario.IdRol = nuevoIdRol;
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Rol actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al cambiar el rol", detalle = ex.Message });
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            try
            {
                var usuario = await _context.Clientes.FindAsync(id);
                if (usuario == null) return NotFound();

                _context.Clientes.Remove(usuario);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Usuario eliminado con éxito" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar", detalle = ex.Message });
            }
        }

        private static ClienteReadDto MapToReadDto(Cliente u)
        {
            return new ClienteReadDto
            {
                IdCliente = u.IdCliente,
                NombresCliente = u.NombresCliente,
                ApellidosCliente = u.ApellidosCliente,
                CorreoCliente = u.CorreoCliente,
                NombreRol = u.Rol?.NombreRol ?? "Cliente",
                FechaIngresoCliente = u.FechaIngresoCliente
            };
        }
    }
}