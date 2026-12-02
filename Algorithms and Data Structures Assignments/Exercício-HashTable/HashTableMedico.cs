using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class HashTableMedico
    {
        private Medico[] tabela;
        private bool[] removidos;

        public HashTableMedico()
        {
            tabela = new Medico[10];
            removidos = new bool[10];
        }

        private int FuncaoHash(int CRM)
        {
            return CRM % tabela.Length;
        }

        public bool InserirMedico(Medico x)
        {
            int posicaoRemovida = -1;
            int i = FuncaoHash(x.CRM);
            int cont = 0;
            while (cont < tabela.Length)
            {
                if (tabela[i] == null)
                    break;
                else
                {
                    if (tabela[i].CRM == x.CRM && removidos[i] != true)
                        return false;

                    if (removidos[i] == true)
                        if (posicaoRemovida == -1)
                            posicaoRemovida = i;
                }
                i = (i + 1) % tabela.Length;
                cont++;
            }

            if (posicaoRemovida != -1)
                i = posicaoRemovida;
            else if (cont >= tabela.Length)
                return false;

            tabela[i] = x;
            removidos[i] = false;

            return true;

        }

        public Medico ProcurarMedico(int CRM)
        {
            int cont = 0;
            int i = FuncaoHash(CRM);

            while(tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].CRM == CRM && removidos[i] != true)
                    return tabela[i];

                i = (i + 1) % tabela.Length;
                cont++;
            }
            return null;
        }

        public bool RemoverMedico(int CRM)
        {
            int cont = 0;
            int i = FuncaoHash(CRM);

            while (tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].CRM == CRM && removidos[i] != true)
                {
                    removidos[i] = true;
                    return true;
                }
                i = (i + 1) % tabela.Length;
                cont++;
            }

            return false;
        }

        public void ListarMedicos()
        {
            Console.Clear();
            Console.WriteLine("----MÉDICOS----");
            for (int i = 0; i < tabela.Length; i++)
            {
                if (tabela[i] == null)
                    Console.WriteLine("Chave: Vazia, Valor: Vazio\n");

                else if(removidos[i] == true)
                    Console.WriteLine("Chave: Vazia, Valor: Vazio\n");

                else 
                    Console.WriteLine($"Chave: {tabela[i].CRM}, Valor: {tabela[i].Nome}, {tabela[i].Especialidade}\n");
            }
        }
    }
}
