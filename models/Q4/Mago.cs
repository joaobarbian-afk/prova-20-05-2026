using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q4
{
    public class Mago : Personagens
    {
        public int Mana { get; set; }

        public override void TentarAtaque()
        {
            Mana = 2000;
            Console.WriteLine($"Quer atacar ?");
            string R = Console.ReadLine()!;

            if (R == "sim")
            {
                int DT = 50 + Ataque;
                Console.WriteLine(
                    $"Ataque com mana,  cada ataque causa no minimo 10 de dano \n voce atira 2 bolas de fogo  ||cada bola de fogo causa 49 de dano + seus pontos em ataque||  \n causando um dano total de {DT} pontos de vida. "
                );
                int VR = DT - Vida;
                Console.WriteLine($"agora ele está com {VR}");
            }
            else
            {
                Console.WriteLine("segue fazendo oque estava ...\n");
            }
        }
    }
}
