using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Prefeitura : Entidade
    {
        public Prefeitura(double caixaInicial) : base("Prefeitura", caixaInicial)
        {
        }

        public double ProcessarFolhaPagamento(out double impostoPopulacao, out double salarioLiquido, out double beneficioSocial)
        {
            double Folha = Constantes.PREFEITURA_FUNCIONARIOS * Constantes.PREFEITURA_SALARIO;
            double Imposto = Folha * Constantes.IMPOSTO_SALARIO_RETIDO;
            salarioLiquido = Folha - Imposto;

            impostoPopulacao = Imposto;

            PagarSemRestricao(salarioLiquido);

            beneficioSocial = Constantes.PREFEITURA_BENEFICIARIOS * Constantes.PREFEITURA_VALOR_BENEFICIO;
            PagarSemRestricao(beneficioSocial);

            Receber(Imposto);

            return salarioLiquido;
        }
    }
}
