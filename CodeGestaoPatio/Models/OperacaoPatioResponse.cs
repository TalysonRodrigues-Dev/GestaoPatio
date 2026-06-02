namespace CodeGestaoPatio.Models;

public class OperacaoPatioResponse
{
    public StatusOperacao Status { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string TipoOperacao { get; set; } = string.Empty;
    public string Veiculo { get; set; } = string.Empty;
    public int? NumeroVaga { get; set; }
}