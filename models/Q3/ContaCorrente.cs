using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q3
{
    public class ContaCorrente : Conta
    {
        private double Saldo { get; set; }

        public override void Sacar()
        {
            Saldo = (Saldo - Valor) * 0.05;
            Console.WriteLine("Saque Realizado");
        }

        public override void Depositar()
        {
            Saldo += Valor;

            Console.WriteLine("Deposito Realizado !");
        }
    }
}  
