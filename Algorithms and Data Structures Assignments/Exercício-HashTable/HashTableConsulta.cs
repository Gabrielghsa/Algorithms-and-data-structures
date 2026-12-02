using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class HashTableConsulta
    {
        private Consulta[] tabela;
        private bool[] canceladas;

        public HashTableConsulta()
        {
            tabela = new Consulta[10];
            canceladas = new bool[10];
        }

        private int FuncaoHash(int numConsulta)
        {
            return numConsulta % tabela.Length;
        }

        public bool InserirConsulta(Consulta con, HashTableMedico med, HashTablePaciente pac)
        {
            int posRemovida = -1;
            int i = FuncaoHash(con.NumeroConsulta);
            int cont = 0;

            Medico encontrado = med.ProcurarMedico(con.Medico);
            if (encontrado == null)
                return false;

            Paciente pEncontrado = pac.ProcurarPaciente(con.Paciente);
            if (pEncontrado == null)
                return false;

            while(cont < tabela.Length)
            {
                if (tabela[i] == null)
                    break;
                else
                {
                    if (tabela[i].NumeroConsulta == con.NumeroConsulta && canceladas[i] != true)
                        return false;

                    if (canceladas[i] == true)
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

            tabela[i] = con;
            canceladas[i] = false;

            return true;
        }

        public Consulta ProcurarConsulta(Consulta x)
        {
            int cont = 0;
            int i = FuncaoHash(x.NumeroConsulta);

            while(tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].NumeroConsulta == x.NumeroConsulta && canceladas[i] != true)
                    return tabela[i];

                i = (i + 1) % tabela.Length;
                cont++;
            }
            return null;
        }

        public bool RemoverConsulta(Consulta x)
        {
            int cont = 0;
            int i = FuncaoHash(x.NumeroConsulta);

            while (tabela[i] != null && cont < tabela.Length)
            {
                if (tabela[i].NumeroConsulta == x.NumeroConsulta && canceladas[i] != true)
                {
                    canceladas[i] = true;
                    return true;
                }
                i = (i + 1) % tabela.Length;
                cont++;
            }
            return false;
        }

        public void ListarConsultas(HashTableMedico med, HashTablePaciente pac)
        {
            Console.Clear();
            Console.WriteLine("----- CONSULTAS -----");

            for (int i = 0; i < tabela.Length; i++)
            {
                if (tabela[i] != null && canceladas[i] == false)
                {
                    Medico m = med.ProcurarMedico(tabela[i].Medico);
                    Paciente p = pac.ProcurarPaciente(tabela[i].Paciente);

                    Console.WriteLine($"Número da consulta: {tabela[i].NumeroConsulta}");
                    Console.WriteLine($"Data: {tabela[i].DataConsulta}");
                    Console.WriteLine($"Horário: {tabela[i].HoraConsulta}");
                    Console.WriteLine($"Médico: {m.Nome} - CRM: {m.CRM}");
                    Console.WriteLine($"Especialidade: {m.Especialidade}");
                    Console.WriteLine($"Paciente: {p.Nome} - Código: {p.Codigo}");
                    Console.WriteLine("--------------------------------------\n");
                }
            }
        }

    }
}
