using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestorHabitos.Entidades
{
    public class FrecuenciaDiaHabito
    {
        [Key]
        public int IdFrecuenciaDia { get; set; }

        [Required]
        public int IdHabito { get; set; }

        [Required]
        [Range(0, 6)]
        public int DiaFrecuencia { get; set; }

        [ForeignKey(nameof(IdHabito))]
        public virtual Habito Habito { get; set; } = null!;
    }
}
