using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CodeGestaoPatio.Models;
using CodeGestaoPatio.Services;

namespace CodeGestaoPatio.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Mover(string veiculo)
    {
        var service = new OperacaoService();

        ViewBag.Veiculo = veiculo;
        ViewBag.VagasLivres = service.ObterVagas()
            .Where(v => !v.Ocupada)
            .ToList();

        return View();
    }
    [HttpPost]
    public IActionResult ConfirmarMovimento(string veiculo, int? numeroVaga)
    {
        var service = new OperacaoService();

        if (numeroVaga.HasValue)
        {
            service.MoverVeiculoParaVaga(veiculo, numeroVaga.Value);
        }
        else
        {
            service.MoverVeiculoParaSemVaga(veiculo);
        }

        return RedirectToAction("Patio");
    }
    [HttpPost]
    public IActionResult MoverParaSemVaga(string placa)
    {
        var service = new OperacaoService();

        service.MoverParaSemVaga(placa);

        return RedirectToAction("Patio");
    }
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var service = new OperacaoService();

        ViewBag.Historico = service.ObterHistorico();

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
        ViewBag.HistoricoMovimentacao = service.ObterHistoricoMovimentacao();
        return View(vagas);

    }
    [HttpPost]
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

        var service = new OperacaoService();

        OperacaoPatioResponse resposta;

        if (request.TipoOperacao == TipoOperacao.ENTRADA_CEGONHA)
        {
            resposta = service.Validar(request);
        }
        else
        {
            resposta = service.ValidarPorPlaca(request);
        }

        return View("Resultado", resposta);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}