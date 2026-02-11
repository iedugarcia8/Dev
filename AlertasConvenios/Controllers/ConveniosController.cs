using AlertasConvenios.Data;
using AlertasConvenios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlertasConvenios.Controllers;

public class ConveniosController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var convenios = await context.Convenios.OrderBy(c => c.FechaVencimiento).ToListAsync();
        return View(convenios);
    }

    public async Task<IActionResult> Reporte()
    {
        var convenios = await context.Convenios.OrderBy(c => c.FechaVencimiento).ToListAsync();
        ViewBag.FechaConsulta = DateTime.Now;
        return View(convenios);
    }

    public IActionResult Create()
    {
        return View(new Convenio { FechaVencimiento = DateTime.Today.AddMonths(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Convenio convenio)
    {
        if (!ModelState.IsValid)
        {
            return View(convenio);
        }

        context.Convenios.Add(convenio);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Reporte));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var convenio = await context.Convenios.FindAsync(id);
        if (convenio is null)
        {
            return NotFound();
        }

        return View(convenio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Convenio convenio)
    {
        if (id != convenio.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(convenio);
        }

        context.Update(convenio);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Reporte));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var convenio = await context.Convenios.FindAsync(id);
        if (convenio is null)
        {
            return NotFound();
        }

        context.Convenios.Remove(convenio);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Reporte));
    }
}
