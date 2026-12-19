using System;
using System.Collections.Generic;

namespace ParcialClinica
{
    public class PacienteObraSocial : Paciente
    {
        private string empresaPrepaga;

        public PacienteObraSocial(int dni, string nombreCompleto, int codigoConsulta, string empresaPrepaga)
            : base(dni, nombreCompleto, codigoConsulta)
        {
            if (string.IsNullOrWhiteSpace(empresaPrepaga)) throw new ArgumentException("Cobertura obligatoria.");
            this.empresaPrepaga = empresaPrepaga;
        }

        public string EmpresaPrepaga
        {
            get { return empresaPrepaga; }
            set { empresaPrepaga = value; }
        }

        public override decimal CalcularCosto()
        {
            return 800m;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Empresa prepaga: " + empresaPrepaga);
        }
    }
}
