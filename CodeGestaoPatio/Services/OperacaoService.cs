using CodeGestaoPatio.Models;

namespace CodeGestaoPatio.Services;

public class OperacaoService
{
    private static List<OperacaoPatioResponse> historico = new List<OperacaoPatioResponse>();
    private static List<VagaPatio> vagas = new List<VagaPatio>();
    private static List<string> veiculosSemVaga = new List<string>();
    private static string veiculoSelecionado = "";
    private static List<HistoricoMovimentacao> historicoMovimentacao
        = new List<HistoricoMovimentacao>();

    private void RegistrarMovimentacao(string veiculo, string mensagem)
    {
        historicoMovimentacao.Insert(0, new HistoricoMovimentacao
        {
            Veiculo = veiculo,
            Mensagem = mensagem,
            DataHora = DateTime.Now
        });

        if (historicoMovimentacao.Count > 10)
        {
            historicoMovimentacao.RemoveAt(10);
        }
    }

    public List<HistoricoMovimentacao> ObterHistoricoMovimentacao()
    {
        return historicoMovimentacao;
    }
    private void CriarLinhaHorizontal(int numeroInicial, int quantidade, int xInicial, int y)
    {
        for (int i = 0; i < quantidade; i++)
        {
            vagas.Add(new VagaPatio
            {
                Numero = numeroInicial + i,
                Ocupada = false,
                PosicaoX = xInicial + (i * 38),
                PosicaoY = y
            });
        }
    }
    public OperacaoService()
    {
        if (vagas.Count == 0)
        {
            CriarLinhaHorizontal(1, 30, 10, 40);
            CriarLinhaHorizontal(31, 30, 10, 66);
            CriarLinhaHorizontal(30, 7, 760, 140);
            CriarLinhaHorizontal(68, 7, 760, 166);
            CriarLinhaHorizontal(75, 10, 760, 240);
            CriarLinhaHorizontal(85, 10, 760, 266);
            CriarLinhaHorizontal(95, 10, 760, 292);
            CriarLinhaHorizontal(105, 10, 760, 360);
            CriarLinhaHorizontal(115, 10, 760, 386);
            CriarLinhaHorizontal(125, 10, 760, 412);
            CriarLinhaHorizontal(135, 10, 760, 480);
            CriarLinhaHorizontal(145, 10, 760, 506);
            CriarLinhaHorizontal(155, 10, 760, 532);
            CriarLinhaHorizontal(165, 8, 828, 600);
            CriarLinhaHorizontal(173, 8, 828, 626);

            // Oficina - 50 posições
            CriarLinhaOficina(181, 5, 120, 360);
            CriarLinhaOficina(186, 5, 120, 420);
            CriarLinhaOficina(191, 5, 120, 480);
            CriarLinhaOficina(196, 5, 120, 540);
            CriarLinhaOficina(201, 5, 120, 600);
            CriarLinhaOficina(206, 5, 120, 660);
            CriarLinhaOficina(211, 5, 420, 420);
            CriarLinhaOficina(216, 5, 420, 480);
            CriarLinhaOficina(221, 5, 420, 540);
            CriarLinhaOficina(226, 5, 420, 600);
        }
    }

    private void CriarVagas(int inicio, int fim, string setor)
    {
        for (int i = inicio; i <= fim; i++)
        {
            vagas.Add(new VagaPatio
            {
                Numero = i,
                Setor = setor,
                Ocupada = false
            });
        }
    }

    private void RegistrarHistorico(OperacaoPatioResponse resposta)
    {
        historico.Insert(0, resposta);

        if (historico.Count > 5)
        {
            historico.RemoveAt(5);
        }
    }

    private OperacaoPatioResponse RetornarComHistorico(OperacaoPatioResponse resposta)
    {
        RegistrarHistorico(resposta);
        return resposta;
    }

    public List<OperacaoPatioResponse> ObterHistorico()
    {
        return historico;
    }

    public static void ResetarEstadoParaTeste()
    {
        vagas.Clear();
        veiculosSemVaga.Clear();
        historico.Clear();
        veiculoSelecionado = "";
    }

