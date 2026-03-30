using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Wprawka1.Models
{
    public class Projekt
    {
        public int ProjektId { get; set; }

        [Required]
        [MaxLength(150)]
        [Column(TypeName = "nvarchar(150)")]
        public string Nazwa { get; set; }

        [Required]
        [MaxLength(250)]
        [Column(TypeName = "nvarchar(250)")]
        public string Opis { get; set; }

        [Required]
        [Precision(18, 2)]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Budżet musi być nieujemny.")]
        public decimal Budzet { get; set; }

        [Required]
        public DateTime DataRozpoczecia { get; set; }

        public DateTime? DataZakonczenia { get; set; }
        public virtual ICollection<Pracownik>? Pracownicy { get; set; }
    }
}
