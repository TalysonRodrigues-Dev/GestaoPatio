namespace CodeGestaoPatio.Models;

public class VagaPatio
{
    public int Numero { get; set; }
    public bool Ocupada { get; set; }

    public string Placa { get; set; } = string.Empty;
    public string Chassi { get; set; } = string.Empty;
}