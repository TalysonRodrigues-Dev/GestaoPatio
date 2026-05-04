using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Services;

public class OperacaoService
{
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
            Status = "BLOQUEADO",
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
                Status = "BLOQUEADO",
                Motivo = "Placa não informada",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }
        if (!request.AutorizadoDms)
        {
            return new OperacaoPatioResponse
            {
                Status = "BLOQUEADO",
                Motivo = "Operação sem autorização no DMS",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }

        return new OperacaoPatioResponse
        {
            Status = "LIBERADO",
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
                Status = "BLOQUEADO",
                Motivo = "Verifique a conclusão de todas as etapas",
                TipoOperacao = request.TipoOperacao.ToString()
            };
        }
        return new OperacaoPatioResponse
        {
            Status = "LIBERADO",
            Motivo = "Operação autorizada para Entrada de Cegonha",
            TipoOperacao = request.TipoOperacao.ToString()
        };
    }
}