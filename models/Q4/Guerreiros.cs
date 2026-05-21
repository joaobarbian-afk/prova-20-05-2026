using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q4
{
    public class Guerreiros : Personagens
    {
        public bool Espada { get; set; }

        public override void TentarAtaque()
        {
            Console.WriteLine($"Quer atacar ?");
            string R = Console.ReadLine()!;

            if (R == "sim")
            {
                int DT = 10 + Ataque;
                Console.WriteLine(
                    $"Ataque com espada, causo 10 de dano da espada , mais {Ataque} pontos de ataque , dando um total de {DT} "
                );
            }
            else
            {
                Console.WriteLine("segue fazendo oque estava ...\n");
            }
        }
    }
}
