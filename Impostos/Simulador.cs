using System;
using System.Collections.Generic;
using System.Text;
using Impostos.Model;

namespace Impostos
{
    internal class Simulador
    {
        private Prefeitura prefeitura;
        private Comercio comercio;
        private Industria industria;

        private int mesAtual;
        private bool simulacaoAtiva;

        public Simulador()
        {
            prefeitura = new Prefeitura(Constantes.PREFEITURA_CAIXA_INICIAL);
            comercio = new Comercio(Constantes.COMERCIO_CAIXA_INICIAL);
            industria = new Industria(Constantes.INDUSTRIA_CAIXA_INICIAL);

            mesAtual = 0;
            simulacaoAtiva = true;
        }

        public void Rodar()
        {
            Console.WriteLine("=== SIMULAÇÃO ECONÔMICA INICIADA ===");

            Console.WriteLine("--- SALDO INICIAL ---");
            Console.WriteLine($"Caixa Prefeitura: R$ {prefeitura.Caixa:N2}");
            Console.WriteLine($"Caixa Comércio: R$ {comercio.Caixa:N2}");
            Console.WriteLine($"Caixa Indústria: R$ {industria.Caixa:N2}");
            Console.WriteLine();

            while (simulacaoAtiva)
            {
                mesAtual++;
                Console.WriteLine($"--- MÊS {mesAtual} ---");

                SimularMes();

                if (!simulacaoAtiva)
                {
                    break;
                }

                Console.WriteLine($"Caixa Prefeitura: R$ {prefeitura.Caixa:N2}");
                Console.WriteLine($"Caixa Comércio: R$ {comercio.Caixa:N2}");
                Console.WriteLine($"Caixa Indústria: R$ {industria.Caixa:N2}");
                Console.WriteLine();
            }

            Console.WriteLine("\n=== SIMULAÇÃO ENCERRADA ===");
            Console.WriteLine($"Total de meses simulados: {mesAtual}");
            int Gestoes = mesAtual / Constantes.MESES_POR_GESTAO;
            Console.WriteLine($"Gestões completas: {Gestoes}");
        }

        private void SimularMes()
        {
            double ImpostoComercio = 0;
            double ImpostoIndustria = 0;
            double ImpostoPopulacao = 0;

            double Sal1 = prefeitura.ProcessarFolhaPagamento(
                out double Imp1, 
                out double Liq1, 
                out double Beneficio);

            ImpostoPopulacao += Imp1;

            if (!comercio.ProcessarFolhaPagamento(prefeitura, out double Imp2, out double Enc1))
            {
                Console.WriteLine($"\nComércio NÃO conseguiu pagar salários e encargos no mês {mesAtual}.");
                Console.WriteLine($"Caixa disponível: R$ {comercio.Caixa:N2}");
                simulacaoAtiva = false;
                return;
            }

            ImpostoPopulacao += Imp2;
            ImpostoComercio += Enc1;

            double Liq2 = (Constantes.COMERCIO_FUNCIONARIOS * Constantes.COMERCIO_SALARIO) * (1 - Constantes.IMPOSTO_SALARIO_RETIDO);

            if (!industria.ProcessarFolhaPagamento(prefeitura, out double Imp3, out double Enc2))
            {
                Console.WriteLine($"\nIndústria NÃO conseguiu pagar salários e encargos no mês {mesAtual}.");
                Console.WriteLine($"Caixa disponível: R$ {industria.Caixa:N2}");
                simulacaoAtiva = false;
                return;
            }

            ImpostoPopulacao += Imp3;
            ImpostoIndustria += Enc2;

            double Liq3 = (Constantes.INDUSTRIA_FUNCIONARIOS * Constantes.INDUSTRIA_SALARIO) * (1 - Constantes.IMPOSTO_SALARIO_RETIDO);

            double Dinheiro1 = Liq1 + Liq2 + Liq3;
            double Dinheiro2 = Beneficio;

            comercio.ProcessarVendas(Dinheiro1, Dinheiro2, prefeitura, out double ImpVenda1);
            ImpostoComercio += ImpVenda1;

            if (!comercio.ReporEstoque(industria, prefeitura, out double ImpVenda2))
            {
                Console.WriteLine($"\nComércio NÃO conseguiu repor estoque no mês {mesAtual}.");
                Console.WriteLine($"Caixa disponível: R$ {comercio.Caixa:N2}");
                simulacaoAtiva = false;
                return;
            }

            ImpostoIndustria += ImpVenda2;

            Console.WriteLine($"Impostos do Comércio no mês: R$ {ImpostoComercio:N2}");
            Console.WriteLine($"Impostos da Indústria no mês: R$ {ImpostoIndustria:N2}");
            Console.WriteLine($"Impostos da População no mês: R$ {ImpostoPopulacao:N2}");
        }
    }
}
