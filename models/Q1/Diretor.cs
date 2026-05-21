using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models
{
    public class Diretor : Professor
    {
        public double Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine(
                $"Sou o diretor {Nome} tenho {Idade}  de idade e ganho {(Salario * 0.20)} reais ,20% a mais que oprofessor "
            );
        }
    }
}
