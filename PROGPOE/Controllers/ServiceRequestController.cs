using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROGPOE.Data;
using PROGPOE.Models;

public class ServiceRequestsController : Controller
{
    private readonly AppDbContext _context;

    public ServiceRequestsController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var data = _context.ServiceRequests.Include(s => s.Contract).ToList();
        return View(data);
    }

    public IActionResult Create()
    {
        ViewBag.Contracts = _context.Contracts.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ServiceRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Contracts = _context.Contracts.ToList();
            return View(request);
        }

        _context.ServiceRequests.Add(request);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}