    private int OcuparVagaDisponivel(string placa, string chassi)
    {
        for (int i = vagas.Count - 1; i >= 0; i--)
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

                return vagas[i].Numero;
            }
        }

        return -1;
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

        var resposta = new OperacaoPatioResponse
        {
            Status = StatusOperacao.BLOQUEADO,
            Motivo = "Tipo de operação não reconhecido",
            TipoOperacao = request.TipoOperacao.ToString()
        };

        return RetornarComHistorico(resposta);
    }

    private OperacaoPatioResponse ValidarTestDrive(OperacaoPatioRequest request)
    {
        if (string.IsNullOrEmpty(request.Placa))
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Placa não informada",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }
        if (!PlacaValida(request.Placa))
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Formato de placa inválido",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }

        if (!request.AutorizadoDms)
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Operação sem autorização no DMS",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }

        LiberarVagaPorPlaca(request.Placa);

        var respostaLiberado = new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = "Operação autorizada para Test Drive",
            TipoOperacao = request.TipoOperacao.ToString()
        };

        return RetornarComHistorico(respostaLiberado);
    }

    private OperacaoPatioResponse ValidarEntradaCegonha(OperacaoPatioRequest request)
    {
        if (string.IsNullOrEmpty(request.Chassi)
            || !request.ChecklistConcluido
            || string.IsNullOrEmpty(request.NumeroNota))
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Verifique a conclusão de todas as etapas",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }

        var vaga = OcuparVagaDisponivel("", request.Chassi);

        if (vaga == -1)
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.PENDENTE_ALOCACAO,
                Motivo = "Entrada permitida sem vaga definida",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }

        var respostaLiberado = new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = $"Entrada autorizada. Direcionar para vaga {vaga}",
            TipoOperacao = request.TipoOperacao.ToString()
        };

        return RetornarComHistorico(respostaLiberado);
    }

    private bool RemoverDaVagaParaSemVagaPorPlaca(string placa)
    {
        for (int i = 0; i < vagas.Count; i++)
        {
            if (vagas[i].Placa == placa)
            {
                veiculosSemVaga.Add(placa);

                vagas[i].Ocupada = false;
                vagas[i].Placa = "";
                vagas[i].Chassi = "";

                return true;
            }
        }

        return false;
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

    public OperacaoPatioResponse ValidarPorPlaca(OperacaoPatioRequest request)
    {
        var placa = request.Placa;
        if (string.IsNullOrEmpty(placa))
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Placa não informada",
                TipoOperacao = "VALIDACAO_PLACA"
            };

            return RetornarComHistorico(resposta);
        }
        if (!PlacaValida(request.Placa))
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Formato de placa inválido",
                TipoOperacao = request.TipoOperacao.ToString()
            };

            return RetornarComHistorico(resposta);
        }
        if (VeiculoEstaNoPatioPorPlaca(placa))
        {
            LiberarVagaPorPlaca(placa);

            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.LIBERADO,
                Motivo = "Saída autorizada",
                TipoOperacao = "SAIDA_POR_PLACA"
            };

            return RetornarComHistorico(resposta);
        }

        if (!request.AutorizadoDms)
        {
            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.BLOQUEADO,
                Motivo = "Operação sem autorização no DMS",
                TipoOperacao = "VALIDACAO_PLACA"
            };

            return RetornarComHistorico(resposta);
        }

        var vaga = OcuparVagaDisponivel(placa, "");

        if (vaga == -1)
        {
            veiculosSemVaga.Add(placa);

            var resposta = new OperacaoPatioResponse
            {
                Status = StatusOperacao.PENDENTE_ALOCACAO,
                Motivo = "Entrada permitida sem vaga definida",
                TipoOperacao = "ENTRADA_POR_PLACA",
                Veiculo = placa
            };

            return RetornarComHistorico(resposta);
        }

        var respostaLiberado = new OperacaoPatioResponse
        {
            Status = StatusOperacao.LIBERADO,
            Motivo = $"Entrada autorizada. Direcionar para vaga {vaga}",
            TipoOperacao = "ENTRADA_POR_PLACA",
            Veiculo = placa
        };

        return RetornarComHistorico(respostaLiberado);
    }
    public void MoverParaSemVaga(string placa)
    {
        RemoverDaVagaParaSemVagaPorPlaca(placa);
    }
    public void MoverVeiculoParaVaga(string veiculo, int numeroVaga)
    {

        foreach (var vagaAtual in vagas)
        {
            if (vagaAtual.Placa == veiculo || vagaAtual.Chassi == veiculo)
            {
                vagaAtual.Ocupada = false;
                vagaAtual.Placa = "";
                vagaAtual.Chassi = "";
                break;
            }
        }
        // remove da lista sem vaga
        veiculosSemVaga.Remove(veiculo);

        // procura vaga destino
        var vaga = vagas.FirstOrDefault(v => v.Numero == numeroVaga);

        if (vaga != null && !vaga.Ocupada)
        {
            vaga.Ocupada = true;

            RegistrarMovimentacao(veiculo, $"Movido para vaga {numeroVaga}");


            if (veiculo.Length <= 8)
            {
                vaga.Placa = veiculo;
            }
            else
            {
                vaga.Chassi = veiculo;
            }
        }
    }
    public void MoverVeiculoParaSemVaga(string veiculo)
    {
        RemoverDaVagaParaSemVagaPorPlaca(veiculo);
        RegistrarMovimentacao(veiculo, "Movido para sem vaga");
    }
    private bool PlacaValida(string placa)
    {
        placa = placa.Trim().ToUpper();

        // Placa antiga: ABC1234
        // Mercosul: ABC1D23
        return System.Text.RegularExpressions.Regex.IsMatch(
            placa,
            @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"
        );
    }
    private static List<string> veiculosOficina = new List<string>();

    public List<string> ObterVeiculosOficina()
    {
        return veiculosOficina;
    }
    private void CriarLinhaOficina(int numeroInicial, int quantidade, int xInicial, int y)
    {
        for (int i = 0; i < quantidade; i++)
        {
            vagas.Add(new VagaPatio
            {
                Numero = numeroInicial + i,
                Ocupada = false,
                EhOficina = true,
                PosicaoX = xInicial + (i * 60),
                PosicaoY = y
            });
        }
    }
}
