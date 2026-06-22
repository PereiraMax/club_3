using System;
using System.Collections.Generic;
using System.Text;

namespace Club
{
    public class Nosocio: Persona
    {
        private string motivo;
        public Nosocio(string nombre, string apellido, string email, string telefono, string direccion, long dni, string motivo) : base(nombre, apellido, email, telefono, direccion, dni)
        {
            this.Motivo = motivo;
        }
        public Nosocio()
        {
            this.Motivo = "";
        }
        public string Motivo { get => motivo; set => motivo = value; }
    }

}
