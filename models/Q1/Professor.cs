using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models
{
    public class Professor : Pessoas
    {
        public double Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($" Eu sou o Professor {Nome} tenho {Idade} anos  e ganho {Salario}  ");
        }
    }
}
