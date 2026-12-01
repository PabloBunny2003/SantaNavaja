using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Data;
using SantaNavaja.Models;
using SantaNavaja.ViewModels;

namespace SantaNavaja.Controllers
{
    public class HomeController : Controller
    {
        private readonly SantaNavajaContext _context;

        public HomeController(SantaNavajaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ahora = DateTime.Now;

            var hoy = ahora.Date;
            var manana = hoy.AddDays(1);

            var inicioMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            var finMes = inicioMes.AddMonths(1);

            var inicioSemana = hoy.AddDays(-6);

            var modelo = new DashboardViewModel();

            modelo.TotalClientes = await _context.Clientes
                .CountAsync();

            modelo.TotalBarberos = await _context.Barberos
                .CountAsync();

            modelo.BarberosActivos = await _context.Barberos
                .CountAsync(b => b.Activo);

            modelo.TotalServicios = await _context.Servicios
                .CountAsync();

            modelo.ServiciosActivos = await _context.Servicios
                .CountAsync(s => s.Activo);

            var citas = _context.Citas.AsNoTracking();

            var conteos = await citas
                .GroupBy(c => c.Estado)
                .Select(g => new
                {
                    Estado = g.Key,
                    Total = g.Count()
                })
                .ToDictionaryAsync(
                    g => g.Estado,
                    g => g.Total);

            modelo.TotalCitas = conteos.Values.Sum();

            modelo.CitasPendientes =
                conteos.GetValueOrDefault("Pendiente");

            modelo.CitasConfirmadas =
                conteos.GetValueOrDefault("Confirmada");

            modelo.CitasCompletadas =
                conteos.GetValueOrDefault("Completada");

            modelo.CitasCanceladas =
                conteos.GetValueOrDefault("Cancelada");

            modelo.CitasHoy = await citas
                .CountAsync(c =>
                    c.FechaHora >= hoy &&
                    c.FechaHora < manana &&
                    c.Estado != "Cancelada");

            var citasCompletadas = citas
                .Where(c => c.Estado == "Completada");
            modelo.IngresosHoy = await citasCompletadas
                .Where(c =>
                    c.FechaHora >= hoy &&
                    c.FechaHora < manana)
                .SumAsync(c => (decimal?)c.PrecioAcordado)
                ?? 0m;
            var citasCompletadasMes = citasCompletadas
                .Where(c =>
                    c.FechaHora >= inicioMes &&
                    c.FechaHora < finMes);
            modelo.IngresosMes = await citasCompletadasMes
                .SumAsync(c => (decimal?)c.PrecioAcordado)
                ?? 0m;
            var totalCompletadasMes =
                await citasCompletadasMes.CountAsync();
            modelo.TicketPromedio =
                totalCompletadasMes > 0
                    ? Math.Round(
                        modelo.IngresosMes /
                        totalCompletadasMes, 2)
                    : 0m;

            var actividad = await citas
                .Where(c =>
                    c.FechaHora >= inicioSemana &&
                    c.FechaHora < manana &&
                    c.Estado != "Cancelada")
                .GroupBy(c => c.FechaHora.Date)
                .Select(g => new ActividadDiariaViewModel
                {
                    Fecha = g.Key,

                    TotalCitas = g.Count(),

                    CitasCompletadas = g.Count(c =>
                        c.Estado == "Completada"),

                    Ingresos = g.Sum(c =>
                        c.Estado == "Completada"
                            ? c.PrecioAcordado
                            : 0m)
                })
                .ToListAsync();
            var actividadPorFecha = actividad
                .ToDictionary(a => a.Fecha.Date);

            modelo.ActividadSemanal = Enumerable
                .Range(0, 7)
                .Select(i =>
                {
                    var fecha = inicioSemana.AddDays(i);

                    return actividadPorFecha
                        .GetValueOrDefault(fecha)
                        ?? new ActividadDiariaViewModel
                        {
                            Fecha = fecha,
                            TotalCitas = 0,
                            CitasCompletadas = 0,
                            Ingresos = 0m
                        };
                })
                .ToList();

            modelo.ServiciosPopulares = await citas
                .Where(c =>
                    c.Estado != "Cancelada" &&
                    c.Servicio != null)
                .GroupBy(c => new
                {
                    c.IdServicio,
                    NombreServicio = c.Servicio!.Nombre
                })
                .Select(g => new ServicioPopularViewModel
                {
                    IdServicio = g.Key.IdServicio,

                    NombreServicio =
                        g.Key.NombreServicio,

                    TotalCitas = g.Count(),

                    IngresosGenerados = g.Sum(c =>
                        c.Estado == "Completada"
                            ? c.PrecioAcordado
                            : 0m)
                })
                .OrderByDescending(s => s.TotalCitas)
                .ThenBy(s => s.NombreServicio)
                .ThenBy(s => s.IdServicio)
                .Take(5)
                .ToListAsync();

            modelo.ProximasCitas = await citas
                .Include(c => c.Cliente)
                .Include(c => c.Barbero)
                .Include(c => c.Servicio)
                .Where(c =>
                    c.FechaHora >= ahora &&
                    (c.Estado == "Pendiente" ||
                     c.Estado == "Confirmada"))
                .OrderBy(c => c.FechaHora)
                .ThenBy(c => c.IdCita)
                .Take(5)
                .ToListAsync();
            return View(modelo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}