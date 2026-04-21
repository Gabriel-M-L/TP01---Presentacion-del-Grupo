using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP1_Martinez_Waserman.Models;

namespace TP1_Martinez_Waserman.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Grupo grupo = new Grupo();
        ViewBag.grupo = grupo;
        return View();
    }
    public IActionResult selectIntegrante(int dni)
    {
        Grupo grupo = new Grupo();
        ViewBag.integrante = grupo.getIntegrante(dni);
        ViewBag.dni = dni;
        ViewBag.grupo = grupo;
        return View("infoIntegrante");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
