using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AtividadeLoginReadery.Models;

namespace AtividadeLoginReadery.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if(HttpContext.Session.GetString("UsuarioNome") == null)
        {
            return RedirectToAction("Index", "Login");
        }

        //* viewbag -> mochilinha que carrega as informações para a view
        ViewBag.Usuario = HttpContext.Session.GetString("UsuarioNome");
        return View();

    }
}

