using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q3
{
    public class ContaPoupanca : Conta
    {
        public virtual void Sacar(decimal Valor)
        {
            Sacar -= Valor;
        }

        public virtual void Depositar(decimal Valor)
        {
            int dias = 1;
            for (int i = 0; i < dias.length; i++)
            {
                if (dias >= 28)
                {
                    Sacar = (Sacar + Valor) * 0.5;
                }
                else
                {   
                    Sacar = Sacar + Valor;
                    break;
                }
            }
        }
    }
}
