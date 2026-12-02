
using System;
using System.Collections;

namespace Exercício_HashTable
{
    class Program
    {
        static void CadastrarMedico(HashTableMedico medicos)
        {
            Console.Clear();
            Console.WriteLine("--CADASTRO DE MÉDICOS--");
            Medico m = new Medico();

            Console.Write("CRM: ");
            m.CRM = int.Parse(Console.ReadLine());

            Console.Write("Nome: ");
            m.Nome = Console.ReadLine();

            Console.Write("Especialidade: ");
            m.Especialidade = Console.ReadLine();

            if (medicos.InserirMedico(m))
                Console.Write("\nMédico cadastrado com sucesso!");
            else
                Console.Write("\nNão foi possível cadastrar. CRM duplicado ou tabela cheia.");
        }

        static void CadastrarPaciente(HashTablePaciente pacientes)
        {
            Console.Clear();
            Console.WriteLine("CADASTRO DE PACIENTES");
            Paciente p = new Paciente();

            Console.Write("Código do paciente: ");
            p.Codigo = int.Parse(Console.ReadLine());

            Console.Write("Nome: ");
            p.Nome = Console.ReadLine();

            if (pacientes.InserirPaciente(p))
                Console.Write("\nPaciente cadastrado com sucesso!");
            else
                Console.Write("\nNão foi possível cadastrar. Código duplicado ou tabela cheia.");
        }

        static void MarcarConsulta(HashTableConsulta consultas, HashTableMedico medicos, HashTablePaciente pacientes)
        {
            Console.Clear();
            Console.WriteLine("------DADOS DA CONSULTA-----");

            Consulta c = new Consulta();

            Console.Write("Número da consulta: ");
            c.NumeroConsulta = int.Parse(Console.ReadLine());

            Console.Write("Data da consulta: ");
            c.DataConsulta = Console.ReadLine();

            Console.Write("Horário da consulta: ");
            c.HoraConsulta = Console.ReadLine();

            Console.Write("CRM do médico: ");
            c.Medico = int.Parse(Console.ReadLine());

            Console.Write("Código do paciente: ");
            c.Paciente = int.Parse(Console.ReadLine());

            if (consultas.InserirConsulta(c, medicos, pacientes))
                Console.Write("\nConsulta marcada com sucesso!");
            else
                Console.Write("\nNão foi possível marcar a consulta. Verifique os dados ou a capacidade da tabela.");
        }

        static void CancelarConsulta(HashTableConsulta consultas)
        {
            Console.Clear();

            Console.WriteLine("---CANCELAR CONSULTA---");

            Console.Write("Número da consulta: ");
            int numero = int.Parse(Console.ReadLine());

            Consulta c = new Consulta();
            c.NumeroConsulta = numero;

            if (consultas.RemoverConsulta(c))
                Console.Write("\nConsulta cancelada com sucesso!");
            else
                Console.Write("\nConsulta não encontrada.");
        }

        static void Main(string[] args)
        {
            HashTableMedico medicos = new HashTableMedico();
            HashTablePaciente pacientes = new HashTablePaciente();
            HashTableConsulta consultas = new HashTableConsulta();

            int op;

            do
            {
                Console.Clear();

                Console.WriteLine("========== MENU ==========");
                Console.WriteLine("1 - Cadastrar Médico");
                Console.WriteLine("2 - Cadastrar Paciente");
                Console.WriteLine("3 - Marcar Consulta");
                Console.WriteLine("4 - Cancelar Consulta");
                Console.WriteLine("5 - Listar Médicos");
                Console.WriteLine("6 - Listar Pacientes");
                Console.WriteLine("7 - Relatório de Consultas");
                Console.WriteLine("0 - Sair");

                Console.Write("\nEscolha uma opção: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        CadastrarMedico(medicos);
                        break;

                    case 2:
                        CadastrarPaciente(pacientes);
                        break;

                    case 3:
                        MarcarConsulta(consultas, medicos, pacientes);
                        break;

                    case 4:
                        CancelarConsulta(consultas);
                        break;

                    case 5:
                        medicos.ListarMedicos();
                        break;

                    case 6:
                        pacientes.ListarPacientes();
                        break;

                    case 7:
                        consultas.ListarConsultas(medicos, pacientes);
                        break;

                    case 0:
                        Console.WriteLine("Encerrando...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (op != 0)
                    Console.ReadKey();

            } while (op != 0);
        }
    }
}
