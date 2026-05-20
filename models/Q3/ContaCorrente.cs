using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q3
{
    public class ContaCorrente : Conta
    {
        public override void Sacar(decimal Valor)
        {
            Sacar = (Sacar - valor) - *0.05;
        }

        public override void Depositar(decimal Valor)
        {
            Sacar += Valor;
        }
    }
}
