using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Industria : Entidade
    {
        public Industria(double caixaInicial) : base("Indústria", caixaInicial)
        {
        }

        public bool ProcessarFolhaPagamento(Prefeitura prefeitura, out double impostoPopulacao, out double impostoIndustria)
        {
            double Folha = Constantes.INDUSTRIA_FUNCIONARIOS * Constantes.INDUSTRIA_SALARIO;
            double Imposto = Folha * Constantes.IMPOSTO_SALARIO_RETIDO;
            double Liquido = Folha - Imposto;
            double Encargos = Folha * Constantes.ENCARGO_EMPREGADOR;

            impostoPopulacao = Imposto;
            impostoIndustria = Encargos;

            double Total = Liquido + Encargos;

            if (!Pagar(Total))
            {
                return false;
            }

            prefeitura.Receber(Imposto + Encargos);

            return true;
        }

        public bool VenderParaComercio(Prefeitura prefeitura, out double impostoVendas)
        {
            double Faturamento = Constantes.COMERCIO_ESTOQUE_NECESSARIO * Constantes.INDUSTRIA_PRECO_VENDA;
            impostoVendas = Faturamento * Constantes.INDUSTRIA_IMPOSTO_VENDA;
            double Liquido = Faturamento - impostoVendas;

            Receber(Liquido);

            prefeitura.Receber(impostoVendas);

            double Custo = Constantes.COMERCIO_ESTOQUE_NECESSARIO * Constantes.INDUSTRIA_CUSTO_PRODUCAO;

            if (!Pagar(Custo))
            {
                return false;
            }

            return true;
        }
    }
}
