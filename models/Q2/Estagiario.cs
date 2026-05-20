using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q2
{
    public class Estagiario : Funcionarios
    {
        public override void Apresentar()
        {
            decimal ST = Salario * 0.05;

            Console.WriteLine($"EU ganho {Salario} com 5% de bonus  que da {ST}");
        }
    }
}
