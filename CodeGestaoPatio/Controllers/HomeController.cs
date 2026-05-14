using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CodeGestaoPatio.Models;
using CodeGestaoPatio.Services;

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
    public IActionResult EntradaCegonha()
    {
        return View();
    }
    public IActionResult Patio()
    {
        var service = new OperacaoService();
        var vagas = service.ObterVagas();
        ViewBag.VeiculosSemVaga = service.ObterVeiculosSemVaga();
        return View(vagas);
        
    }
    [HttpPost]
    public IActionResult Validar(OperacaoPatioRequest request)
    {
        if (!ModelState.IsValid)
        {
            var erros = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View("Resultado", new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = string.Join(" | ", erros),
                TipoOperacao = request.TipoOperacao.ToString()
            });
        }
        if (!ModelState.IsValid)
        {
            return View("Resultado", new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Tipo de operação inválido",
                TipoOperacao = request.TipoOperacao.ToString()
            });
        }
        var service = new OperacaoService();
        var resposta = service.Validar(request);

        return View("Resultado", resposta);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}