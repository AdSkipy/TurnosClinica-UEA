namespace TurnosClinica
{
    public class Paciente
    {
        private string cedula;
        private string nombres;
        private int edad;
        private bool atencionPrioritaria;

        public Paciente(string cedula, string nombres, int edad, bool atencionPrioritaria)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.edad = edad;
            this.atencionPrioritaria = atencionPrioritaria;
        }

        public string Cedula
        {
            get { return cedula; }
            set { cedula = value; }
        }

        public string Nombres
        {
            get { return nombres; }
            set { nombres = value; }
        }

        public int Edad
        {
            get { return edad; }
            set { edad = value; }
        }

        public bool AtencionPrioritaria
        {
            get { return atencionPrioritaria; }
            set { atencionPrioritaria = value; }
        }
    }
}
