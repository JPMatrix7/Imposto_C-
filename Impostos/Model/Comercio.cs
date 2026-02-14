using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Comercio : Entidade
    {
        public Comercio(double caixaInicial) : base("Comércio", caixaInicial)
        {
        }

        public bool ProcessarFolhaPagamento(Prefeitura prefeitura, out double impostoPopulacao, out double impostoComercio)
        {
            double Folha = Constantes.COMERCIO_FUNCIONARIOS * Constantes.COMERCIO_SALARIO;
            double Imposto = Folha * Constantes.IMPOSTO_SALARIO_RETIDO;
            double Liquido = Folha - Imposto;
            double Encargos = Folha * Constantes.ENCARGO_EMPREGADOR;

            impostoPopulacao = Imposto;
            impostoComercio = Encargos;

            double Total = Liquido + Encargos;

            if (!Pagar(Total))
            {
                return false;
            }

            prefeitura.Receber(Imposto + Encargos);

            return true;
        }

        public void ProcessarVendas(double dinheiroDisponivelAtivos, double dinheiroDisponivelBenef, 
                                     Prefeitura prefeitura, out double impostoVendas)
        {
            int Itens1 = (int)(dinheiroDisponivelAtivos / Constantes.COMERCIO_PRECO_VENDA);
            int Itens2 = (int)(dinheiroDisponivelBenef / Constantes.COMERCIO_PRECO_VENDA);
            int Total = Itens1 + Itens2;

            double Faturamento = Total * Constantes.COMERCIO_PRECO_VENDA;
            impostoVendas = Faturamento * Constantes.COMERCIO_IMPOSTO_VENDA;
            double Liquido = Faturamento - impostoVendas;

            Receber(Liquido);

            prefeitura.Receber(impostoVendas);
        }

        public bool ReporEstoque(Industria industria, Prefeitura prefeitura, out double impostoIndustria)
        {
            double Custo = Constantes.COMERCIO_ESTOQUE_NECESSARIO * Constantes.COMERCIO_CUSTO_REPOSICAO;

            impostoIndustria = 0;

            if (!Pagar(Custo))
            {
                return false;
            }

            return industria.VenderParaComercio(prefeitura, out impostoIndustria);
        }
    }
}
