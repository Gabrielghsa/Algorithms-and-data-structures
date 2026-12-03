using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_SENO
{
    internal class Lista_SENO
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

            public class Lista
            {
                private Elemento Inicio;
                private Elemento Fim;
                private Elemento? Aux;
                private Elemento Anterior;
                public int Tamanho;
                public Lista()
                {
                    Inicio = null;
                    Fim = null;
                    Tamanho = 0;
                }

                public void InserirInicio(int valor)
                {
                    Elemento Novo = new Elemento();
                    Novo.Num = valor;

                    if(Inicio == null)
                    {
                        Inicio = Novo;
                        Fim = Novo;
                        Novo.Prox = null;
                    }
                    else
                    {
                        Novo.Prox = Inicio;
                        Inicio = Novo;
                    }
                    Tamanho++;
                }

                public void InserirFim(int valor)
                {
                    Elemento Novo = new Elemento();
                    Novo.Num = valor;

                    if(Inicio == null)
                    {
                        Inicio= Novo;
                        Fim= Novo;
                        Novo.Prox = null;
                    }
                    else
                    {
                        Fim.Prox = Novo;
                        Fim = Novo;
                        Novo.Prox = null;
                    }
                    Tamanho++;
                }

                public void RetirarElemento(int valor)
                {
                    Console.Clear();
                    if (Inicio != null)
                    {
                        Console.WriteLine("Lista Vázia\n");
                        Console.ReadKey();
                    }
                    else
                    {
                        Aux = Inicio;
                        Anterior = null;
                        int Achou = 0;

                        while (Aux != null)
                        {
                            if(Aux.Num == valor)
                            {
                                Achou++;
                                if(Aux == Inicio)
                                {
                                    Inicio = Aux.Prox;
                                    Aux = Inicio;
                                    Tamanho--;
                                }else if(Aux == Fim)
                                {
                                    Anterior.Prox = null;
                                    Fim = Anterior;
                                    Aux = null;
                                    Tamanho--;
                                }
                                else
                                {
                                    Anterior.Prox = Aux.Prox;
                                    Aux = Aux.Prox;
                                    Tamanho--;
                                }
                            }
                            else
                            {
                                Anterior = Aux;
                                Aux = Aux.Prox;
                            }
                        }

                        if(Achou == 0)
                            Console.WriteLine("Elemento não não encontrado\n");
                        else 
                            Console.WriteLine("Elemento foi encontrado e remocvido");
                    }
                }

                public void MostrarLista()
                {
                    Console.Clear();

                    if(Inicio == null)
                    {
                        Console.WriteLine("Lista vázia");
                        Console.ReadKey();
                    }
                    else
                    {
                        Aux = Inicio;
                        while(Aux != null)
                        {
                            Console.Write($"{Aux.Num}   ");
                            Aux = Aux.Prox;
                        }
                    }
                    Console.ReadKey();
                }

                public void EsvaziarLista()
                {
                    if(Inicio != null)
                    {
                        Console.WriteLine("Lista vázia");
                        Console.ReadKey();
                    }
                    else
                    {
                        Inicio = null;
                        Tamanho = 0;
                    }
                }
            }
        }
    }
}
