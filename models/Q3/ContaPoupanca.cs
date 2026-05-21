using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q3
{
    public class ContaPoupanca : Conta
    {
        private double Saldo { get; set; }

        public virtual void Sacar(double Valor)
        {
            Saldo -= Valor;
             Console.WriteLine("Saque Realizado");
        }

        public virtual void Depositar(double Valor)
        {
            int dias = 1;
            for (int i = 0; i < dias; i++)
            {
                dias++;
                if (dias >= 28)
                {
                    Saldo = (Saldo + Valor) * 0.50;
                }
                else
                {
                    Saldo = Saldo + Valor;
                    break;
                }
                if (dias == 30)
                {
                    dias = 1;
                }
            }

            Console.WriteLine("Deposito Realizado !");
        }
    }
}
