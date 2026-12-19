using System;

namespace TurnosClinica
{
    class Program
    {
        static void Main(string[] args)
        {
            Clinica clinica = new Clinica();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE TURNOS CLINICA ===");
                Console.WriteLine("1. Registrar turno");
                Console.WriteLine("2. Visualizar turnos");
                Console.WriteLine("3. Consultar por cedula");
                Console.WriteLine("4. Reporte de disponibilidad (matriz)");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error: ingrese un numero valido.");
                    continue;
                }

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            Registrar(clinica);
                            break;
                        case 2:
                            clinica.ListarTurnos();
                            break;
                        case 3:
                            Console.Write("Ingrese la cedula a buscar: ");
                            string ced = Console.ReadLine() ?? "";
                            clinica.ConsultarPorCedula(ced.Trim());
                            break;
                        case 4:
                            clinica.MostrarReporte();
                            break;
                        case 5:
                            Console.WriteLine("Saliendo del sistema...");
                            break;
                        default:
                            Console.WriteLine("Opcion no valida. Intente entre 1 y 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocurrio un error inesperado: {ex.Message}");
                }

            } while (opcion != 5);
        }

        static void Registrar(Clinica clinica)
        {
            if (!clinica.HayEspacio())
            {
                Console.WriteLine("La agenda ya esta llena.");
                return;
            }

            Console.WriteLine("\n--- NUEVO TURNO ---");

            Console.Write("Cedula: ");
            string cedula = (Console.ReadLine() ?? "").Trim();
            if (cedula.Length == 0)
            {
                Console.WriteLine("La cedula no puede estar vacia.");
                return;
            }

            Console.Write("Nombres completos: ");
            string nombres = (Console.ReadLine() ?? "").Trim();
            if (nombres.Length == 0)
            {
                Console.WriteLine("El nombre no puede estar vacio.");
                return;
            }

            int edad = LeerEntero("Edad: ", 0, 120);

            Console.Write("Especialidad (ej. Medicina General, Pediatria): ");
            string especialidad = (Console.ReadLine() ?? "").Trim();
            if (especialidad.Length == 0)
            {
                especialidad = "Medicina General";
            }

            string[] dias = clinica.ObtenerDias();
            Console.WriteLine("Dias disponibles:");
            for (int i = 0; i < dias.Length; i++)
                Console.WriteLine($"  {i}. {dias[i]}");
            int dia = LeerEntero("Seleccione dia (0-4): ", 0, 4);

            string[] horas = clinica.ObtenerHoras();
            Console.WriteLine("Horarios disponibles:");
            for (int i = 0; i < horas.Length; i++)
                Console.WriteLine($"  {i}. {horas[i]}");
            int hora = LeerEntero("Seleccione horario (0-3): ", 0, 3);

            if (clinica.EstaOcupado(dia, hora))
            {
                Console.WriteLine("Ese turno ya esta ocupado. Elija otro dia u horario.");
                return;
            }

            double valor = LeerDouble("Valor de la consulta ($): ", 1);

            Console.Write("Atencion prioritaria? (s/n): ");
            string resp = (Console.ReadLine() ?? "").Trim().ToLower();
            bool prioritaria = (resp == "s" || resp == "si");
            char tipo = prioritaria ? 'P' : 'N';

            Paciente p = new Paciente(cedula, nombres, edad, prioritaria);
            Turno t = new Turno
            {
                Paciente = p,
                Especialidad = especialidad,
                Dia = dia,
                Hora = hora,
                ValorConsulta = valor,
                TipoAtencion = tipo
            };

            clinica.RegistrarTurno(t);
            Console.WriteLine("Turno registrado correctamente.");
        }

        static int LeerEntero(string mensaje, int min, int max)
        {
            int numero;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out numero) && numero >= min && numero <= max)
                {
                    return numero;
                }
                Console.WriteLine($"Valor invalido. Ingrese un numero entre {min} y {max}.");
            }
        }

        static double LeerDouble(string mensaje, double min)
        {
            double numero;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine(), out numero) && numero >= min)
                {
                    return numero;
                }
                Console.WriteLine($"Valor invalido. Ingrese un monto mayor o igual a {min}.");
            }
        }
    }
}
