# Sistema de Gestión de Turnos de una Clínica

Aplicación de consola desarrollada en **C# (.NET)** para la Guía de Prácticas #01 de la asignatura **Estructura de Datos** (Universidad Estatal Amazónica).

## Descripción
Permite registrar turnos de pacientes, visualizar el listado general, consultar turnos por número de cédula y generar un reporte matricial de disponibilidad semanal (lunes a viernes, en cuatro horarios de atención).

## Estructuras de datos y conceptos aplicados
- **Tipos primitivos y conversión:** `int`, `double`, `char`, `string`, `bool` y conversión explícita (*casting*) de `int` a `double` para calcular el porcentaje de ocupación.
- **Registro (`struct`):** `Turno` agrupa los datos de cada cita médica.
- **Vector (`Turno[]`):** Almacena hasta 20 turnos registrados en memoria.
- **Matriz (`char[5, 4]`):** Controla la disponibilidad por día y horario (`L` = Libre, `O` = Ocupado).
- **POO:** Clases `Paciente` y `Clinica` con atributos privados y encapsulamiento.

## Requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) (versión 6.0 o superior).

## Cómo ejecutar el proyecto
1. Clonar o descargar el repositorio:
   ```bash
   git clone <URL_DE_TU_REPOSITORIO>
   cd TurnosClinica
