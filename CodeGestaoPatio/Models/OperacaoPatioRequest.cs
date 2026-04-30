namespace CodeGestaoPatio.Models;

public class OperacaoPatioRequest
{
    public string Placa { get; set; } = string.Empty;
    public bool TemCNH { get; set; }
    public bool Autorizado { get; set; }
    public bool ExigeNota { get; set; }
    public bool TemNota {get; set; }
    public string TipoOperacao {get; set; } = string.Empty;
}