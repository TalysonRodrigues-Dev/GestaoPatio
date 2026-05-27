using System.Reflection.Metadata.Ecma335;
using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Services;



public class OperacaoService
{
    public static void ResetarEstadoParaTeste()
    {
        vagas.Clear();
        veiculosSemVaga.Clear();
        veiculoSelecionado = "";
    }
    private static List<VagaPatio> vagas = new List<VagaPatio>();

    private static List<string> veiculosSemVaga = new List<string>();

    private static string veiculoSelecionado = "";
    public OperacaoService()
    {
        if (vagas.Count == 0)
        {
            for (int i = 1; i <= 10; i++)
            {
                vagas.Add(new VagaPatio
                {
                    Numero = i,
                    Ocupada = false
                });
            }
        }
    }

    private int OcuparVagaDisponivel(string placa, string chassi)
    {
        for (int i = 0; i < vagas.Count; i++)
        {
            if (!vagas[i].Ocupada)
            {
                vagas[i].Ocupada = true;
                vagas[i].Placa = placa;
                vagas[i].Chassi = chassi;

                return vagas[i].Numero;
            }
        }

        return -1;
    }
    private int LiberarVagaPorPlaca(string placa)
    {
        for (int i = 0; i < vagas.Count; i++)
        {
            if (placa == vagas[i].Placa)
            {
                vagas[i].Ocupada = false;
                vagas[i].Placa = "";
                vagas[i].Chassi = "";

                return vagas[i].Numero; // para o loop aqui
            }
        }

        return -1; // não encontrou a placa
    }
    public List<VagaPatio> ObterVagas()
    {
        return vagas;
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
        LiberarVagaPorPlaca(request.Placa);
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
        var vaga = OcuparVagaDisponivel("", request.Chassi);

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
    private bool RemoverDaVagaParaSemVagaPorPlaca(string placa)
    {
        for (int i = 0; i < vagas.Count; i++)
        {
            if (vagas[i].Placa == placa)
            {
                // guarda o veículo como “sem vaga”
                veiculosSemVaga.Add(placa);

                // libera a vaga
                vagas[i].Ocupada = false;
                vagas[i].Placa = "";
                vagas[i].Chassi = "";

                return true; // sucesso
            }
        }

        return false; // não encontrou
    }
    public List<string> ObterVeiculosSemVaga()
    {
        return veiculosSemVaga;
    }

    private bool VeiculoEstaNoPatioPorPlaca(string placa)
    {
        foreach (var vaga in vagas)
        {
            if (vaga.Placa == placa)
            {
                return true;
            }
        }

        if (veiculosSemVaga.Contains(placa))
        {
            return true;
        }

        return false;
    }
    public OperacaoPatioResponse ValidarPorPlaca(string placa)
    {
        if (string.IsNullOrEmpty(placa))
        {
            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Placa não informada",
                TipoOperacao = "VALIDACAO_PLACA"
            };
        }

        if (VeiculoEstaNoPatioPorPlaca(placa))
        {
            LiberarVagaPorPlaca(placa);

            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.LIBERADO,
                Motivo = "Saída autorizada",
                TipoOperacao = "SAIDA_POR_PLACA"
            };
        }

        var vaga = OcuparVagaDisponivel(placa, "");

        if (vaga == -1)
        {
            veiculosSemVaga.Add(placa);

            return new OperacaoPatioResponse
            {
                Status = StatusOperacao.PENDENTE_ALOCACAO,
                Motivo = "Entrada permitida sem vaga definida",
                TipoOperacao = "ENTRADA_POR_PLACA"
            };
        }

        return new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = $"Entrada autorizada. Direcionar para vaga {vaga}",
            TipoOperacao = "ENTRADA_POR_PLACA"
        };
    }
}