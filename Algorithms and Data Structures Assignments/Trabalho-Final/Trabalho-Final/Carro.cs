using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Trabalho_Final
{
    internal class Carro
    {
        private string _Placa;
        public string Nome {  get; set; }
        public string Marca { get; set; }
        public string HoraEntrada { get; set; } 
        public string HoraSaida { get; set; }

        public string Placa
        {
            get {  return _Placa; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) //Verificando se o campo está nulo, em branco ou vazio
                    throw new ArgumentException("A placa não pode ser vazia");

                string placa = value.Trim().ToUpper(); //Mudando a string digitada para tudo maiúscula

                if (!Regex.IsMatch(placa, @"^[A-Z]{3}-\d{4}$") && !Regex.IsMatch(placa, @"^[A-Z]{3}[0-9][A-Z][0-9]{2}$")) //Comparando o texto da string com o padrão antigo AAA-1234 e padrão Mercosul
                    throw new ArgumentException("A placa deve ser informada no padrão AAA-1234 ou AAA2BB55(Mercosul)!!!");

                _Placa = placa;
            }
        }
    }
}
