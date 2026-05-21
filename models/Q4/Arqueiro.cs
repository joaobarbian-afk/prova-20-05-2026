using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q4
{
    public class Arqueiro : Personagens
    {
        public int Flechas { get; set; }
        public bool Arco { get; set; }

        public override void TentarAtaque()
        {
            Flechas = 20;
            Console.WriteLine($"Quer atacar ?");
            string R = Console.ReadLine()!;

            if (R == "sim")
            {
                int DT = 50 + Ataque;
                Console.WriteLine(
                    $"Ataque com arco e flecha,  cada flecha causa 10 de dano \n voce atira 2 \n causando um dano de 20 mais os {Ataque} pontos de ataque , dando um total de {DT} "
                );
            }
            else
            {
                Console.WriteLine("segue fazendo oque estava ...\n");
            }
        }
    }
}
