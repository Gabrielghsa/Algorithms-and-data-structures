using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_Linear
{
    class Public
    {
        static void Main(string[] args)
        {
            Lista MinhaLista = new Lista(6);        // Criação da Lista

            MinhaLista.InserirInicio(3);
            MinhaLista.InserirInicio(7);

            MinhaLista.MostrarLista();

            MinhaLista.InserirFim(4);
            MinhaLista.InserirFim(9);

            MinhaLista.MostrarLista();

            MinhaLista.InserirPosicao(2, 2);

            MinhaLista.MostrarLista();
            
            MinhaLista.RemoverInicio();

            MinhaLista.MostrarLista();

            MinhaLista.RemoverFim();

            MinhaLista.MostrarLista();

            MinhaLista.RemoverPosicao(1);

            MinhaLista.MostrarLista();

            // A forma correta de usar os métodos
            if (MinhaLista.InserirPosicao(5, 2))        // O método retorna true ou false...
            {
                Console.WriteLine("Elemento Inserido com Sucesso!");

                Console.ReadKey();

                MinhaLista.MostrarLista();
            }
            else
            {
                Console.WriteLine("Erro na Inserção do Elemento!");

                Console.ReadKey();
            }
        }
    }
}
