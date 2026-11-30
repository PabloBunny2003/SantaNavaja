using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Models;
using SantaNavaja.Data;

namespace SantaNavaja.Controllers
{
    public class BarberosController : Controller
    {
        private readonly SantaNavajaContext _context;

        // Inyección de dependencias
        public BarberosController(SantaNavajaContext context)
        {
            _context = context;
        }

        // ========================================
        // READ: LISTADO, BÚSQUEDA Y FILTROS
        // ========================================

        // GET: Barberos
        public async Task<IActionResult> Index(
            string? buscar,
            string? estado)
        {
            var barberos = _context.Barberos
                .AsNoTracking()
                .AsQueryable();

            // Búsqueda por información del barbero
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                barberos = barberos.Where(b =>
                    b.Nombre.Contains(buscar) ||
                    b.Apellidos.Contains(buscar) ||
                    (b.Nombre + " " + b.Apellidos).Contains(buscar) ||
                    b.Especialidad.Contains(buscar) ||
                    b.Telefono.Contains(buscar));
            }

            // Filtrar por estado
            switch (estado)
            {
                case "activos":
                    barberos = barberos.Where(b => b.Activo);
                    break;

                case "inactivos":
                    barberos = barberos.Where(b => !b.Activo);
                    break;

                default:
                    estado = "todos";
                    break;
            }

            // Conservar los filtros seleccionados
            ViewData["Buscar"] = buscar;
            ViewData["Estado"] = estado;

            // Indicadores generales del personal
            ViewData["TotalBarberos"] =
                await _context.Barberos.CountAsync();

            ViewData["BarberosActivos"] =
                await _context.Barberos.CountAsync(b => b.Activo);

            ViewData["BarberosInactivos"] =
                await _context.Barberos.CountAsync(b => !b.Activo);

            // Ordenar alfabéticamente
            return View(await barberos
                .OrderBy(b => b.Apellidos)
                .ThenBy(b => b.Nombre)
                .ThenBy(b => b.IdBarbero)
                .ToListAsync());
        }

        // ========================================
        // READ: DETALLES DEL BARBERO
        // ========================================

        // GET: Barberos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barbero = await _context.Barberos
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.IdBarbero == id);

            if (barbero == null)
            {
                return NotFound();
            }

            return View(barbero);
        }

        // ========================================
        // CREATE: REGISTRAR BARBERO
        // ========================================

        // GET: Barberos/Create
        public IActionResult Create()
        {
            return View(new Barbero
            {
                Activo = true
            });
        }

        // POST: Barberos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Apellidos,Especialidad,Telefono,FechaContratacion")]
            Barbero barbero)
        {
            if (!ModelState.IsValid)
            {
                return View(barbero);
            }

            try
            {
                // Los nuevos barberos estarán activos
                barbero.Activo = true;

                _context.Barberos.Add(barbero);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Barbero registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "No fue posible registrar al barbero.");
            }

            return View(barbero);
        }

        // ========================================
        // UPDATE: EDITAR BARBERO
        // ========================================

        // GET: Barberos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barbero = await _context.Barberos
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.IdBarbero == id);

            if (barbero == null)
            {
                return NotFound();
            }

            return View(barbero);
        }

        // POST: Barberos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdBarbero,Nombre,Apellidos,Especialidad,Telefono,Activo,FechaContratacion")]
            Barbero barbero)
        {
            if (id != barbero.IdBarbero)
            {
                return NotFound();
            }

            var barberoExistente = await _context.Barberos
                .FindAsync(id);

            if (barberoExistente == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(barbero);
            }

            try
            {
                // Actualizar exclusivamente los campos permitidos
                barberoExistente.Nombre = barbero.Nombre;
                barberoExistente.Apellidos = barbero.Apellidos;
                barberoExistente.Especialidad = barbero.Especialidad;
                barberoExistente.Telefono = barbero.Telefono;
                barberoExistente.Activo = barbero.Activo;
                barberoExistente.FechaContratacion =
                    barbero.FechaContratacion;

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Barbero actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await BarberoExists(id))
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty,
                    "No fue posible actualizar al barbero.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Ocurrió un error al guardar los cambios.");
            }

            return View(barbero);
        }

        // ========================================
        // DELETE: ELIMINAR BARBERO
        // ========================================

        // GET: Barberos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var barbero = await _context.Barberos
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.IdBarbero == id);

            if (barbero == null)
            {
                return NotFound();
            }

            return View(barbero);
        }

        // POST: Barberos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var barbero = await _context.Barberos
                .FindAsync(id);

            if (barbero == null)
            {
                return NotFound();
            }

            // Verificar citas asociadas
            bool tieneCitas = await _context.Citas
                .AnyAsync(c => c.IdBarbero == id);

            if (tieneCitas)
            {
                TempData["Error"] =
                    "No puedes eliminar un barbero con citas asociadas. " +
                    "Puedes desactivarlo desde la opción Editar.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Barberos.Remove(barbero);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Barbero eliminado correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No fue posible eliminar al barbero.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // MÉTODOS AUXILIARES
        // ========================================

        private async Task<bool> BarberoExists(int id)
        {
            return await _context.Barberos
                .AnyAsync(b => b.IdBarbero == id);
        }
    }
}