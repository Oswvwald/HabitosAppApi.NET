using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestorHabitos.Entidades
{
    public class Habito
    {
        [Key]
        public int IdHabito { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdTipoFrecuenciaHabito { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreHabito { get; set; } = string.Empty;

        public string? DescripcionHabito { get; set; }

        [Required]
        public DateTime FechaInicioHabito { get; set; }

        public DateTime? FechaFinHabito { get; set; }

        public DateTime? FechaEliminado { get; set; }

        public bool EstadoHabito { get; set; } = true;

        public int? FrecuenciaSemanalObjetivo { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public virtual Cliente Cliente { get; set; } = null!;

        [ForeignKey(nameof(IdTipoFrecuenciaHabito))]
        public virtual TipoFrecuenciaHabito TipoFrecuenciaHabito { get; set; } = null!;

        public virtual ICollection<FrecuenciaDiaHabito> FrecuenciaDias { get; set; } = new List<FrecuenciaDiaHabito>();
        public virtual ICollection<RegistroHabito> RegistrosHabitos { get; set; } = new List<RegistroHabito>();
    }
}
