using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_DEO
{
    public class Elemento
    {
        public int Num;
        public Elemento Prox;
        public Elemento Ant;
        public Elemento()                   
        {
            Num = 0;
            Prox = null;
            Ant = null;
        }
    }
    public class Lista
    {
        private Elemento Início;            
        private Elemento Fim;              
        private Elemento Aux;               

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
                Novo.Ant = null;               
            }
            else
            {
 
                Aux = Início;                

                while (Aux != null && Novo.Num > Aux.Num)
                {
                    Aux = Aux.Prox;             
                }

                if (Aux == Início)             
                {
                    Novo.Prox = Início;        
                    Novo.Ant = null;           
                    Início.Ant = Novo;          
                    Início = Novo;              
                }
                else if (Aux == null)           
                {
                    Fim.Prox = Novo;            
                    Novo.Ant = Fim;             
                    Fim = Novo;                 
                    Fim.Prox = null;            
                }
                else                           
                {
                    Novo.Prox = Aux;           
                    Aux.Ant.Prox = Novo;        
                    Novo.Ant = Aux.Ant;        
                    Aux.Ant = Novo;            
                }
            }

            Tamanho++;                          
        }

        
        public void MostraListaINIFIM()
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
        public void MostraListaFIMINI()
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

                Aux = Fim;             
                while (Aux != null)     
                {
                    Console.WriteLine("{0,5}", Aux.Num);       
                    Aux = Aux.Ant;                              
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

                int Achou = 0;                     

                while (Aux != null)               
                {
                    if (Aux.Num == Valor)         
                    {
                        Achou++;                   

                        if (Aux == Início)                
                        {
                            Início = Aux.Prox;              

                            if (Início != null)             
                            {
                                Início.Ant = null;          
                            }

                            Aux = Início;                  
                            Tamanho--;                      
                        }
                        else if (Aux == Fim)                
                        {
                            Fim = Fim.Ant;                 
                            Fim.Prox = null;               
                            Aux = null;                     

                            Tamanho--;                      
                        }
                        else                                
                        {
                            Aux.Ant.Prox = Aux.Prox;
                            Aux.Prox.Ant = Aux.Ant;

                            Aux = Aux.Prox;                

                            Tamanho--;                     
                        }
                    }
                    else                                    
                    {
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
