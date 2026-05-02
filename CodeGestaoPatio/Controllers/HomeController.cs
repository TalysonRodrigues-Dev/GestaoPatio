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
        OperacaoPatioResponse resposta;

        var resposta = ValidarTestDrive(request);
            return View("Resultado", resposta);
        
        if (request.ExigeNota && !request.TemNota)
        {
            resposta = new OperacaoPatioResponse
            {
                Status = "BLOQUEADO",
                Motivo = "Operação exige nota fiscal",
                TipoOperacao = request.TipoOperacao
            };
        }
        else
        {
            resposta = new OperacaoPatioResponse
            {
                Status = "LIBERADO",
                Motivo = "Operação liberada",
                TipoOperacao = request.TipoOperacao
            };
        }

        return View("Resultado", resposta);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}