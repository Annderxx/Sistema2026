using Microsoft.AspNetCore.Mvc;
using Prueba2026.Data;
using Prueba2026.Models;
using Prueba2026.Services;
using Prueba2026.ViewModels;
using System.Linq;
using BCrypt.Net;

public class AuthController : Controller
{
    private readonly DBconn _context;
    private readonly EmailService _emailService;

    public AuthController(DBconn context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    // LOGIN

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginView model)
    {
        var user = _context.Usuarios
            .FirstOrDefault(u => u.Documento == model.Documento);

        if (user == null)
        {
            ViewBag.Error = "Usuario no existe";
            return View();
        }

        if (user.Bloqueado)
        {
            // Verificamos si ya pasaron exactamente 20 segundos desde el bloqueo
            if (user.FechaBloqueo != null && user.FechaBloqueo.Value.AddSeconds(20) <= DateTime.Now)
            {
                // El tiempo de castigo se cumplió. Le quitamos el bloqueo.
                user.Bloqueado = false;
                user.IntentosFallidos = 0;
                user.FechaBloqueo = null;

                // Guardamos el el desbloqueo a la base de datos inmediatamente
                _context.SaveChanges();

                // El código seguirá hacia abajo para validar si esta vez sí puso bien su contraseña.
            }
            else
            {
                // Si no han pasado los 20 segundos, lo rebotamos al instante
                TempData["Bloqueado"] = true;
                return View(model);
            }
        }

        // VALIDAR HASH
        if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            user.IntentosFallidos++;

            if (user.IntentosFallidos >= 5) // Usamos >= por mayor seguridad
            {
                user.Bloqueado = true;
                user.FechaBloqueo = DateTime.Now;

                TempData["Bloqueado"] = true;

                // Enviamos el correo de advertencia
                _emailService.EnviarCorreo(
                    user.Correo,
                    "Cuenta bloqueada",
                    "<h3>Tu cuenta ha sido bloqueada por múltiples intentos fallidos.</h3>"
                );
            }
            else
            {
                // Solo mostramos el mensaje de error normal si aún le quedan intentos
                ViewBag.Error = $"Credenciales incorrectas. Te quedan {5 - user.IntentosFallidos} intentos.";
            }

            _context.SaveChanges();

            return View(model);
        }

        // LOGIN CORRECTO
        user.IntentosFallidos = 0;
        _context.SaveChanges();

        HttpContext.Session.SetString("usuario", user.Documento);

        return RedirectToAction("Index", "Home");
    }

    //  REGISTER

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterView model)
    {
        
        if (model.Documento.Length != 8)
        {
            ViewBag.Error = "DNI debe tener 8 dígitos";
            return View();
        }

        if (!model.Correo.Contains("@"))
        {
            ViewBag.Error = "Correo inválido";
            return View();
        }

        

        var user = new Usuario
        {
            Documento = model.Documento,
            TipoDocumento = model.TipoDocumento,
            Nombre = model.Nombre,
            Apellido = model.Apellido,
            FechaNacimiento = model.FechaNacimiento,
            Telefono = model.Telefono,
            Correo = model.Correo,

            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),

            IntentosFallidos = 0,
            Bloqueado = false,
            FechaBloqueo = null
        };

        _context.Usuarios.Add(user);
        _context.SaveChanges();

        return RedirectToAction("Login");
    }

    //  LOGOUT 

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // KEEP ALIVE

    public IActionResult KeepAlive()
    {
        var usuario = HttpContext.Session.GetString("usuario");

        if (usuario == null)
            return Unauthorized();

        return Ok();
    }
}