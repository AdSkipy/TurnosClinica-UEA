using System;

namespace TurnosClinica
{
    public class Clinica
    {
        private Turno[] turnos;
        private int cantidad;
        private char[,] disponibilidad;

        private string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes" };
        private string[] horas = { "08:00", "09:00", "10:00", "11:00" };

        public Clinica()
        {
            turnos = new Turno[20];
            cantidad = 0;
            disponibilidad = new char[5, 4];
            InicializarMatriz();
        }

        private void InicializarMatriz()
        {
            for (int f = 0; f < 5; f++)
            {
                for (int c = 0; c < 4; c++)
                {
                    disponibilidad[f, c] = 'L';
                }
            }
        }

        public bool EstaOcupado(int dia, int hora)
        {
            return disponibilidad[dia, hora] == 'O';
        }

        public bool HayEspacio()
        {
            return cantidad < turnos.Length;
        }

        public string[] ObtenerDias() => dias;
        public string[] ObtenerHoras() => horas;

        public void RegistrarTurno(Turno nuevo)
        {
            turnos[cantidad] = nuevo;
            cantidad++;
            disponibilidad[nuevo.Dia, nuevo.Hora] = 'O';
        }

        public void ListarTurnos()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay turnos registrados.");
                return;
            }

            Console.WriteLine("\n--- TURNOS REGISTRADOS ---");
            for (int i = 0; i < cantidad; i++)
            {
                Turno t = turnos[i];
                string prior = t.Paciente.AtencionPrioritaria ? "Si" : "No";
                Console.WriteLine(
                    $"{i + 1}. {t.Paciente.Nombres} | CI: {t.Paciente.Cedula} | Edad: {t.Paciente.Edad} | " +
                    $"Esp: {t.Especialidad} | {dias[t.Dia]} {horas[t.Hora]} | " +
                    $"Valor: ${t.ValorConsulta:F2} | Prioritaria: {prior} ({t.TipoAtencion})"
                );
            }
        }

        public void ConsultarPorCedula(string cedula)
        {
            bool encontrado = false;
            for (int i = 0; i < cantidad; i++)
            {
                if (turnos[i].Paciente.Cedula == cedula)
                {
                    Turno t = turnos[i];
                    Console.WriteLine("\nTurno encontrado:");
                    Console.WriteLine($"Paciente: {t.Paciente.Nombres} ({t.Paciente.Edad} anos)");
                    Console.WriteLine($"Especialidad: {t.Especialidad}");
                    Console.WriteLine($"Dia y hora: {dias[t.Dia]} a las {horas[t.Hora]}");
                    Console.WriteLine($"Valor: ${t.ValorConsulta:F2} | Tipo: {t.TipoAtencion}");
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontro ningun turno con esa cedula.");
            }
        }

        public void MostrarReporte()
        {
            Console.WriteLine("\n--- DISPONIBILIDAD DE TURNOS (L=Libre, O=Ocupado) ---");
            Console.Write("Dia\\Hora   ");
            for (int c = 0; c < 4; c++)
            {
                Console.Write($"{horas[c],-8}");
            }
            Console.WriteLine();

            int ocupados = 0;
            int libres = 0;

            for (int f = 0; f < 5; f++)
            {
                Console.Write($"{dias[f],-11}");
                for (int c = 0; c < 4; c++)
                {
                    char estado = disponibilidad[f, c];
                    Console.Write($"[{estado}]     ");
                    if (estado == 'O') ocupados++;
                    else libres++;
                }
                Console.WriteLine();
            }

            // Conversion explicita (casting) de int a double
            double porcentajeOcupacion = ((double)ocupados / turnos.Length) * 100;

            Console.WriteLine($"\nTurnos ocupados: {ocupados}");
            Console.WriteLine($"Turnos libres:   {libres}");
            Console.WriteLine($"Ocupacion total: {porcentajeOcupacion:F1}%");
        }
    }
}
