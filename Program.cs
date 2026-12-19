using System;
using System.Collections.Generic;

namespace ParcialClinica
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Clinica c = new Clinica("Sana Salud");

            c.AgregarPaciente(new PacienteObraSocial(11111111, "Paciente Demo Uno", 100, "Cobertura A"));
            c.AgregarPaciente(new PacienteParticular(22222222, "Paciente Demo Dos", 101, "Cardiologia"));
            c.AgregarPaciente(new PacienteParticular(33333333, "Paciente Demo Tres", 102, "Pediatria"));
            c.AgregarPaciente(new PacienteObraSocial(44444444, "Paciente Demo Cuatro", 103, "Cobertura B"));

            Console.WriteLine("=== Clínica Sana Salud | Demo educativa ===");
            try
            {
                int opcion;
                do
                {
                    Console.WriteLine("1. Registrar consulta");
                    Console.WriteLine("2. Listar consultas");
                    Console.WriteLine("3. Listar particulares");
                    Console.WriteLine("4. Total estimado de las consultas");
                    Console.WriteLine("5. Buscar consulta por código");
                    Console.WriteLine("6. Eliminar consulta");
                    Console.WriteLine("7. Buscar una letra en el nombre de la clínica (recursivo)");
                    Console.WriteLine("0. Salir");
                    opcion = LeerEntero("Opción:", 0, 7);
                    try
                    {
                        switch (opcion)
                        {
                            case 1: RegistrarConsulta(c); break;
                            case 2: ListarConsultas(c); break;
                            case 3: MostrarParticulares(c); break;
                            case 4: Console.WriteLine("Total estimado: $" + TotalRecaudado(c)); break;
                            case 5: MostrarConsulta(BuscarConsulta(c, LeerCodigo())); break;
                            case 6:
                                c.EliminarPaciente(BuscarConsulta(c, LeerCodigo()));
                                Console.WriteLine("Consulta eliminada.");
                                break;
                            case 7:
                                string letra = LeerTexto("Letra:", 1);
                                Console.WriteLine(BuscarCaracter(c.Nombre.ToUpperInvariant(),
                                    char.ToUpperInvariant(letra[0]), 0) ? "Letra encontrada." : "Letra no encontrada.");
                                break;
                        }
                    }
                    catch (CodigoInexistenteException)
                    {
                        Console.WriteLine("No existe una consulta con ese código.");
                    }
                } while (opcion != 0);
            }
            catch (System.IO.EndOfStreamException)
            {
                // Permite cerrar con Ctrl+Z/Ctrl+D y usar entradas redirigidas.
            }
        }

        static int LeerCodigo()
        {
            return LeerEntero("Código de consulta:", 1, int.MaxValue);
        }

        static int LeerEntero(string mensaje, int minimo, int maximo)
        {
            int valor;
            while (true)
            {
                if (int.TryParse(LeerTexto(mensaje), out valor) && valor >= minimo && valor <= maximo)
                    return valor;
                Console.WriteLine("Número fuera de rango o inválido.");
            }
        }

        static string LeerTexto(string mensaje, int maximo = 80)
        {
            while (true)
            {
                Console.WriteLine(mensaje);
                string texto = Console.ReadLine();
                if (texto == null) throw new System.IO.EndOfStreamException();
                texto = texto.Trim();
                if (texto.Length > 0 && texto.Length <= maximo) return texto;
                Console.WriteLine("Entrada inválida.");
            }
        }

        static void RegistrarConsulta(Clinica c)
        {
            int codigo = LeerCodigo();
            for (int i = 0; i < c.CantidadPaciente(); i++)
            {
                if (c.VerPaciente(i).CodigoConsulta == codigo)
                {
                    Console.WriteLine("Ya existe una consulta con ese código.");
                    return;
                }
            }

            int dni = LeerEntero("DNI ficticio (8 dígitos):", 10000000, 99999999);
            string nombre = LeerTexto("Nombre completo ficticio:");
            int tipo = LeerEntero("Tipo: 1. Obra social / 2. Particular", 1, 2);
            Paciente consulta;
            if (tipo == 1)
                consulta = new PacienteObraSocial(dni, nombre, codigo, LeerTexto("Cobertura:"));
            else
                consulta = new PacienteParticular(dni, nombre, codigo, LeerTexto("Especialidad:"));
            c.AgregarPaciente(consulta);
            Console.WriteLine("Consulta registrada.");
            MostrarConsulta(consulta);
        }

        static void ListarConsultas(Clinica c)
        {
            if (c.CantidadPaciente() == 0) Console.WriteLine("No hay consultas.");
            for (int i = 0; i < c.CantidadPaciente(); i++) MostrarConsulta(c.VerPaciente(i));
        }

        static void MostrarConsulta(Paciente p)
        {
            p.Mostrar();
            Console.WriteLine("Importe simulado: $" + p.CalcularCosto());
        }

        static void MostrarParticulares(Clinica c)
        {
            bool encontrado = false;
            for (int i = 0; i < c.CantidadPaciente(); i++)
            {
                Paciente p = c.VerPaciente(i);

                if (p is PacienteParticular)
                {
                    encontrado = true;
                    MostrarConsulta(p);
                    Console.WriteLine();
                }
            }
            if (!encontrado) Console.WriteLine("No hay consultas particulares.");
        }

        static decimal TotalRecaudado(Clinica c)
        {
            decimal total = 0;

            for (int i = 0; i < c.CantidadPaciente(); i++)
            {
                Paciente p = c.VerPaciente(i);
                total = total + p.CalcularCosto();
            }

            return total;
        }

        static Paciente BuscarConsulta(Clinica c, int codigo)
        {
            for (int i = 0; i < c.CantidadPaciente(); i++)
            {
                Paciente p = c.VerPaciente(i);

                if (p.CodigoConsulta == codigo)
                {
                    return p;
                }
            }

            throw new CodigoInexistenteException();
        }

        static bool BuscarCaracter(string texto, char caracter, int pos)
        {
            if (pos == texto.Length)
            {
                return false;
            }

            if (texto[pos] == caracter)
            {
                return true;
            }

            return BuscarCaracter(texto, caracter, pos + 1);
        }
    }
}
