using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q3
{
    public class Conta
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        private decimal Saldo { get; set; }

        public virtual void Sacar(decimal Valor)
        {
            Sacar -= Valor;
        }

        public virtual void Depositar(decimal Valor)
        {
            Sacar += Valor;
        }
    }
}
