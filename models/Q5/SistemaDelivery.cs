using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q5
{
    public class SistemaDelivery
    {
        public double ValorPedido { get; set; }
        public double Valortotal { get; set; }

        public virtual void CalcularEntrega()
        {
            Console.WriteLine(
                "Qual foi a entrega :\n normal - 10$  \n express-25$ \n internacional-50$"
            );
            string R = Console.ReadLine()!;
            if (R == "normal")
            {
                Valortotal = 10 + ValorPedido;
            }
            else if (R == "express")
            {
                Valortotal = 25 + ValorPedido;
            }
            else if (R == "internacional")
            {
                Valortotal = 50 + ValorPedido;
            }
            else
            {
                Console.WriteLine($"resposta invalida");
            }
        }
    }
}
