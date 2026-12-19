using System;
using System.Collections.Generic;

namespace ParcialClinica
{
    public abstract class Paciente
    {
        private int dni;
        private string nombreCompleto;
        private int codigoConsulta;

        public Paciente(int dni, string nombreCompleto, int codigoConsulta)
        {
            if (dni < 10000000 || dni > 99999999) throw new ArgumentOutOfRangeException("dni");
            if (string.IsNullOrWhiteSpace(nombreCompleto)) throw new ArgumentException("Nombre obligatorio.");
            if (codigoConsulta <= 0) throw new ArgumentOutOfRangeException("codigoConsulta");
            this.dni = dni;
            this.nombreCompleto = nombreCompleto;
            this.codigoConsulta = codigoConsulta;
        }

        public int Dni
        {
            get { return dni; }
            set { dni = value; }
        }

        public string NombreCompleto
        {
            get { return nombreCompleto; }
            set { nombreCompleto = value; }
        }

        public int CodigoConsulta
        {
            get { return codigoConsulta; }
        }

        public abstract decimal CalcularCosto();

        public virtual void Mostrar()
        {
            Console.WriteLine("DNI: " + dni);
            Console.WriteLine("Nombre completo: " + nombreCompleto);
            Console.WriteLine("Codigo consulta: " + codigoConsulta);
        }
    }
}
