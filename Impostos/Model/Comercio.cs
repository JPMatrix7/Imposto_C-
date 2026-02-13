using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Comercio
    {
        public double ValorProduto { get; set; }
        public double CustoProduto { get; set; }
        public int QuantVendas { get; set; }
        public double CustoSalario { get; set; }
        public double ImpostoPago { get; set; }
        public int QuantiFuncionario { get; set; }
    }
}
