using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Services;

public class OperacaoService
{
    public OperacaoPatioResponse Validar(OperacaoPatioRequest request)
    {
        if (string.IsNullOrEmpty(request.TipoOperacao))
        {
        return new OperacaoPatioResponse
        {
            Status = "BLOQUEADO",
            Motivo = "Tipo de operação não informado",
            TipoOperacao = request.TipoOperacao
        };
        }

        if (request.TipoOperacao == "TEST_DRIVE")
        {
            return ValidarTestDrive(request);
        }

        return new OperacaoPatioResponse
        {
            Status = "BLOQUEADO",
            Motivo = "Tipo de operação não reconhecido",
            TipoOperacao = request.TipoOperacao
        };
    }

    private OperacaoPatioResponse ValidarTestDrive(OperacaoPatioRequest request)
    {
        if (!request.TemCNH || !request.Autorizado)
        {
            return new OperacaoPatioResponse
            {
                Status = "BLOQUEADO",
                Motivo = "Condutor não autorizado ou sem CNH",
                TipoOperacao = request.TipoOperacao
            };
        }

        return new OperacaoPatioResponse
        {
            Status = "LIBERADO",
            Motivo = "Condutor autorizado e com CNH válida",
            TipoOperacao = request.TipoOperacao
        };
    }
}