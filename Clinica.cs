using System;
using System.Collections.Generic;

namespace ParcialClinica
{
    public class Clinica
    {
        private string nombre;
        // La lista no se expone. Program accede por posición y recorre.
        private readonly List<Paciente> pacientes;

        public Clinica(string nombre)
        {
            this.nombre = nombre;
            pacientes = new List<Paciente>();
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public void AgregarPaciente(Paciente p)
        {
            if (p == null) throw new ArgumentNullException("p");
            pacientes.Add(p);
        }

        public void EliminarPaciente(Paciente p)
        {
            pacientes.Remove(p);
        }

        public bool ExistePaciente(Paciente p)
        {
            return pacientes.Contains(p);
        }

        public int CantidadPaciente()
        {
            return pacientes.Count;
        }

        public Paciente VerPaciente(int pos)
        {
            return pacientes[pos];
        }
    }
}
