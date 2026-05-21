using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q4
{
    public class Personagens
    {
        public string Nome { get; set; }
        public int Vida { get; set; }
        public int Ataque { get; set; }

        public virtual void PerderVida()
        {
            Vida = 100;
            if (Ataque < 100)
            {
                Vida += Ataque;
                Console.WriteLine($"Voçê está com {Vida} de vida, se cure!");
            }
            else if (Ataque == 100)
            {
                Console.WriteLine("Hitkill");
            }
            else if (Vida == 0)
            {
                Console.Write("Voçê morreu.");
            }

            if (Vida < 0)
            {
                Console.WriteLine("ah algo de errado , espere um momento");
                Vida = 0;
            }
            else if (Vida > 100)
            {
                Console.WriteLine("ah algo de errado , espere um momento");
                Vida = 100;
            }
        }

        public virtual void TentarAtaque()
        {
            Console.WriteLine($"Quer atacar ?");
            string R = Console.ReadLine()!;

            if (R == "sim")
            {
                Console.WriteLine(
                    $"Ataque com espada, causo 10 de dano da em pada mais {Ataque} pontos de força , dando um total de {(Ataque + 10)} "
                );
            }
            else
            {
                Console.WriteLine("segue fazendo oque estava ...\n");
            }
        }
    }
}
