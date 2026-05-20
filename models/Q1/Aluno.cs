using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models
{
    public class Aluno : Pessoas
    {
        public double Nota { get; set; }

        public void Teste()
        {
            if(Nota>7)
            {
                ("Aprovado")
            }
            else if (Nota >5.5)
            {
                ("Aprovado com progressão")
            }
            else{
                ("Reprovado")
            }
        }
        public override void Apresentar()
        {
            Console.WriteLine($"Minha nota foi de {Nota} eu estou {Aluno.Teste()}")
        }
    }
}