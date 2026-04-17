using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestorHabitos.Entidades
{
    public class RegistroHabito
    {
        [Key]
        public int IdRegistroHabito { get; set; }

        [Required]
        public int IdHabito { get; set; }

        [Required]
        public DateTime DiaRegistro { get; set; }

        [Required]
        public bool RegistroCumplido { get; set; }

        [ForeignKey(nameof(IdHabito))]
        public virtual Habito Habito { get; set; } = null!;
    }
}
