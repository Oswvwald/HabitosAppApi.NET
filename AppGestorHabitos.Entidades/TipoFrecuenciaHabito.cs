using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestorHabitos.Entidades
{
    public class TipoFrecuenciaHabito
    {
        [Key]
        public int IdTipoFrecuenciaHabito { get; set; }

        [Required]
        [StringLength(20)]
        public string NombreFrecuencia { get; set; } = string.Empty;

        public virtual ICollection<Habito> Habitos { get; set; } = new List<Habito>();
    }
}
