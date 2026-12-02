using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_SEO
{
    internal class Lista_SEO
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
        public class Lista
        {
            private Elemento Início;
            private Elemento Fim;
            private Elemento Aux;
            private Elemento Anterior;

            public int Tamanho;
            public Lista()
            {
                Início = null;
                Fim = null;
                Tamanho = 0;
            }

            public void Inserir(int Valor)
            {
                Elemento Novo = new Elemento();     

                Novo.Num = Valor;                  

                if (Início == null)               
                {
                    Início = Novo;                 
                    Fim = Novo;
                    Novo.Prox = null;               
                }
                else
                {
                    Anterior = null;                
                    Aux = Início;

                    while (Aux != null && Novo.Num > Aux.Num)
                    {
                        Anterior = Aux;            
                        Aux = Aux.Prox;            
                    }

                    if (Anterior == null)          
                    {
                        Novo.Prox = Início;         
                        Início = Novo;    
                    }
                    else if (Aux == null)          
                    {
                        Fim.Prox = Novo;           
                        Fim = Novo;                 
                        Fim.Prox = null;           
                    }
                    else                            
                    {
                        Anterior.Prox = Novo;       
                        Novo.Prox = Aux;            
                    }
                }
                Tamanho++;                         
            }

          
            public void MostraLista()
            {
                Console.Clear();           

                if (Início == null)        
                {
                    Console.WriteLine("A lista não possui nenhum elemento!!! \n\n");
                    Console.ReadKey();
                }
                else                       
                {
                    Console.WriteLine("Elementos da Lista: {0}\n", Tamanho);
                    Aux = Início;           
                    while (Aux != null)   
                    {
                        Console.WriteLine("{0,5}", Aux.Num);        
                        Aux = Aux.Prox;                             
                    }                                               
                    Console.ReadKey();
                }
            }

        
            public void RetiraElemento(int Valor)
            {
                Console.Clear();                        
                if (Início == null)                     
                {
                    Console.WriteLine("A lista não possui nenhum elemento!!! \n\n");        
                    Console.ReadKey();
                }
                else                                   
                {
                    Aux = Início;                      
                    Anterior = null;                  
                    int Achou = 0;                     

                    while (Aux != null)              
                    {
                        if (Aux.Num == Valor)           
                        {
                            Achou++;                   

                            if (Aux == Início)              
                            {
                                Início = Aux.Prox;             
                                Aux = Início;                  

                                Tamanho--;                      
                            }
                            else if (Aux == Fim)                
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

                    if (Achou == 0)                           
                    {
                        Console.WriteLine("O valor {0} não foi encontrado na lista!!! \n", Valor);
                    }
                    else if (Achou == 1)                     
                    {
                        Console.WriteLine("O valor {0} foi encontrado na lista e removido!!! \n", Valor);
                    }
                    else
                    {
                        Console.WriteLine("O valor {0} foi encontrado {1} vezes na lista e removido!!! \n", Valor, Achou);
                    }

                    Console.WriteLine("Número de Elementos da Lista: {0}\n\n", Tamanho);
                    Console.ReadKey();
                }
            }
            public void EsvaziarLista()
            {
                if (Início == null)                   
                {
                    Console.WriteLine("A lista não possui nenhum elemento!!! \n\n");       
                    Console.ReadKey();
                }
                else                                   
                {
                    Início = null;                      
                    Tamanho = 0;
                }
            }
        }
    
    }
}
