using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGP.Models;
using SGP.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

public class FichasController : Controller
{
    private readonly ApplicationDbContext _context;

    public FichasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: FICHAS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Fichas.ToListAsync());
    }

    // GET: FICHAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ficha = await _context.Fichas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (ficha == null)
        {
            return NotFound();
        }

        return View(ficha);
    }

    // GET: FICHAS/Create
    public IActionResult Create()
    {
        var clientes = _context.Clientes.ToList();
        ViewBag.ClienteId = new SelectList(clientes, "Id", "Nome");

        var tipos = _context.Tipos.ToList();
        ViewBag.TipoId = new SelectList(tipos, "Id", "Nome");

        var materiais = _context.Materiais.ToList();
        ViewBag.MaterialId = new SelectList(materiais, "Id", "Nome");

        var cores = _context.Cores.ToList();
        ViewBag.CorId = new SelectList(cores, "Id", "Nome");


        return View();
    }

    // POST: FICHAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Pedido,NrFicha,Referencia,Pares,ClienteId,Cliente,TipoId,Tipo,ValorUnitario,ValorTotal,DataEntrada,DataEntrega,Observacoes")] Ficha ficha, string? MateriaisIds, string? CoresIds)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ficha);

            // Verificar se MateriaisIds e CoresIds receberam conteudos
            // Se sim, transformar os dois em vetor de Indices do contexto Materias e Cores, respectivamentes,fazer um laço percorrendo todos os itens e adicionado um ItemFicha para cada um passando o Id da ficha gerada agora e os Is recebidos de MateriasId e CoresId
            if (!string.IsNullOrEmpty(MateriaisIds) && !string.IsNullOrEmpty(CoresIds))
            {
                var materiaisIdsArray = MateriaisIds.Split(',').Select(int.Parse).ToArray();
                var coresIdsArray = CoresIds.Split(',').Select(int.Parse).ToArray();

                var combinacoes = materiaisIdsArray
                    .Zip(coresIdsArray, (material, cor) => new { MaterialId = material, CorId = cor })
                    .ToList();

                foreach (var item in combinacoes)
                {
                    var itemFicha = new ItemFicha
                    {
                        FichaId = ficha.Id,
                        MaterialId = item.MaterialId,
                        CorId = item.CorId
                    };
                    _context.ItemFichas.Add(itemFicha);
                }
            }

            var clientes = _context.Clientes.ToList();
            ViewBag.ClienteId = new SelectList(clientes, "Id", "Nome");

            var tipos = _context.Tipos.ToList();
            ViewBag.TipoId = new SelectList(tipos, "Id", "Nome");

            var materiais = _context.Materiais.ToList();
            ViewBag.MaterialId = new SelectList(materiais, "Id", "Nome");

            var cores = _context.Cores.ToList();
            ViewBag.CorId = new SelectList(cores, "Id", "Nome");


            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        return View(ficha);
    }

    // GET: FICHAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ficha = await _context.Fichas.FindAsync(id);
        if (ficha == null)
        {
            return NotFound();
        }
        return View(ficha);
    }

    // POST: FICHAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Pedido,NrFicha,Referencia,Pares,ClienteId,Cliente,TipoId,Tipo,ValorUnitario,ValorTotal,DataEntrada,DataEntrega,Observacoes")] Ficha ficha)
    {
        if (id != ficha.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ficha);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FichaExists(ficha.Id))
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
        return View(ficha);
    }

    // GET: FICHAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ficha = await _context.Fichas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (ficha == null)
        {
            return NotFound();
        }

        return View(ficha);
    }

    // POST: FICHAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var ficha = await _context.Fichas.FindAsync(id);
        if (ficha != null)
        {
            _context.Fichas.Remove(ficha);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FichaExists(int? id)
    {
        return _context.Fichas.Any(e => e.Id == id);
    }
}
