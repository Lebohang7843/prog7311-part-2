using Microsoft.AspNetCore.Mvc;
using PROGPOE.Data;
using PROGPOE.Models;

public class ClientsController : Controller
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Clients
    public IActionResult Index()
    {
        return View(_context.Clients.ToList());
    }

    // GET: Clients/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Clients/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Client client)
    {
        // DEBUG: check if model is valid
        if (!ModelState.IsValid)
        {
            // show errors in console (VERY IMPORTANT)
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return Content("Model invalid : " + string.Join(", ", errors));
        }

        // ✅ Save correctly
        _context.Clients.Add(client);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}