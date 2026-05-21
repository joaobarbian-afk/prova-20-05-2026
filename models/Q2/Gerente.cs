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
            Console.WriteLine(
                $"EU ganho {Salario} com 20% de bonus  que da ||{(Salario * 0.20)}||\n"
            );
        }
    }
}
