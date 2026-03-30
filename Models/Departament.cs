using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Wprawka1.Models
{
    public class Departament
    {
        public int DepartamentId { get; set; }

        [Required]
        [MaxLength(80)]
        [Column(TypeName = "nvarchar(80)")]
        public string Nazwa { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string Lokalizacja { get; set; }

        public virtual ICollection<Pracownik>? Pracownicy { get; set; }
    }
}
