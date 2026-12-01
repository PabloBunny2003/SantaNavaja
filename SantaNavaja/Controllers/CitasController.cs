using System.Data;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Data;
using SantaNavaja.Models;
using SantaNavaja.ViewModels;

namespace SantaNavaja.Controllers
{
    public class CitasController : Controller
    {
        private readonly SantaNavajaContext _context;

        private static readonly string[] EstadosPermitidos =
        {
            "Pendiente",
            "Confirmada",
            "Completada",
            "Cancelada"
        };

        public CitasController(SantaNavajaContext context)
        {
            _context = context;
        }

        // ========================================
        // READ: LISTADO, BÚSQUEDA Y FILTROS
        // ========================================

        // GET: Citas
        public async Task<IActionResult> Index(
            string? buscar,
            string? estado,
            DateTime? fecha,
            int? idBarbero)
        {
            var citas = ConsultarCitas();

            // Buscar por cliente, barbero o servicio
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                citas = citas.Where(c =>
                    (c.Cliente != null &&
                        (c.Cliente.Nombre + " " +
                         c.Cliente.Apellidos).Contains(buscar)) ||

                    (c.Barbero != null &&
                        (c.Barbero.Nombre + " " +
                         c.Barbero.Apellidos).Contains(buscar)) ||

                    (c.Servicio != null &&
                         c.Servicio.Nombre.Contains(buscar)));
            }

            // Filtrar por estado
            if (estado != null &&
                EstadosPermitidos.Contains(estado))
            {
                citas = citas.Where(c => c.Estado == estado);
            }
            else
            {
                estado = "todos";
            }

            // Filtrar por fecha
            if (fecha.HasValue)
            {
                var dia = fecha.Value.Date;

                citas = citas.Where(c =>
                    c.FechaHora.Date == dia);
            }

            // Filtrar por barbero
            if (idBarbero.HasValue && idBarbero.Value > 0)
            {
                citas = citas.Where(c =>
                    c.IdBarbero == idBarbero.Value);
            }

            // Conservar filtros
            ViewData["Buscar"] = buscar;
            ViewData["Estado"] = estado;
            ViewData["Fecha"] =
                fecha?.ToString("yyyy-MM-dd");

            ViewData["IdBarbero"] = idBarbero;

            // Indicadores generales
            var conteos = await _context.Citas
                .GroupBy(c => c.Estado)
                .Select(g => new
                {
                    Estado = g.Key,
                    Total = g.Count()
                })
                .ToDictionaryAsync(
                    g => g.Estado,
                    g => g.Total);

            ViewData["TotalCitas"] =
                conteos.Values.Sum();

            ViewData["CitasPendientes"] =
                conteos.GetValueOrDefault("Pendiente");

            ViewData["CitasConfirmadas"] =
                conteos.GetValueOrDefault("Confirmada");

            ViewData["CitasCompletadas"] =
                conteos.GetValueOrDefault("Completada");

            ViewData["CitasCanceladas"] =
                conteos.GetValueOrDefault("Cancelada");

            // Lista de barberos para el filtro
            var barberos = await _context.Barberos
                .AsNoTracking()
                .OrderBy(b => b.Apellidos)
                .ThenBy(b => b.Nombre)
                .Select(b => new
                {
                    b.IdBarbero,
                    NombreCompleto =
                        b.Nombre + " " + b.Apellidos
                })
                .ToListAsync();

            ViewData["Barberos"] = new SelectList(
                barberos,
                "IdBarbero",
                "NombreCompleto",
                idBarbero);

            return View(await citas
                .OrderByDescending(c => c.FechaHora)
                .ThenByDescending(c => c.IdCita)
                .ToListAsync());
        }

        // ========================================
        // READ: DETALLES DE LA CITA
        // ========================================

        // GET: Citas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await ConsultarCitas()
                .FirstOrDefaultAsync(c => c.IdCita == id);

            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        // ========================================
        // CREATE: REGISTRAR CITA
        // ========================================

        // GET: Citas/Create
        public async Task<IActionResult> Create()
        {
            var modelo = new CitasViewModel
            {
                Estado = "Pendiente",
                FechaHora = null
            };

            await CargarListasAsync(modelo);

            return View(modelo);
        }

        // POST: Citas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CitasViewModel modelo)
        {
            // Valores controlados por el servidor
            modelo.IdCita = 0;
            modelo.Estado = "Pendiente";

            ModelState.Remove(nameof(modelo.IdCita));
            ModelState.Remove(nameof(modelo.Estado));

            return await GuardarCitaAsync(modelo, null);
        }

        // ========================================
        // UPDATE: EDITAR CITA
        // ========================================

