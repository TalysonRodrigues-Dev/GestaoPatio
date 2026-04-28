using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Validar(OperacaoPatioRequest request)
    {
    if (request.ExigeNota && !request.TemNota)
    {
        return Ok(new
        {
            status = "BLOQUEADO",
            motivo = "Operação exige nota fiscal",
            tipoOperacao = request.TipoOperacao
        });
    }

    return Ok(new
    {
        status = "LIBERADO",
        motivo = "Operação liberada",
        tipoOperacao = request.TipoOperacao
    });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }       
}
