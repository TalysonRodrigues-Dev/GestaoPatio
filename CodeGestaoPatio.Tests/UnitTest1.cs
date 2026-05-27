using CodeGestaoPatio.Models;
using CodeGestaoPatio.Services;

namespace CodeGestaoPatio.Tests;

public class UnitTest1
{
    [Fact]
    public void EntradaCegonha_SemChecklist_DeveBloquear()
    {
        OperacaoService.ResetarEstadoParaTeste();
        // Arrange
        var service = new OperacaoService();

        var request = new OperacaoPatioRequest
        {
            TipoOperacao = TipoOperacao.ENTRADA_CEGONHA,
            Chassi = "9BWZZZ377VT004251",
            NumeroNota = "123456",
            ChecklistConcluido = false
        };

        // Act
        var resultado = service.Validar(request);

        // Assert
        Assert.Equal(StatusOperacao.BLOQUEADO, resultado.Status);
    }
    [Fact]
    public void EntradaCegonha_ComDadosValidos_DeveLiberar()
    {
        OperacaoService.ResetarEstadoParaTeste();
        // Arrange
        var service = new OperacaoService();

        var request = new OperacaoPatioRequest
        {
            TipoOperacao = TipoOperacao.ENTRADA_CEGONHA,
            Chassi = "9BWZZZ377VT004251",
            NumeroNota = "123456",
            ChecklistConcluido = true
        };

        // Act
        var resultado = service.Validar(request);

        // Assert
        Assert.Equal(StatusOperacao.LIBERADO, resultado.Status);
    }
    [Fact]
    public void VeiculoJaNoPatio_DeveLiberarSaida()
    {
        OperacaoService.ResetarEstadoParaTeste();
        // Arrange
        var service = new OperacaoService();

        var placa = "ABC1234";

        // primeira passagem → entrada
        service.ValidarPorPlaca(placa);

        // Act
        // segunda passagem → saída
        var resultado = service.ValidarPorPlaca(placa);

        // Assert
        Assert.Equal(StatusOperacao.LIBERADO, resultado.Status);

        Assert.Equal("Saída autorizada", resultado.Motivo);
    }
    [Fact]
    public void ValidarPorPlaca_PlacaVazia_DeveBloquear()
    {
        OperacaoService.ResetarEstadoParaTeste();
        // Arrange
        var service = new OperacaoService();

        // Act
        var resultado = service.ValidarPorPlaca("");

        // Assert
        Assert.Equal(StatusOperacao.BLOQUEADO, resultado.Status);
        Assert.Equal("Placa não informada", resultado.Motivo);
    }
    [Fact]
    public void SemVagaDisponivel_DeveRetornarPendenteAlocacao()
    {
        OperacaoService.ResetarEstadoParaTeste();
        // Arrange
        var service = new OperacaoService();

        // ocupa as 10 vagas
        for (int i = 1; i <= 10; i++)
        {
            service.ValidarPorPlaca($"AAA{i}");
        }

        // Act
        var resultado = service.ValidarPorPlaca("ZZZ9999");

        // Assert
        Assert.Equal(StatusOperacao.PENDENTE_ALOCACAO, resultado.Status);
    }
    [Fact]
    public void PlacaNova_DeveEntrarNoPatio()
    {
        OperacaoService.ResetarEstadoParaTeste();

        var service = new OperacaoService();

        var resultado = service.ValidarPorPlaca("ABC1234");

        Assert.Equal(StatusOperacao.LIBERADO, resultado.Status);
        Assert.Equal("ENTRADA_POR_PLACA", resultado.TipoOperacao);
    }
    [Fact]
    public void EntradaCegonha_SemNota_DeveBloquear()
    {
        OperacaoService.ResetarEstadoParaTeste();

        var service = new OperacaoService();

        var request = new OperacaoPatioRequest
        {
            TipoOperacao = TipoOperacao.ENTRADA_CEGONHA,
            Chassi = "9BWZZZ377VT004251",
            NumeroNota = "",
            ChecklistConcluido = true
        };

        var resultado = service.Validar(request);

        Assert.Equal(StatusOperacao.BLOQUEADO, resultado.Status);
    }
}