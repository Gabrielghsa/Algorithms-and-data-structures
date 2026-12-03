using System;
using System.Collections.Generic;
using System.Text;

namespace Pilha
{
    public class Elemento
    {
        public int Num;
        public Elemento Prox;

        public Elemento()
        {
            Num = 0;
            Prox = null;
        }
    }

    public class Pilha
    {
        private Elemento Topo;              // A Pilha está vazia e todas as operações ocorrem no topo
        private Elemento Aux;               // Objeto auxiliar

        public int Tamanho;                 // Tamanho da Pilha (Número de Elementos)

        public Pilha()                      // Construtor da Classe
        {
            Topo = null;
            Tamanho = 0;
        }

        // Função para inserir um elemento na Pilha
        public void Inserir(int Valor)
        {
            Elemento Novo = new Elemento();     // Alocação Dinâmica - Novo elemento para a Pilha

            Novo.Num = Valor;                   // Valor do elemento
            Novo.Prox = Topo;                   // Esse elemento aponta para o endereço do que era topo antes da inserção
            Topo = Novo;                          // e o "novo" topo da Pilha é o elemento novo

            Tamanho++;                          // O elemento entrou na Pilha
        }

        // Função para mostrar todos os elementos da Pilha
        public void MostraPilha()
        {
            Console.Clear();            // Limpa a tela

            if (Topo == null)           // Se o topo é nulo, a Pilha não tem elemento...
            {
                Console.WriteLine("A Pilha não possui nenhum elemento!!! \n\n");
                Console.ReadKey();
            }
            else                        // Se a Pilha tem pelo menos um elemento eles são mostrados do último inserido até o primeiro
            {
                Console.WriteLine("Elementos da Pilha: {0}\n", Tamanho);

                Aux = Topo;             // Pega o primeiro elemento

                while (Aux != null)     // Enquanto a Pilha tiver elemento que aponta para outro
                {
                    Console.WriteLine("{0,5}", Aux.Num);        // Mostra o elemento,
                    Aux = Aux.Prox;                             // aponta para o próximo elemento
                }                                               // e volta

                Console.ReadKey();
            }
        }

        //Função para retirar um elemento da Pilha
        public void RetiraElemento()
        {
            int x;

            Console.Clear();                        // Limpa a tela

            if (Topo == null)                       // Se não tem elemento na Pilha...
            {
                Console.WriteLine("A Pilha não possui nenhum elemento!!! \n\n");        // Mostra
                Console.ReadKey();
            }
            else                                    // A Pilha tem elemento - O elemento a retirar é o do topo (o último inserido)
            {
                x = Topo.Num;                       // Variável passada por referência que "pega" o número retirado da Pilha
                Topo = Topo.Prox;                   // É só indicar que o topo agora é o próximo elemento da Pilha
                Tamanho--;                          // E a pilha diminui de tamanho

                Console.Write("Elemento {0} retirado da Pilha - Tamanho da Pilha: {1}\n\n", x, Tamanho);
                Console.ReadKey();
            }
        }

        //Função para esvaziar toda a Pilha
        public void EsvaziarPilha()
        {
            if (Topo == null)                       // Se não tem elemento na Pilha
            {
                Console.WriteLine("A Pilha não possui nenhum elemento!!! \n\n");        // Mostra
                Console.ReadKey();
            }
            else                                    // A Pilha contém elementos...
            {
                Topo = null;                        // O Início da Pilha não aponta para ninguém...
                Tamanho = 0;
            }
        }
    }
}
