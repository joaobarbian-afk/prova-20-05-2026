using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q2
{
    public class Gerente : Funcionarios
    {
        public override void Apresentar()
        {
            decimal ST = Salario * 0.20;

            Console.WriteLine($"EU ganho {Salario} com 20% de bonus  que da {ST}");
        }
    }
}
