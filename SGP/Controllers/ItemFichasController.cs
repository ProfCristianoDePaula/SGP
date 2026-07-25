
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGP.Models;
using SGP.Data;

public class ItemFichasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ItemFichasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ITEMFICHAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ItemFichas.ToListAsync());
    }

    // GET: ITEMFICHAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var itemficha = await _context.ItemFichas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (itemficha == null)
        {
            return NotFound();
        }

        return View(itemficha);
    }

    // GET: ITEMFICHAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ITEMFICHAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FichaId,Ficha,MaterialId,Material,CorId,Cor")] ItemFicha itemficha)
    {
        if (ModelState.IsValid)
        {
            _context.Add(itemficha);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(itemficha);
    }

    // GET: ITEMFICHAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var itemficha = await _context.ItemFichas.FindAsync(id);
        if (itemficha == null)
        {
            return NotFound();
        }
        return View(itemficha);
    }

    // POST: ITEMFICHAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FichaId,Ficha,MaterialId,Material,CorId,Cor")] ItemFicha itemficha)
    {
        if (id != itemficha.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(itemficha);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemFichaExists(itemficha.Id))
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
        return View(itemficha);
    }

    // GET: ITEMFICHAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var itemficha = await _context.ItemFichas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (itemficha == null)
        {
            return NotFound();
        }

        return View(itemficha);
    }

    // POST: ITEMFICHAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var itemficha = await _context.ItemFichas.FindAsync(id);
        if (itemficha != null)
        {
            _context.ItemFichas.Remove(itemficha);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ItemFichaExists(int? id)
    {
        return _context.ItemFichas.Any(e => e.Id == id);
    }
}
