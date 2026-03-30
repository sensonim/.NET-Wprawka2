using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Wprawka1.Models
{
    public class Pracownik
    {
        public int PracownikId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        [MaxLength(50)]
        public string Imie { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(60)")]
        [MaxLength(60)]
        public string Nazwisko { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        [MaxLength(100)]
        public string Stanowisko { get; set; }


        [Required]
        [Column(TypeName = "decimal(12,2)")]
        [Precision(12, 2)]
        [Range(1, double.MaxValue, ErrorMessage = "Pensja musi być dodatnia.")]
        public decimal Pensja { get; set; }

        public int DepartamentId { get; set; }

        public virtual Departament? Departament { get; set; }

        public virtual ICollection<Projekt>? Projekty { get; set; }
    }
}
