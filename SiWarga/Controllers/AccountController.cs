using Microsoft.AspNetCore.Mvc;

namespace SiWarga.Controllers;

public class AccountController : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Daftar()
    {
        return View();
    }
}
