using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SantaNavaja.Models
{
    [Table("Barberos")]
    public class Barbero
    {
        [Key]
        public int IdBarbero { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(15)]
        [Column(TypeName = "varchar(15)")]
        [Phone(ErrorMessage = "Ingresa un teléfono válido.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Display(Name = "Barbero activo")]
        public bool Activo { get; set; } = true;

        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        [Display(Name = "Fecha de contratación")]
        public DateOnly? FechaContratacion { get; set; }

        // Propiedad de navegación
        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();
    }
}