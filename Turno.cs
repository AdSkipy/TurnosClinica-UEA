namespace TurnosClinica
{
    public struct Turno
    {
        public Paciente Paciente;
        public string Especialidad;
        public int Dia;
        public int Hora;
        public double ValorConsulta;
        public char TipoAtencion; // 'P' = Prioritaria, 'N' = Normal
    }
}
