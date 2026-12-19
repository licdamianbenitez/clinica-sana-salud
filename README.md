# Clínica Sana Salud

Aplicación de consola en C# para registrar, consultar y quitar atenciones ficticias de una clínica. Distingue consultas particulares y con cobertura, muestra sus importes y calcula el total estimado.

*English summary: A C# console portfolio project that manages simulated clinic consultations, demonstrates polymorphic pricing, and calculates estimated totals. No real patient data or billing.*

## Cómo ejecutar

Requiere un SDK compatible con .NET 8 y el runtime .NET 8. Desde la carpeta descomprimida:

```bash
dotnet build ClinicaSanaSalud.sln -c Release
dotnet run --project ClinicaSanaSalud.csproj
```

También podés abrir `ClinicaSanaSalud.sln` con Visual Studio compatible con .NET 8. El código está compilado en modo C# 5, pero la solución usa el formato actual de .NET y **no se probó en SharpDevelop**.

## Demo de un minuto

1. Elegí **3** para listar particulares o **4** para ver el total inicial: **$12800**.
2. Elegí **1** y registrá una consulta particular con código **104** y datos inventados. El importe de la consulta es **$5600**.
3. Elegí **5** y buscá el código **104**. Después borralo con **6** y confirmá que ya no aparece.
4. Elegí **7** y buscá la letra **s** en el nombre de la clínica. Salí con **0**.

## Diseño

```mermaid
classDiagram
    class Paciente {
        <<abstract>>
        +Dni int
        +NombreCompleto string
        +CodigoConsulta int
        +CalcularCosto() decimal
        +Mostrar()
    }
    class PacienteObraSocial {
        +EmpresaPrepaga string
        +CalcularCosto() decimal
    }
    class PacienteParticular {
        +Especialidad string
        +CalcularCosto() decimal
    }
    class Clinica {
        +AgregarPaciente(Paciente)
        +EliminarPaciente(Paciente)
        +CantidadPaciente() int
        +VerPaciente(int) Paciente
    }
    class Program {
        +Main()
    }
    class CodigoInexistenteException
    Paciente <|-- PacienteObraSocial
    Paciente <|-- PacienteParticular
    Clinica "1" o-- "0..*" Paciente
    Program ..> Clinica
    Program ..> CodigoInexistenteException
```

`Paciente` representa el registro de una consulta en este modelo del parcial. Cada subclase implementa su tarifa sin que el menú tenga que conocer la fórmula. `Clinica` no expone su lista, y el listado, el total y la búsqueda por código se recorren desde `Program` usando cantidad y posición.

## Origen, alcance y pruebas

Parte del código de **ParcialClinica** recuperado del ejercicio de POO en la UNAJ. Conserva las subclases, la excepción por código inexistente, las tarifas del ejercicio (**$800** y **$5600**) y la búsqueda recursiva de un carácter; incorpora menú, validaciones, consulta por código, alta y baja. Ampliación de portfolio realizada con asistencia de IA.

Los datos y tarifas son de demostración. No hay historial persistente, pagos, autenticación ni integración clínica. No ingresar pacientes reales.

```bash
python probar.py
```

El script usa Python 3 para conducir la consola y verificar altas, bajas, filtros, importes, códigos inválidos y duplicados, recursividad y cierre por fin de entrada.
