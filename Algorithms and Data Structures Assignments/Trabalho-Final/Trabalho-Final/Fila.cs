using System;
using System.Collections.Generic;
using System.Text;

namespace Trabalho_Final
{
    internal class Fila
    {
        private Elemento Inicio;
        private Elemento Fim;
        private Elemento Aux;

        public int Qtd;

        public Fila()
        {
            Inicio = null;
            Fim = null;
            Aux = null;
            Qtd = 0;
        }

        public bool Inserir(Carro xcarro)
        {
            if (Qtd >= 8)
                return false;

            Elemento Novo = new Elemento();
            Novo.carro = xcarro;
            Novo.Prox = null;

            if (Inicio == null)
            {
                Inicio = Novo;
                Fim = Novo;
            }
            else
            {
                Fim.Prox = Novo;
                Fim = Novo;
            }
            Qtd++;
            return true;
        }

        public Carro RetirarInicio()
        {
            if (Inicio == null)
            {
                Console.WriteLine("\nEstacionamento vazio!");
                Console.ReadKey();
                return null;
            }

            Carro carroRetirado = Inicio.carro;
            Inicio = Inicio.Prox;
            Qtd--;

            if (Inicio == null)
                Fim = null;

            return carroRetirado;
        }

        public Carro Retirar(int posicao)
        {
            if(Qtd <= 0)
            {
                Console.WriteLine("\nEstacionamento vazio");
                return null;
            }
                
            if(posicao < 1 || posicao > Qtd)
            {
                Console.WriteLine("Informe uma posição válida (1-8)");
                return null;
            }

            Fila FilaAuxiliar = new Fila();
            for(int i = 0; i < posicao - 1; i++)
            {
                Carro carroTemp = RetirarInicio(); //retirando temporariamente os carros que estão na frente do que será removido definitivo
                FilaAuxiliar.Inserir(carroTemp);   //adicionando esses carros em uma fila auxiliar
            }
            Carro carroRemovido = RetirarInicio(); //carro que deve ser removido definitivamente

            while(FilaAuxiliar.Qtd > 0)
            {
                Carro carroTemp = FilaAuxiliar.RetirarInicio();
                Inserir(carroTemp);
            }
            Console.WriteLine("Informe o horário da saída: ");
            carroRemovido.HoraSaida = Console.ReadLine();
            return carroRemovido; 
        }

        public double Pagamento(Carro xcarro)
        {
            string[] entrada = xcarro.HoraEntrada.Split(':'); //separando a string no :
            string[] saida = xcarro.HoraSaida.Split(':');
           
            int horaEntrada = int.Parse(entrada[0]);  //Fazendo a conversão de string para int 
            int minutoEntrada = int.Parse(entrada[1]);

            int horaSaida = int.Parse(saida[0]);
            int minutoSaida = int.Parse(saida[1]);

            int totalEntrada = horaEntrada * 60 + minutoEntrada; //Convertendo para minutos
            int totalSaida = horaSaida * 60 + minutoSaida;
            
            if(totalSaida <= totalEntrada)
            {
                Console.WriteLine("Horário de saída inválido!");
                return 0;
            }

            int tempoEstacionado = totalSaida - totalEntrada;
            double horasCobradas = (double)Math.Ceiling(tempoEstacionado / 60.0); //transformando os minutos em horas
            double valorPagamento = horasCobradas * 12;
            return valorPagamento;
        }

        public void ListarCarros()
        {
            Console.Clear();

            if(Inicio == null)
            {
                Console.WriteLine("Estacionamento vazio!");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Carros Estacionados\n");
                Aux = Inicio;

                while(Aux != null)
                {
                    Console.WriteLine($"Carro: {Aux.carro.Nome}");         
                    Console.WriteLine($"Marca: {Aux.carro.Marca}");
                    Console.WriteLine($"Placa: {Aux.carro.Placa}");
                    Console.WriteLine("\n");
                    Aux = Aux.Prox;
                }
                Console.ReadKey();
            }
        }
    }
}
