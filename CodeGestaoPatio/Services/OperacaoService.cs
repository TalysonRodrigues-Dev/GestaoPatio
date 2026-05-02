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