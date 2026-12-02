using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Trabalho_Final
{
    class Program
    {
        static void Main(string[] args)
        {
            Fila MinhaFila = new Fila();
            int op;

            do
            {
                Console.Clear();
                Console.WriteLine("     ESTACIONAMENTO\n");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Listar veículos");
                Console.WriteLine("3 - Retirar veículo");
                Console.WriteLine("4 - Sair\n");
    
                Console.Write("Escolha uma opção: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Console.Clear();
                        if (MinhaFila.Qtd < 8)
                        {
                            Carro xCarro = new Carro();

                            Console.Write("Modelo: ");
                            xCarro.Nome = Console.ReadLine();

                            Console.Write("Marca do veículo: ");
                            xCarro.Marca = Console.ReadLine();

                            do //Para não fechar o programa quando a placa não for nos padrões da classe
                            {
                                try
                                {
                                    Console.Write("Placa: ");
                                    xCarro.Placa = Console.ReadLine();
                                    break;
                                }
                                catch (ArgumentException ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }

                            } while (true);

                            Console.Write("Horário de entrada: ");
                            xCarro.HoraEntrada = Console.ReadLine();

                            MinhaFila.Inserir(xCarro);
                            Console.WriteLine("Veiculo Estacionado com sucesso!\n");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("Estacionamento cheio!");
                            Console.ReadKey();
                        }
                        break;

                    case 2:
                        
                        MinhaFila.ListarCarros();
                        break;

                    case 3:
                        Console.Clear();

                        Console.Write("Informe a posição do veículo: ");
                        int posicao = int.Parse(Console.ReadLine());

                        Carro carroRemovido = MinhaFila.Retirar(posicao);
                        Console.Clear();

                        if (carroRemovido != null)
                        {
                            double valor = MinhaFila.Pagamento(carroRemovido);

                            Console.WriteLine();
                            Console.WriteLine("     PAGAMENTO\n");
                            Console.WriteLine($"--> Veículo: {carroRemovido.Nome}");
                            Console.WriteLine($"--> Placa: {carroRemovido.Placa}");
                            Console.WriteLine($"--> Entrada: {carroRemovido.HoraEntrada}");
                            Console.WriteLine($"--> Saída: {carroRemovido.HoraSaida}");
                            Console.WriteLine($"--> Valor: R$ {valor:f2}"); 
                        }

                        Console.ReadKey();
                        break;

                    case 4:
                        Console.WriteLine("Encerrando...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opção inválida!!!");
                        break;
                }

            } while (op != 4);
        }
    }
}