using SantaNavaja.Models;

namespace SantaNavaja.ViewModels
{
    public class DashboardViewModel
    {
        // ========================================
        // INDICADORES DE CATÁLOGOS
        // ========================================

        public int TotalClientes { get; set; }

        public int TotalBarberos { get; set; }

        public int BarberosActivos { get; set; }

        public int TotalServicios { get; set; }

        public int ServiciosActivos { get; set; }

        // ========================================
        // INDICADORES DE RESERVACIONES
        // ========================================

        public int TotalCitas { get; set; }

        public int CitasHoy { get; set; }

        public int CitasPendientes { get; set; }

        public int CitasConfirmadas { get; set; }

        public int CitasCompletadas { get; set; }

        public int CitasCanceladas { get; set; }

        // ========================================
        // INDICADORES COMERCIALES
        // ========================================

        public decimal IngresosHoy { get; set; }

        public decimal IngresosMes { get; set; }

        public decimal TicketPromedio { get; set; }

        // ========================================
        // ACTIVIDAD DE LOS ÚLTIMOS 7 DÍAS
        // ========================================

        public List<ActividadDiariaViewModel>
            ActividadSemanal
        { get; set; }
            = new List<ActividadDiariaViewModel>();

        // ========================================
        // SERVICIOS MÁS SOLICITADOS
        // ========================================

        public List<ServicioPopularViewModel>
            ServiciosPopulares
        { get; set; }
            = new List<ServicioPopularViewModel>();

        // ========================================
        // PRÓXIMAS RESERVACIONES
        // ========================================

        public List<Cita> ProximasCitas { get; set; }
            = new List<Cita>();

        // ========================================
        // INDICADORES CALCULADOS
        // ========================================

        public decimal PorcentajeCompletadas =>
            TotalCitas == 0
                ? 0
                : Math.Round(
                    (decimal)CitasCompletadas /
                    TotalCitas * 100, 2);

        public decimal PorcentajeCanceladas =>
            TotalCitas == 0
                ? 0
                : Math.Round(
                    (decimal)CitasCanceladas /
                    TotalCitas * 100, 2);
    }

    // ========================================
    // VIEWMODEL: ACTIVIDAD DIARIA
    // ========================================

    public class ActividadDiariaViewModel
    {
        public DateTime Fecha { get; set; }

        public int TotalCitas { get; set; }

        public int CitasCompletadas { get; set; }

        public decimal Ingresos { get; set; }
    }

    // ========================================
    // VIEWMODEL: SERVICIO POPULAR
    // ========================================

    public class ServicioPopularViewModel
    {
        public int IdServicio { get; set; }

        public string NombreServicio { get; set; }
            = string.Empty;

        public int TotalCitas { get; set; }

        public decimal IngresosGenerados { get; set; }
    }
}