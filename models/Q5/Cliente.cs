using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avaliação.models.Q5
{
    public class Cliente 
    {
        public string Nome { get; set; }

        public  void Agradeçimento()
        {
            Console.WriteLine("É aqui , obrigado pela entrega");
            Console.WriteLine("Pagamento feito , uma boa noite e bom trabalho.");
        }
    }
}
