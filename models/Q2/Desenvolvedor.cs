using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q2
{
    public class Desenvolvedor : Funcionarios
    {
        public override void Apresentar()
        {
            Console.WriteLine(
                $"EU ganho {Salario} com 10% de bonus que da ||{(Salario * 0.10)}||.\n"
            );
        }
    }
}
