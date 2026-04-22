using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROGPOE.Data;
using PROGPOE.Models;

public class ContractsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ContractsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Index()
    {
        var data = _context.Contracts.Include(c => c.Client).ToList();
        return View(data);
    }

    public IActionResult Create()
    {
        ViewBag.Clients = _context.Clients.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Contract contract)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clients = _context.Clients.ToList();
            return View(contract);
        }

        _context.Contracts.Add(contract);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}