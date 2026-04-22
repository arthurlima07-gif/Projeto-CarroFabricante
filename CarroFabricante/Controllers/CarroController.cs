using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarroFabricante.Data;
using CarroFabricante.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarroFabricante.Controllers;

public class CarroController : Controller
{
    private readonly ApplicationDbContext _context;

    public CarroController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var carros = _context.Carros.Include(c => c.Fabricante);
        return View(await carros.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["FabricanteId"] = new SelectList(_context.Fabricantes, "FabricanteId", "Nome");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Carro carro)
    {
        if (ModelState.IsValid)
        {
            _context.Add(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(carro);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var carro = await _context.Carros.FindAsync(id);
        ViewData["FabricanteId"] = new SelectList(_context.Fabricantes, "FabricanteId", "Nome");
        return View(carro);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Carro carro)
    {
        _context.Update(carro);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var carro = await _context.Carros.FindAsync(id);
        return View(carro);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var carro = await _context.Carros.FindAsync(id);
        _context.Carros.Remove(carro);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var carro = await _context.Carros.Include(c => c.Fabricante)
            .FirstOrDefaultAsync(c => c.CarroId == id);
        return View(carro);
    }
}