using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models
{
    public class Diretor:Professor
    {
    public decimal Salario { get; set; }

    public override void Apresentar()
    {
        Console.WriteLine($"Sou o diretor e ganho {(Salario*2)} 100% a mais que oprofessor ")
    }
    }
}