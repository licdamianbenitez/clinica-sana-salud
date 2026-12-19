using System;
using System.Collections.Generic;

namespace ParcialClinica
{
    public class PacienteParticular : Paciente
    {
        private string especialidad;

        public PacienteParticular(int dni, string nombreCompleto, int codigoConsulta, string especialidad)
            : base(dni, nombreCompleto, codigoConsulta)
        {
            if (string.IsNullOrWhiteSpace(especialidad)) throw new ArgumentException("Especialidad obligatoria.");
            this.especialidad = especialidad;
        }

        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }

        public override decimal CalcularCosto()
        {
            return 5000m + 600m;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Especialidad: " + especialidad);
        }
    }
}
