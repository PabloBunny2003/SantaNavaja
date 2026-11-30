using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Models;
using SantaNavaja.Data;

namespace SantaNavaja.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly SantaNavajaContext _context;

        // Inyección de dependencias
        public ServiciosController(SantaNavajaContext context)
        {
            _context = context;
        }

        // ========================================
        // READ: LISTADO, BÚSQUEDA Y FILTROS
        // ========================================

        // GET: Servicios
        public async Task<IActionResult> Index(
            string? buscar,
            string? estado)
        {
            var servicios = _context.Servicios
                .AsNoTracking()
                .AsQueryable();

            // Búsqueda por nombre o descripción
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                servicios = servicios.Where(s =>
                    s.Nombre.Contains(buscar) ||
                    (s.Descripcion != null &&
                     s.Descripcion.Contains(buscar)));
            }

            // Filtrar por estado
            switch (estado)
            {
                case "activos":
                    servicios = servicios.Where(s => s.Activo);
                    break;

                case "inactivos":
                    servicios = servicios.Where(s => !s.Activo);
                    break;

                default:
                    estado = "todos";
                    break;
            }

            // Conservar filtros seleccionados
            ViewData["Buscar"] = buscar;
            ViewData["Estado"] = estado;

            // Indicadores generales del catálogo
            ViewData["TotalServicios"] =
                await _context.Servicios.CountAsync();

            ViewData["ServiciosActivos"] =
                await _context.Servicios.CountAsync(s => s.Activo);

            ViewData["ServiciosInactivos"] =
                await _context.Servicios.CountAsync(s => !s.Activo);

            // Ordenar alfabéticamente
            return View(await servicios
                .OrderBy(s => s.Nombre)
                .ThenBy(s => s.IdServicio)
                .ToListAsync());
        }

        // ========================================
        // READ: DETALLES DEL SERVICIO
        // ========================================

        // GET: Servicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicio = await _context.Servicios
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null)
            {
                return NotFound();
            }

            return View(servicio);
        }

        // ========================================
        // CREATE: REGISTRAR SERVICIO
        // ========================================

        // GET: Servicios/Create
        public IActionResult Create()
        {
            return View(new Servicio
            {
                Activo = true
            });
        }

        // POST: Servicios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Descripcion,Precio,DuracionMinutos")]
            Servicio servicio)
        {
            if (!ModelState.IsValid)
            {
                return View(servicio);
            }

            try
            {
                // Los nuevos servicios estarán activos
                servicio.Activo = true;

                _context.Servicios.Add(servicio);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Servicio registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "No fue posible registrar el servicio.");
            }

            return View(servicio);
        }

        // ========================================
        // UPDATE: EDITAR SERVICIO
        // ========================================

        // GET: Servicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicio = await _context.Servicios
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null)
            {
                return NotFound();
            }

            return View(servicio);
        }

        // POST: Servicios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdServicio,Nombre,Descripcion,Precio,DuracionMinutos,Activo")]
            Servicio servicio)
        {
            if (id != servicio.IdServicio)
            {
                return NotFound();
            }

            var servicioExistente = await _context.Servicios
                .FindAsync(id);

            if (servicioExistente == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(servicio);
            }

            try
            {
                // Actualizar únicamente los campos permitidos
                servicioExistente.Nombre =
                    servicio.Nombre;

                servicioExistente.Descripcion =
                    servicio.Descripcion;

                servicioExistente.Precio =
                    servicio.Precio;

                servicioExistente.DuracionMinutos =
                    servicio.DuracionMinutos;

                servicioExistente.Activo =
                    servicio.Activo;

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Servicio actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ServicioExists(id))
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty,
                    "No fue posible actualizar el servicio.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Ocurrió un error al guardar los cambios.");
            }

            return View(servicio);
        }

        // ========================================
        // DELETE: ELIMINAR SERVICIO
        // ========================================

        // GET: Servicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicio = await _context.Servicios
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdServicio == id);

            if (servicio == null)
            {
                return NotFound();
            }

            return View(servicio);
        }

        // POST: Servicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicio = await _context.Servicios
                .FindAsync(id);

            if (servicio == null)
            {
                return NotFound();
            }

            // Verificar citas asociadas
            bool tieneCitas = await _context.Citas
                .AnyAsync(c => c.IdServicio == id);

            if (tieneCitas)
            {
                TempData["Error"] =
                    "No puedes eliminar un servicio con citas asociadas. " +
                    "Puedes desactivarlo desde la opción Editar.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Servicios.Remove(servicio);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Servicio eliminado correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No fue posible eliminar el servicio.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // MÉTODOS AUXILIARES
        // ========================================

        private async Task<bool> ServicioExists(int id)
        {
            return await _context.Servicios
                .AnyAsync(s => s.IdServicio == id);
        }
    }
}