        // GET: Citas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCita == id);

            if (cita == null)
            {
                return NotFound();
            }

            var modelo = new CitasViewModel
            {
                IdCita = cita.IdCita,
                IdCliente = cita.IdCliente,
                IdBarbero = cita.IdBarbero,
                IdServicio = cita.IdServicio,
                FechaHora = cita.FechaHora,
                Estado = cita.Estado,
                Observaciones = cita.Observaciones,
                PrecioAcordado = cita.PrecioAcordado,
                DuracionAcordada = cita.DuracionAcordada
            };

            await CargarListasAsync(modelo, cita);

            return View(modelo);
        }

        // POST: Citas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            CitasViewModel modelo)
        {
            if (id <= 0 || id != modelo.IdCita)
            {
                return NotFound();
            }

            return await GuardarCitaAsync(modelo, id);
        }

        // ========================================
        // DELETE: ELIMINAR CITA
        // ========================================

        // GET: Citas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await ConsultarCitas()
                .FirstOrDefaultAsync(c => c.IdCita == id);

            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        // POST: Citas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            [FromRoute] int id)
        {
            var cita = await _context.Citas.FindAsync(id);

            if (cita == null)
            {
                return NotFound();
            }

            try
            {
                _context.Citas.Remove(cita);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Cita eliminada correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No fue posible eliminar la cita.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // MÉTODO AUXILIAR: CONSULTAR RELACIONES
        // ========================================

        private IQueryable<Cita> ConsultarCitas()
        {
            return _context.Citas
                .AsNoTracking()
                .Include(c => c.Cliente)
                .Include(c => c.Barbero)
                .Include(c => c.Servicio);
        }

        // ========================================
        // MÉTODO AUXILIAR: GUARDAR CITA
        // ========================================

        private async Task<IActionResult> GuardarCitaAsync(
            CitasViewModel modelo,
            int? id)
        {
            string vista = id.HasValue
                ? "Edit"
                : "Create";

            try
            {
                // La validación y el guardado se ejecutan
                // dentro de la misma transacción.
                await using var transaccion =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                Cita? citaExistente = null;

                if (id.HasValue)
                {
                    citaExistente = await _context.Citas
                        .FindAsync(id.Value);

                    if (citaExistente == null)
                    {
                        return NotFound();
                    }
                }

                if (ModelState.IsValid)
                {
                    await ValidarYGuardarAsync(
                        modelo,
                        citaExistente);

                    if (ModelState.IsValid)
                    {
                        await transaccion.CommitAsync();

                        TempData["Success"] = id.HasValue
                            ? "Cita actualizada correctamente."
                            : "Cita registrada correctamente.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                // No se confirmará la transacción si
                // alguna validación no se cumple.
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La cita fue modificada o eliminada. " +
                    "Verifica los datos e inténtalo nuevamente.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible guardar la cita. " +
                    "Verifica la disponibilidad e inténtalo nuevamente.");
            }
            catch (SqlException ex)
                when (ex.Number is 1205 or 1222)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Se produjo un conflicto de acceso simultáneo. " +
                    "Intenta guardar la cita nuevamente.");
            }

            // Recuperar datos después de finalizar
            // o revertir la transacción.
            _context.ChangeTracker.Clear();

            Cita? citaActual = null;

            if (id.HasValue)
            {
                citaActual = await _context.Citas
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.IdCita == id.Value);

                if (citaActual == null)
                {
                    return NotFound();
                }
            }

            // Reconstruir listas si existe algún error
            await CargarListasAsync(modelo, citaActual);

            return View(vista, modelo);
        }

        // ========================================
        // MÉTODO AUXILIAR: REGLAS DE NEGOCIO
        // ========================================

        private async Task ValidarYGuardarAsync(
            CitasViewModel modelo,
            Cita? citaExistente)
        {
            if (!modelo.FechaHora.HasValue)
            {
                ModelState.AddModelError(
                    nameof(modelo.FechaHora),
                    "Selecciona una fecha y hora.");

                return;
            }

            DateTime inicio = modelo.FechaHora.Value;

            bool esNueva = citaExistente == null;

            bool cambioAgenda =
                citaExistente == null ||
                citaExistente.IdBarbero != modelo.IdBarbero ||
                citaExistente.IdServicio != modelo.IdServicio ||
                citaExistente.FechaHora != inicio;

            bool cambioDatos =
                cambioAgenda ||
                citaExistente == null ||
                citaExistente.IdCliente != modelo.IdCliente;

            // ====================================
            // Validar transición de estado
            // ====================================

            if (citaExistente != null)
            {
                if (!EstadosDisponibles(citaExistente.Estado)
                    .Contains(modelo.Estado))
                {
                    ModelState.AddModelError(
                        nameof(modelo.Estado),
                        "La transición de estado no está permitida.");
                }

                bool estadoFinal =
                    EsEstadoFinal(citaExistente.Estado) ||
                    EsEstadoFinal(modelo.Estado);

                if (estadoFinal && cambioDatos)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "No puedes modificar los datos de la " +
                        "reservación al completar o cancelar una cita, " +
                        "ni después de finalizarla.");
                }
            }

            // ====================================
            // Validar fecha y hora
            // ====================================

            if (cambioAgenda && inicio < DateTime.Now)
            {
                ModelState.AddModelError(
                    nameof(modelo.FechaHora),
                    "La fecha y hora deben ser futuras " +
                    "para una nueva cita o reprogramación.");
            }

            // ====================================
            // Validar cliente
            // ====================================

            bool clienteValido = await _context.Clientes
                .AnyAsync(c =>
                    c.IdCliente == modelo.IdCliente);

            if (!clienteValido)
            {
                ModelState.AddModelError(
                    nameof(modelo.IdCliente),
                    "El cliente seleccionado no existe.");
            }

            // ====================================
            // Validar barbero
            // ====================================

            bool barberoValido = await _context.Barberos
                .AnyAsync(b =>
                    b.IdBarbero == modelo.IdBarbero &&
                    (!cambioAgenda || b.Activo));

            if (!barberoValido)
            {
                ModelState.AddModelError(
                    nameof(modelo.IdBarbero),
                    "El barbero no existe o no está activo " +
                    "para esta reservación.");
            }

            // ====================================
            // Validar servicio
            // ====================================

            var servicio = await _context.Servicios
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.IdServicio == modelo.IdServicio);

            if (servicio == null ||
                (cambioAgenda && !servicio.Activo))
            {
                ModelState.AddModelError(
                    nameof(modelo.IdServicio),
                    "El servicio no existe o no está disponible.");
            }

            if (!ModelState.IsValid || servicio == null)
            {
                return;
            }

            // ====================================
            // Asignar valores comerciales
            // ====================================

            bool cambioServicio =
                citaExistente == null ||
                citaExistente.IdServicio != modelo.IdServicio;

            decimal precio = cambioServicio
                ? servicio.Precio
                : citaExistente!.PrecioAcordado;

            int duracion = cambioServicio
                ? servicio.DuracionMinutos
                : citaExistente!.DuracionAcordada;

            if (precio < 0 || precio > 99999999.99m ||
                duracion <= 0)
            {
                ModelState.AddModelError(
                    nameof(modelo.IdServicio),
                    "El precio o duración del servicio no son válidos.");

                return;
            }

            // Evitar desbordamientos al calcular el horario
            if (inicio > DateTime.MaxValue.AddMinutes(-duracion))
            {
                ModelState.AddModelError(
                    nameof(modelo.FechaHora),
                    "La fecha de finalización no es válida.");

                return;
            }

            DateTime fin = inicio.AddMinutes(duracion);
            // ====================================
            // Validar finalización temporal
            // ====================================

            if (citaExistente != null &&
                citaExistente.Estado == "Confirmada" &&
                modelo.Estado == "Completada" &&
                DateTime.Now < fin)
            {
                ModelState.AddModelError(
                    nameof(modelo.Estado),
                    "No puedes completar la cita antes de " +
                    "su finalización programada: " +
                    fin.ToString("dd/MM/yyyy HH:mm") + ".");

                return;
            }

            // ====================================
            // Validar disponibilidad del barbero
            // ====================================

            if (cambioAgenda &&
                modelo.Estado != "Cancelada")
            {
                bool conflicto = await ExisteConflictoAsync(
                    modelo.IdBarbero,
                    inicio,
                    fin,
                    citaExistente?.IdCita ?? 0);

                if (conflicto)
                {
                    ModelState.AddModelError(
                        nameof(modelo.FechaHora),
                        "El barbero tiene otra cita durante " +
                        "el horario seleccionado.");

                    return;
                }
            }

            // ====================================
            // Mapear ViewModel a la entidad
            // ====================================

            var cita = citaExistente ?? new Cita();

            cita.IdCliente = modelo.IdCliente;
            cita.IdBarbero = modelo.IdBarbero;
            cita.IdServicio = modelo.IdServicio;
            cita.FechaHora = inicio;
            cita.Estado = modelo.Estado;
            cita.Observaciones = modelo.Observaciones;

            cita.PrecioAcordado = precio;
            cita.DuracionAcordada = duracion;

            if (esNueva)
            {
                _context.Citas.Add(cita);
            }

            // FechaRegistro se genera en SQL Server
            // y se conserva al editar.

            await _context.SaveChangesAsync();
        }

        // ========================================
        // MÉTODO AUXILIAR: CONFLICTOS DE HORARIO
        // ========================================

        private async Task<bool> ExisteConflictoAsync(
            int idBarbero,
            DateTime inicio,
            DateTime fin,
            int idCitaActual)
        {
            return await _context.Citas.AnyAsync(c =>
                c.IdBarbero == idBarbero &&
                c.IdCita != idCitaActual &&
                c.Estado != "Cancelada" &&
                c.FechaHora < fin &&
                c.FechaHora.AddMinutes(
                    c.DuracionAcordada) > inicio);
        }

        // ========================================
        // MÉTODO AUXILIAR: ESTADOS DE LA CITA
        // ========================================

        private static bool EsEstadoFinal(string estado)
        {
            return estado is "Completada" or "Cancelada";
        }

        private static string[] EstadosDisponibles(
            string estado)
        {
            return estado switch
            {
                "Pendiente" => new[]
                {
                    "Pendiente",
                    "Confirmada",
                    "Cancelada"
                },

                "Confirmada" => new[]
                {
                    "Confirmada",
                    "Completada",
                    "Cancelada"
                },

                "Completada" => new[]
                {
                    "Completada"
                },

                "Cancelada" => new[]
                {
                    "Cancelada"
                },

                _ => Array.Empty<string>()
            };
        }

        // ========================================
        // MÉTODO AUXILIAR: LISTAS DESPLEGABLES
        // ========================================

        private async Task CargarListasAsync(
            CitasViewModel modelo,
            Cita? citaExistente = null)
        {
            int idBarberoActual =
                citaExistente?.IdBarbero ?? 0;

            int idServicioActual =
                citaExistente?.IdServicio ?? 0;

            var cultura =
                CultureInfo.GetCultureInfo("es-MX");

            // Clientes
            var clientes = await _context.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombre)
                .ToListAsync();

            modelo.Clientes = clientes.Select(c =>
                new SelectListItem
                {
                    Value = c.IdCliente.ToString(),
                    Text = c.Nombre + " " + c.Apellidos
                }).ToList();

            // Barberos activos y barbero actual
            var barberos = await _context.Barberos
                .AsNoTracking()
                .Where(b =>
                    b.Activo ||
                    b.IdBarbero == idBarberoActual)
                .OrderBy(b => b.Apellidos)
                .ThenBy(b => b.Nombre)
                .ToListAsync();

            modelo.Barberos = barberos.Select(b =>
                new SelectListItem
                {
                    Value = b.IdBarbero.ToString(),
                    Text = b.Nombre + " " + b.Apellidos +
                        (b.Activo ? "" : " (Inactivo)")
                }).ToList();

            // Servicios activos y servicio actual
            var servicios = await _context.Servicios
                .AsNoTracking()
                .Where(s =>
                    s.Activo ||
                    s.IdServicio == idServicioActual)
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            modelo.Servicios = servicios.Select(s =>
            {
                bool conservarValores =
                    citaExistente != null &&
                    s.IdServicio == citaExistente.IdServicio;

                decimal precio = conservarValores
                    ? citaExistente!.PrecioAcordado
                    : s.Precio;

                int duracion = conservarValores
                    ? citaExistente!.DuracionAcordada
                    : s.DuracionMinutos;

                return new SelectListItem
                {
                    Value = s.IdServicio.ToString(),

                    Text = s.Nombre + " - " +
                        precio.ToString("C2", cultura) +
                        " MXN - " +
                        duracion + " min" +
                        (s.Activo ? "" : " (Inactivo)")
                };
            }).ToList();

            // Estados permitidos
            var estados = citaExistente == null
                ? new[] { "Pendiente" }
                : EstadosDisponibles(citaExistente.Estado);

            modelo.Estados = estados.Select(e =>
                new SelectListItem
                {
                    Value = e,
                    Text = e
                }).ToList();

            // Recuperar precio y duración para la vista
            if (citaExistente != null &&
                citaExistente.IdServicio == modelo.IdServicio)
            {
                modelo.PrecioAcordado =
                    citaExistente.PrecioAcordado;

                modelo.DuracionAcordada =
                    citaExistente.DuracionAcordada;
            }
            else
            {
                var servicioSeleccionado = servicios
                    .FirstOrDefault(s =>
                        s.IdServicio == modelo.IdServicio);

                modelo.PrecioAcordado =
                    servicioSeleccionado?.Precio ?? 0;

                modelo.DuracionAcordada =
                    servicioSeleccionado?.DuracionMinutos ?? 0;
            }
        }
    }
}