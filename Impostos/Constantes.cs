using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos
{
    internal static class Constantes
    {
        public const int PREFEITURA_FUNCIONARIOS = 125;
        public const double PREFEITURA_SALARIO = 20000.00;
        public const double PREFEITURA_CAIXA_INICIAL = 54900000.00;
        public const int PREFEITURA_BENEFICIARIOS = 1200;
        public const double PREFEITURA_VALOR_BENEFICIO = 793.33;

        public const int COMERCIO_FUNCIONARIOS = 250;
        public const double COMERCIO_SALARIO = 7500.00;
        public const double COMERCIO_CAIXA_INICIAL = 100000000.00;
        public const double COMERCIO_CUSTO_REPOSICAO = 75.00;
        public const double COMERCIO_PRECO_VENDA = 203.00;
        public const double COMERCIO_IMPOSTO_VENDA = 0.38;
        public const int COMERCIO_ESTOQUE_NECESSARIO = 1000;

        public const int INDUSTRIA_FUNCIONARIOS = 625;
        public const double INDUSTRIA_SALARIO = 10000.00;
        public const double INDUSTRIA_CAIXA_INICIAL = 500000000.00;
        public const double INDUSTRIA_CUSTO_PRODUCAO = 42.75;
        public const double INDUSTRIA_PRECO_VENDA = 75.00;
        public const double INDUSTRIA_IMPOSTO_VENDA = 0.18;

        public const double IMPOSTO_SALARIO_RETIDO = 0.25;
        public const double ENCARGO_EMPREGADOR = 0.61;

        public const int MESES_POR_GESTAO = 48;
    }
}
