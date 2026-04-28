namespace CodeGestaoPatio.Models;

public class OperacaoPatioRequest
{
    public bool ExigeNota { get; set; }
    public bool TemNota {get; set; }
    public string TipoOperacao {get; set; } = string.Empty;
}