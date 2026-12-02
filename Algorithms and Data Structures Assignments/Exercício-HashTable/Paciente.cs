using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class Paciente
    {
        private int _Codigo;
        public string Nome { get; set; }

        public int Codigo
        {
            get { return _Codigo; }
            set
            {
                if (value > 0)
                    _Codigo = value;
            }
        }
    }
}
