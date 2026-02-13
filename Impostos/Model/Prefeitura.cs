using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Prefeitura : Entidade
    {

        public double Receita { get; set; }
        public double CustoSalario { get; set; }
        public double CustoBeneficio { get; set; }
        public int PopulacaoAtiva { get; set; }
        public int PopulacaoInativa { get; set; }

    }
}
