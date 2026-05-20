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
        public double Ataque { get; set; }

        public virtual void PerderVida()
        {
            Vida = 100;
            if (Ataque < 100)
            {
                Vida += Ataque;
                ($"Voçê está com {Vida} de vida, se cure!");
            }
            else if (Ataque == 100)
            {
                ("Hitkill");
            }
            else if (Vida == 0)
            {
                ("Voçê morreu.");
            }

            if (Vida < 0)
            {
                ("ah algo de errado , espere um momento");
                vida = 0;
            }
            else if (Vida > 100)
            {
                ("ah algo de errado , espere um momento");
                vida = 100;
            }
        }
        
        public virtual void Ataque()
        {
            Console.WriteLine($"Quer atacar ?");
            string R = Console.ReadLine()!;

            if (R == "sim")
            {
                int DT = 10 + Ataque;
                ($"Ataque com espada, causo 10 de dano da em pada mais {Ataque} pontos de força , dando um total de {DT} ")
            }
            else {
                ("segue fazendo oque estava ...\n")
            }
        }

    }
}
