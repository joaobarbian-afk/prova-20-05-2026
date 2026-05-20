using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models
{
    public class Professor : Pessoas
    {
        
        public override void Apresentar()
        {
            Console.WriteLine($" Eu sou o diretor e ganho {Salario} ")
        }
    }
}