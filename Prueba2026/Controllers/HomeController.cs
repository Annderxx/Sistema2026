using Microsoft.AspNetCore.Mvc;
using Prueba2026.Data;
using System.Linq;

public class HomeController : Controller
{
    private readonly DBconn _context;

    public HomeController(DBconn context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var documento = HttpContext.Session.GetString("usuario");

        if (documento == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var user = _context.Usuarios
            .FirstOrDefault(u => u.Documento == documento);

        return View(user);
    }

    public IActionResult Perfil()
    {
        // Verificamos quién está logueado
        var documento = HttpContext.Session.GetString("usuario");

        if (documento == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        // Buscamos toda su información en la base de datos
        var user = _context.Usuarios.FirstOrDefault(u => u.Documento == documento);

        if (user == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        // Enviamos el modelo completo a la vista
        return View(user);
    }
}