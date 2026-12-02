using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class HashTablePaciente
    {
        private Paciente[] tabela;
        private bool[] removidos;

        public HashTablePaciente()
        {
            tabela = new Paciente[10];
            removidos = new bool[10];
        }

        private int FuncaoHash(int x)
        {
            return x % tabela.Length;
        }

        public bool InserirPaciente(Paciente x)
        {
            int posRemovida = -1;
            int i = FuncaoHash(x.Codigo);
            int cont = 0;

            while(cont < tabela.Length)
            {
                if (tabela[i] == null)
                    break;
                else
                {
                    if (tabela[i].Codigo == x.Codigo && removidos[i] != true)
                        return false;

                    if (removidos[i] == true)
                        if (posRemovida == -1)
                            posRemovida = i;
                }

                i = (i + 1) % tabela.Length;
                cont++;          
            }

            if (posRemovida != -1)
                i = posRemovida;
            else if (cont >= tabela.Length)
                return false;

            tabela[i] = x;
            removidos[i] = false;

            return true;
        }
        
        public Paciente ProcurarPaciente(int cod)
        {
            int cont = 0;
            int i = FuncaoHash(cod);
            while(tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].Codigo == cod && removidos[i] != true)
                    return tabela[i];
                i = (i + 1) % tabela.Length;
                cont++;
            }
            return null;
        }

        public bool RemoverPaciente(int cod)
        {
            int cont = 0;
            int i = FuncaoHash(cod);
            while(tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].Codigo == cod && removidos[i] != true)
                {
                    removidos[i] = true;
                    return true;
                }
                i = (i + 1) % tabela.Length;
                cont++;
            }
            return false;
        }

        public void ListarPacientes()
        {
            Console.Clear();
            Console.WriteLine("-----PACIENTES-----");
            for(int i = 0; i < tabela.Length; i++)
            {
                if (tabela[i] == null)
                    Console.WriteLine("Chave: Vazia, Valor: Vazio\n");
                else if(removidos[i] == true)
                    Console.WriteLine("Chave: Vazia, Valor: Vazio\n");
                else
                    Console.WriteLine($"Chave: {tabela[i].Codigo}, Valor: {tabela[i].Nome}\n");
            }

        }
    }
}
