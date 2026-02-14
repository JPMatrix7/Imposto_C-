using System;
using System.Collections.Generic;
using System.Text;

namespace Impostos.Model
{
    internal class Entidade
    {
        public string Nome { get; set; }
        public double Caixa { get; set; }

        public Entidade(string nome, double caixaInicial)
        {
            Nome = nome;
            Caixa = caixaInicial;
        }

        public void Receber(double valor)
        {
            Caixa += valor;
        }

        public bool Pagar(double valor)
        {
            if (Caixa >= valor)
            {
                Caixa -= valor;
                return true;
            }
            return false;
        }

        public void PagarSemRestricao(double valor)
        {
            Caixa -= valor;
        }
    }
}
