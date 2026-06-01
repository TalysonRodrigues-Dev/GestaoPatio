namespace CodeGestaoPatio.Models;

public class HistoricoMovimentacao
{
    public string Veiculo { get; set; } = string.Empty;

    public string Mensagem { get; set; } = string.Empty;

    public DateTime DataHora { get; set; }
}