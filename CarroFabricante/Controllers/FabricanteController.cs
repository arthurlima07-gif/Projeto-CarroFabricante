using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarroFabricante.Data;
using CarroFabricante.Models;

namespace CarroFabricante.Controllers;

public class FabricanteController : Controller
{
    private readonly ApplicationDbContext _context;

    public FabricanteController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Fabricantes.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Fabricante fabricante)
    {
        if (ModelState.IsValid)
        {
            _context.Add(fabricante);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(fabricante);
    }

    public async Task<IActionResult> Edit(int id)
    {
        return View(await _context.Fabricantes.FindAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Fabricante fabricante)
    {
        _context.Update(fabricante);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        return View(await _context.Fabricantes.FindAsync(id));
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var fabricante = await _context.Fabricantes.FindAsync(id);
        _context.Fabricantes.Remove(fabricante);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        return View(await _context.Fabricantes.FindAsync(id));
    }
}