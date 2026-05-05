using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Services;

public class OperacaoService
{
    private List<bool> vagas = new List<bool> { true, true, false, false };
    private int BuscarVagaDisponivel()
    {
        for (int i = 0; i < vagas.Count; i++)
        {
            if (!vagas[i])
            {
                vagas[i] = true; // ocupa a vaga
                return i + 1; // vaga 1, 2, 3...
            }
        }

        return -1; // não encontrou vaga
    }
    public OperacaoPatioResponse Validar(OperacaoPatioRequest request)
    {
        if (request.TipoOperacao == TipoOperacao.SAIDA_TEST_DRIVE)
        {
            return ValidarTestDrive(request);
        }

        if (request.TipoOperacao == TipoOperacao.ENTRADA_CEGONHA)
        {
            return ValidarEntradaCegonha(request);
        }
        return new OperacaoPatioResponse
        {
            Status = StatusOperacao.BLOQUEADO,
            Motivo = "Tipo de operação não reconhecido",
            TipoOperacao = request.TipoOperacao.ToString()
        };
    }
    private OperacaoPatioResponse ValidarTestDrive(OperacaoPatioRequest request)
    {
        if (string.IsNullOrEmpty(request.Placa))
        {
            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Placa não informada",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }
        if (!request.AutorizadoDms)
        {
            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Operação sem autorização no DMS",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }

        return new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = "Operação autorizada para Test Drive",
            TipoOperacao = request.TipoOperacao.ToString()
        };
    }
    private OperacaoPatioResponse ValidarEntradaCegonha(OperacaoPatioRequest request)
    {
        if (string.IsNullOrEmpty(request.Chassi)
            || !request.ChecklistConcluido
            || string.IsNullOrEmpty(request.NumeroNota))
        {
            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Verifique a conclusão de todas as etapas",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }
        var vaga = BuscarVagaDisponivel();

        if (vaga == -1)
        {
            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.PENDENTE_ALOCACAO,
                Motivo = "Entrada permitida sem vaga definida",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }

        return new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = $"Entrada autorizada. Direcionar para vaga {vaga}",
            TipoOperacao = request.TipoOperacao.ToString()
        };
    }
}