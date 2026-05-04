using Microsoft.Net.Http.Headers;

namespace CodeGestaoPatio.Models;

public class OperacaoPatioRequest
{
    public string Placa { get; set; } = string.Empty;
    public bool AutorizadoDms { get; set; }
    public bool ChecklistConcluido { get; set; }
    public string NumeroNota { get; set; } = string.Empty;
    public string Chassi { get; set; } = string.Empty;
    public bool ExigeNota { get; set; }
    public TipoOperacao TipoOperacao {get; set; }
}