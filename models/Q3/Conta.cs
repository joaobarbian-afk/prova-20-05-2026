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
        private double Saldo { get; set; }
        public double Valor { get; set; }

        public virtual void Sacar()
        {
            Saldo -= Valor;
            Console.WriteLine("Saque Realizado !");
        }

        public virtual void Depositar()
        {
            Saldo += Valor;
            Console.WriteLine("Deposito Realizado !");
        }
    }
}
