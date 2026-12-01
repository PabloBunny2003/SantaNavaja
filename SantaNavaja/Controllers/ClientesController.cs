using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SantaNavaja.Models;
using SantaNavaja.Data;

namespace SantaNavaja.Controllers
{
    public class ClientesController : Controller
    {
        private readonly SantaNavajaContext _context;
        public ClientesController(SantaNavajaContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string? buscar)
        {
            var clientes = _context.Clientes
                .AsNoTracking()
                .AsQueryable();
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
            ViewData["Buscar"] = buscar;
            return View(await clientes
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombre)
                .ThenBy(c => c.IdCliente)
                .ToListAsync());
        }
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
        public IActionResult Create()
        {
            return View();
        }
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
            cliente.FechaRegistro =
                clienteExistente.FechaRegistro;

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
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
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }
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

        private async Task<bool> ClienteExists(int id)
        {
            return await _context.Clientes
                .AnyAsync(c => c.IdCliente == id);
        }
    }
}