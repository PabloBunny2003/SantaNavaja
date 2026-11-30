using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Models;
using SantaNavaja.Data;

namespace SantaNavaja.Controllers
{
    public class ClientesController : Controller
    {
        private readonly SantaNavajaContext _context;

        // Inyección de dependencias
        public ClientesController(SantaNavajaContext context)
        {
            _context = context;
        }

        // ========================================
        // READ: LISTADO Y BÚSQUEDA DE CLIENTES
        // ========================================

        // GET: Clientes
        public async Task<IActionResult> Index(string? buscar)
        {
            var clientes = _context.Clientes
                .AsNoTracking()
                .AsQueryable();

            // Filtrar clientes
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                clientes = clientes.Where(c =>
                    c.Nombre.Contains(buscar) ||
                    c.Apellidos.Contains(buscar) ||
                    (c.Nombre + " " + c.Apellidos).Contains(buscar) ||
                    c.Telefono.Contains(buscar) ||
                    (c.Correo != null && c.Correo.Contains(buscar)));
            }

            // Conservar el texto de búsqueda
            ViewData["Buscar"] = buscar;

            // Ordenar alfabéticamente
            return View(await clientes
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombre)
                .ThenBy(c => c.IdCliente)
                .ToListAsync());
        }

        // ========================================
        // READ: DETALLES DEL CLIENTE
        // ========================================

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // ========================================
        // CREATE: REGISTRAR CLIENTE
        // ========================================

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Apellidos,Telefono,Correo")]
            Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                // SQL Server genera el ID y la fecha de registro
                _context.Clientes.Add(cliente);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Cliente registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "No fue posible registrar al cliente.");
            }

            return View(cliente);
        }

        // ========================================
        // UPDATE: EDITAR CLIENTE
        // ========================================

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdCliente,Nombre,Apellidos,Telefono,Correo")]
            Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return NotFound();
            }

            var clienteExistente = await _context.Clientes
                .FindAsync(id);

            if (clienteExistente == null)
            {
                return NotFound();
            }

            // Conservar la fecha original para la vista
            cliente.FechaRegistro =
                clienteExistente.FechaRegistro;

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                // Actualizar exclusivamente campos permitidos
                clienteExistente.Nombre = cliente.Nombre;
                clienteExistente.Apellidos = cliente.Apellidos;
                clienteExistente.Telefono = cliente.Telefono;
                clienteExistente.Correo = cliente.Correo;

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Cliente actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ClienteExists(id))
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty,
                    "No fue posible actualizar el cliente.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Ocurrió un error al guardar los cambios.");
            }

            return View(cliente);
        }

        // ========================================
        // DELETE: ELIMINAR CLIENTE
        // ========================================

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            // Verificar si tiene citas asociadas
            bool tieneCitas = await _context.Citas
                .AnyAsync(c => c.IdCliente == id);

            if (tieneCitas)
            {
                TempData["Error"] =
                    "No puedes eliminar un cliente que tiene citas asociadas.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Clientes.Remove(cliente);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Cliente eliminado correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No fue posible eliminar al cliente.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ========================================
        // MÉTODOS AUXILIARES
        // ========================================

        private async Task<bool> ClienteExists(int id)
        {
            return await _context.Clientes
                .AnyAsync(c => c.IdCliente == id);
        }
    }
}