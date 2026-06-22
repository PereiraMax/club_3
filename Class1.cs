namespace Club
{
    public class Persona
    {
        private 
            string nombre;
            string apellido;
            string email;
            string telefono;
            string direccion;
            long dni;
        public
            Persona(string nombre, string apellido, string email, string telefono, string direccion, long dni)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Email = email;
            this.Telefono = telefono;
            this.Direccion = direccion;
            this.Dni = dni;
        }
        public Persona()
        {
            this.Nombre = " ";
            this.Apellido = " ";
            this.Email = " ";
            this.Telefono = " ";
            this.Direccion = " ";
            this.Dni = 0;
        }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Email { get => email; set => email = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public long Dni { get => dni; set => dni = value; }

       
    }
    public class Profesor : Persona
    {
        private decimal sueldo;
        private string especialidad;

        public Profesor(string nombre, string apellido, string email, string telefono, string direccion, long dni, int numeroSocio, DateTime fechaIngreso, string categoria) : base(nombre, apellido, email, telefono, direccion, dni)
        {
            this.sueldo = sueldo;
            this.Especialidad = especialidad;
        }
        public Profesor()
        {
            this.sueldo = 0;
            this.Especialidad = " ";
        }
        public decimal Sueldo { get => sueldo; set => sueldo = value; }
        public string Especialidad { get => especialidad; set => especialidad = value; }
    }
}
