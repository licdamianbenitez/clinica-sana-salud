#!/usr/bin/env python3
"""Pruebas de extremo a extremo con una consola real y entrada redirigida."""
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parent
dll = root / "bin" / "Release" / "net8.0" / (root.name + ".dll")
if not dll.is_file():
    subprocess.run(["dotnet", "build", str(root / (root.name + ".sln")), "-c", "Release"], check=True)
command = ["dotnet", str(dll)]

def run(lines):
    result = subprocess.run(command, input="\n".join(str(line) for line in lines) + "\n",
                            text=True, encoding="utf-8", capture_output=True, timeout=15, check=True)
    assert not result.stderr, result.stderr
    return result.stdout

def expect(output, *expected):
    for fragment in expected:
        assert fragment in output, (fragment, output)

original = run([3, 4, 5, 100, 5, 999, 7, "s", 7, "z", 0])
expect(original, "Paciente Demo Dos", "Paciente Demo Tres", "Total estimado: $12800",
       "Importe simulado: $800", "No existe una consulta", "Letra encontrada", "Letra no encontrada")
assert "Paciente Demo Cuatro" not in original  # El filtro no lista obra social.
editado = run([1, 100, 1, 104, "tres", 55555555, "Demo Registro", 2, "Clínica médica", 4,
              5, 104, 6, 104, 5, 104, 4, 0])
expect(editado, "Ya existe una consulta", "Número fuera de rango o inválido", "Consulta registrada",
       "Demo Registro", "Importe simulado: $5600", "Consulta eliminada", "No existe una consulta",
       "Total estimado: $18400", "Total estimado: $12800")
run([1, 105])  # EOF en medio de un alta: termina, no queda en bucle.
print("OK: filtros, importes, alta/baja, código duplicado/no encontrado, recursividad y EOF.")
