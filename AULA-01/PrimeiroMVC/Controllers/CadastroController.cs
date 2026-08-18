using Microsoft.AspNetCore.Mvc;

namespace MVC2026;

//controlador
public class CadastroController : Controller
{
    public IActionResult Aluno()
    {
        return View();
    }
}
