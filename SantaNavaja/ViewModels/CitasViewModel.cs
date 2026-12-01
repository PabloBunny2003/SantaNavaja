using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SantaNavaja.ViewModels
{
    public class CitasViewModel
    {
        // ========================================
        // IDENTIFICADOR
        // ========================================

        public int IdCita { get; set; }

        // ========================================
        // RELACIONES
        // ========================================

        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un cliente.")]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un barbero.")]
        [Display(Name = "Barbero")]
        public int IdBarbero { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Selecciona un servicio.")]
        [Display(Name = "Servicio")]
        public int IdServicio { get; set; }

        // ========================================
        // INFORMACIÓN DE LA RESERVACIÓN
        // ========================================

        [Required(ErrorMessage =
            "Selecciona la fecha y hora de la cita.")]
        [Display(Name = "Fecha y hora")]
        public DateTime? FechaHora { get; set; }

        [Required(ErrorMessage =
            "Selecciona el estado de la cita.")]
        [StringLength(20)]
        [RegularExpression(
            "^(Pendiente|Confirmada|Completada|Cancelada)$",
            ErrorMessage = "Selecciona un estado válido.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(250,
            ErrorMessage =
            "Las observaciones no pueden superar los 250 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        // ========================================
        // INFORMACIÓN COMERCIAL DE SOLO LECTURA
        // ========================================

        [BindNever]
        [ValidateNever]
        [Display(Name = "Precio acordado (MXN)")]
        public decimal PrecioAcordado { get; set; }

        [BindNever]
        [ValidateNever]
        [Display(Name = "Duración acordada en minutos")]
        public int DuracionAcordada { get; set; }

        // ========================================
        // LISTAS DESPLEGABLES
        // ========================================

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Clientes { get; set; }
            = new List<SelectListItem>();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Barberos { get; set; }
            = new List<SelectListItem>();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Servicios { get; set; }
            = new List<SelectListItem>();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Estados { get; set; }
            = new List<SelectListItem>();
    }
}