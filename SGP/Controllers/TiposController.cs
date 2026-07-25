
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGP.Models;
using SGP.Data;

public class TiposController : Controller
{
    private readonly ApplicationDbContext _context;

    public TiposController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TIPOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Tipos.ToListAsync());
    }

    // GET: TIPOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipo = await _context.Tipos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tipo == null)
        {
            return NotFound();
        }

        return View(tipo);
    }

    // GET: TIPOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TIPOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome")] Tipo tipo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tipo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tipo);
    }

    // GET: TIPOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipo = await _context.Tipos.FindAsync(id);
        if (tipo == null)
        {
            return NotFound();
        }
        return View(tipo);
    }

    // POST: TIPOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome")] Tipo tipo)
    {
        if (id != tipo.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tipo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoExists(tipo.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tipo);
    }

    // GET: TIPOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tipo = await _context.Tipos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tipo == null)
        {
            return NotFound();
        }

        return View(tipo);
    }

    // POST: TIPOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tipo = await _context.Tipos.FindAsync(id);
        if (tipo != null)
        {
            _context.Tipos.Remove(tipo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TipoExists(int? id)
    {
        return _context.Tipos.Any(e => e.Id == id);
    }
}
