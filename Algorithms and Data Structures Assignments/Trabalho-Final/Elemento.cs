using System;
using System.Collections.Generic;
using System.Text;

namespace Trabalho_Final
{
    internal class Elemento
    {
        public Carro carro;
        public Elemento Prox;

        public Elemento()
        {
            carro = null;
            Prox = null;
        }
    }
}
