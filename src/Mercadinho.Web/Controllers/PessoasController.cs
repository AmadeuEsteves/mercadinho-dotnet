using Mercadinho.Data.Context;
using Mercadinho.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Web.Controllers;

public class PessoasController : Controller
{
    private readonly AppDbContext _context;

    public PessoasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Pessoas
    public async Task<IActionResult> Index()
    {
        // Traz todas as pessoas, mas oculta o "Diversos" da lista para não ser editado
        var pessoas = await _context.Pessoas
            .Where(p => p.Id != 1) 
            .ToListAsync();
            
        return View(pessoas);
    }

    // GET: Pessoas/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Pessoas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pessoa pessoa)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pessoa);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pessoa);
    }

    // GET: Pessoas/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null || id == 1) return NotFound(); // Protege o Diversos

        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa == null) return NotFound();

        return View(pessoa);
    }

    // POST: Pessoas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pessoa pessoa)
    {
        if (id != pessoa.Id || id == 1) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pessoa);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PessoaExists(pessoa.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(pessoa);
    }

    private bool PessoaExists(int id)
    {
        return _context.Pessoas.Any(e => e.Id == id);
    }
}