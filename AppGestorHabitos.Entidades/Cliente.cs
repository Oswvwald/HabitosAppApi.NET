using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestorHabitos.Entidades
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required]
        public int IdRol { get; set; }

        [Required]
        [StringLength(100)]
        public string NombresCliente { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string CorreoCliente { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string ContraseniaCliente { get; set; } = string.Empty;

        [Required]
        public DateTime FechaIngresoCliente { get; set; } = DateTime.Now;

        [ForeignKey(nameof(IdRol))]
        public virtual Rol Rol { get; set; } = null!;

        public virtual ICollection<Habito> Habitos { get; set; } = new List<Habito>();
    }
}
