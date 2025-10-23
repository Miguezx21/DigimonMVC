using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DigimonMVC.Models
{
    public class Ataque
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreAtaque { get; set; }
        [Required]
        public string tipoAtaque { get; set; }
        [Range(0, 100)]
        public int PoderBase { get; set; }
        [Required]
        public int DigimonId { get; set; }
        public virtual ICollection<Digimon> Digimons { get; set; }

    }
}