using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_Linear
{
    internal class Lista
    {
        int[] Vetor;
        int Pos;

        public Lista(int Tam)
        {
            Vetor = new int[Tam];
        }

        public bool InserirInicio(int x)
        {
            if (Pos < Vetor.Length)
            {
                for (int i = Pos; i > 0; i--)
                    Vetor[i] = Vetor[i - 1];

                Vetor[0] = x;
                Pos++;
                return true;
            }
            else
                return false;
        }

        public bool InserirFim(int x)
        {
            if (Pos < Vetor.Length)
            {
                Vetor[Pos] = x;
                Pos++;
                return true;
            } else
                return false;
        }

        public bool InserirPosicao(int x, int indice)
        {
            if (Pos >= Vetor.Length || indice < 0 || indice > Pos)
                return false;
            else
            {
                for (int i = Pos; i > indice; i--)
                    Vetor[i] = Vetor[i - 1];

                Vetor[indice] = x;
                Pos++;
                return true;
            }
        }

        public bool RemoverInicio()
        {
             
            if (Pos != 0)
            {
                int x = Vetor[0];
                Pos--;
                for (int i = 0; i < Pos; i++)
                    Vetor[i] = Vetor[i + 1];

                return true;
            } else
                return false;
        }

        public bool RemoverFim()
        {
            if (Pos != 0)
            {
                Pos--;
                return true;
            } else
                return false;
        }

        public bool RemoverPosicao(int indice)
        {
            if (Pos == 0 || indice < 0 || indice >= Pos)
                return false;
            else
            {
                Pos--;
                for (int i = indice; i < Pos; i++)
                    Vetor[i] = Vetor[i + 1];

                return true;
            }
        }

        public void MostrarLista()
        {
            Console.Clear();
            for (int i = 0; i < Pos; i++)
                Console.WriteLine($"{Vetor[i],4}");
            Console.ReadKey();
        }
    }
}
