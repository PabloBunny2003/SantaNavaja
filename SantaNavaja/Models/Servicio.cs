using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SantaNavaja.Models
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        public int IdServicio { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 99999999.99,
            ErrorMessage = "Ingresa un precio válido.")]
        [Display(Name = "Precio (MXN)")]
        public decimal Precio { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La duración debe ser mayor que cero.")]
        [Display(Name = "Duración en minutos")]
        public int DuracionMinutos { get; set; }

        [Display(Name = "Servicio activo")]
        public bool Activo { get; set; } = true;

        // Propiedad de navegación
        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();
    }
}