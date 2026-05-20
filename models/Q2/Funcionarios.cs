using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q2
{
    public class Funcionarios
    {
        public string Nome { get; set; }
        public decimal Salario { get; set; }

        public virtual void Apresentar()
        {
            Console.WriteLine($"EU ganho {Salario}");
        }
    }
}
