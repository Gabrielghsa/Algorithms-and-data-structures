using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_HashTable
{
    internal class Consulta
    {
        private int _NumeroConsulta;
        public string DataConsulta { get; set; }
        public string HoraConsulta { get; set; }
        private int _Paciente;
        private int _Medico;

        public int NumeroConsulta
        {
            get { return _NumeroConsulta; }
            set
            {
                if (value >= 0)
                    _NumeroConsulta = value;
            }
        }

        public int Paciente
        {
            get { return _Paciente; }
            set
            {
                if (value >= 0)
                    _Paciente = value;
            }
        }

        public int Medico
        {
            get { return _Medico; }
            set
            {
                if (value >= 0)
                    _Medico = value;
            }
        }
    }
}
