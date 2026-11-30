using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SantaNavaja.Models
{
    [Table("Citas")]
    public class Cita
    {
        [Key]
        public int IdCita { get; set; }

        [ForeignKey(nameof(Cliente))]
        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un cliente.")]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(Barbero))]
        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un barbero.")]
        [Display(Name = "Barbero")]
        public int IdBarbero { get; set; }

        [ForeignKey(nameof(Servicio))]
        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un servicio.")]
        [Display(Name = "Servicio")]
        public int IdServicio { get; set; }

        [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaHora { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(20)]
        [RegularExpression(
            "^(Pendiente|Confirmada|Completada|Cancelada)$",
            ErrorMessage = "Selecciona un estado válido.")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(250)]
        public string? Observaciones { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 99999999.99)]
        [Display(Name = "Precio acordado (MXN)")]
        public decimal PrecioAcordado { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Duración acordada en minutos")]
        public int DuracionAcordada { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; }

        // Propiedades de navegación
        public Cliente? Cliente { get; set; }

        public Barbero? Barbero { get; set; }

        public Servicio? Servicio { get; set; }
    }
}