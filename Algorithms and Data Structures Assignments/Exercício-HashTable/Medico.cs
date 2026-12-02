using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class Medico
    {
        private int _CRM;
        public string Nome { get; set; }
        public string Especialidade { get; set; }

        public int CRM
        {
            get { return _CRM; }
            set
            {
                if (value > 0)
                    _CRM = value;
            }
        }
    }
}
