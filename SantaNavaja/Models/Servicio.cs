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

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 100000, ErrorMessage = "Ingresa un precio válido.")]
        [Display(Name = "Precio (MXN)")]
        public decimal Precio { get; set; }

        [Range(1, 480, ErrorMessage = "Ingresa una duración válida.")]
        [Display(Name = "Duración en minutos")]
        public int DuracionMinutos { get; set; }

        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();
    }
}
