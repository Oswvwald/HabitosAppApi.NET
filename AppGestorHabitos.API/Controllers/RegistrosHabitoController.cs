using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.Entidades;
using AppGestorHabitos.API.DTOs;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegistrosController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Registros
        [HttpPost]
        public async Task<ActionResult> RegistrarCumplimiento(RegistroHabitoCreateDto dto)
        {
            try
            {
                // 1. Validaciones de Fecha (Regla de negocio básica)
                if (dto.DiaRegistro.Date > DateTime.Now.Date)
                    return BadRequest(new { mensaje = "No se permiten fechas futuras." });

                // 2. Búsqueda del hábito (con manejo de nulos)
                var habito = await _context.Habitos
                    .Include(h => h.FrecuenciaDias)
                    .Include(h => h.RegistrosHabitos)
                    .FirstOrDefaultAsync(h => h.IdHabito == dto.IdHabito);

                if (habito == null)
                    return NotFound(new { mensaje = "El hábito especificado no existe." });

                // 3. Validaciones de Frecuencia (Lógica de Negocio)
                // -----------------------------------------------------------

                // Caso: Personalizado (Verificar si el día int coincide con la tabla de la imagen)
                if (habito.IdTipoFrecuenciaHabito == 3)
                {
                    // --- CONVERSIÓN DE CALENDARIO ---
                    // .NET: Dom=0, Lun=1, Mar=2, Mie=3, Jue=4, Vie=5, Sab=6
                    // TUYO: Lun=0, Mar=1, Mie=2, Jue=3, Vie=4, Sab=5, Dom=6

                    int diaDotNet = (int)dto.DiaRegistro.DayOfWeek;

                    // Fórmula para convertir: Si es Domingo(0) pasa a ser 6, los demás restan 1
                    int diaTuyo = (diaDotNet == 0) ? 6 : diaDotNet - 1;

                    bool diaPermitido = habito.FrecuenciaDias.Any(d => d.DiaFrecuencia == diaTuyo);

                    if (!diaPermitido)
                        return BadRequest(new { mensaje = "Este hábito no está programado para el día de hoy según tu calendario personalizado." });
                }

                // Caso: Semanal (Verificar meta numérica)
                if (habito.IdTipoFrecuenciaHabito == 2)
                {
                    // Calculamos rango de la semana (Lunes a Domingo)
                    var inicioSemana = dto.DiaRegistro.AddDays(-(int)dto.DiaRegistro.DayOfWeek + (int)DayOfWeek.Monday).Date;
                    var finSemana = inicioSemana.AddDays(6).Date;

                    int realizados = habito.RegistrosHabitos
                        .Count(r => r.DiaRegistro.Date >= inicioSemana && r.DiaRegistro.Date <= finSemana && r.RegistroCumplido);

                    if (realizados >= habito.FrecuenciaSemanalObjetivo)
                        return BadRequest(new { mensaje = $"Límite semanal alcanzado ({habito.FrecuenciaSemanalObjetivo})." });
                }

                // 4. Mapeo y Guardado
                var nuevoRegistro = new RegistroHabito
                {
                    IdHabito = dto.IdHabito,
                    DiaRegistro = dto.DiaRegistro.Date,
                    RegistroCumplido = dto.RegistroCumplido
                };

                _context.RegistroHabitos.Add(nuevoRegistro);

                // 5. El Try-Catch para la persistencia
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Registro guardado correctamente." });
            }
            catch (DbUpdateException ex)
            {
                // Este catch atrapa errores de SQL, como la violación del Índice Único 
                // que definiste en el ModelBuilder (IdHabito + DiaRegistro)
                return Conflict(new
                {
                    mensaje = "Error de duplicidad: Ya existe un registro para este día.",
                    detalle = "La base de datos rechazó el registro por duplicidad."
                });
            }
            catch (Exception ex)
            {
                // Este catch atrapa cualquier otro error inesperado (nulos, fallos de red, etc.)
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno no controlado.",
                    detalle = ex.Message
                });
            }
        }

        // GET: api/Habitos/horario?idCliente=1&fecha=2026-04-12
        [HttpGet("horario")]
        public async Task<ActionResult> GetHorarioDia(int idCliente, DateTime fecha)
        {
            try
            {
                // 1. Convertir fecha al formato de tu DB (Lun=0 ... Dom=6)
                int diaDotNet = (int)fecha.DayOfWeek;
                int diaTuyo = (diaDotNet == 0) ? 6 : diaDotNet - 1;

                // 2. Obtener hábitos que deben realizarse hoy (Diarios y Personalizados)
                var habitosHoy = await _context.Habitos
                    .Include(h => h.FrecuenciaDias)
                    .Include(h => h.RegistrosHabitos)
                    .Where(h => h.IdCliente == idCliente && h.EstadoHabito)
                    .Where(h => h.IdTipoFrecuenciaHabito == 1 || // Diario
                               (h.IdTipoFrecuenciaHabito == 3 && h.FrecuenciaDias.Any(d => d.DiaFrecuencia == diaTuyo))) // Personalizado
                    .ToListAsync();

                // 3. Mapear a una respuesta limpia
                var agenda = habitosHoy.Select(h => new
                {
                    h.IdHabito,
                    h.NombreHabito,
                    h.DescripcionHabito,
                    // Verificamos si ya se registró cumplimiento para esta fecha específica
                    CompletadoHoy = h.RegistrosHabitos.Any(r => r.DiaRegistro.Date == fecha.Date && r.RegistroCumplido),
                    Tipo = h.IdTipoFrecuenciaHabito == 1 ? "Diario" : "Personalizado"
                });

                // 4. Obtener los hábitos SEMANALES aparte para que el Front los muestre en una lista lateral
                var semanales = await _context.Habitos
                    .Include(h => h.RegistrosHabitos)
                    .Where(h => h.IdCliente == idCliente && h.EstadoHabito && h.IdTipoFrecuenciaHabito == 2)
                    .ToListAsync();

                var agendaSemanales = semanales.Select(h => new {
                    h.IdHabito,
                    h.NombreHabito,
                    Meta = h.FrecuenciaSemanalObjetivo,
                    CompletadosEstaSemana = h.RegistrosHabitos.Count(r => r.RegistroCumplido &&
                        r.DiaRegistro >= fecha.AddDays(-(int)fecha.DayOfWeek + 1).Date) // Conteo simple de la semana actual
                });

                return Ok(new
                {
                    Fecha = fecha.ToShortDateString(),
                    DiaSemana = diaTuyo,
                    HabitosFijos = agenda,
                    HabitosSemanales = agendaSemanales
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al generar el horario", detalle = ex.Message });
            }
        }
    }
}