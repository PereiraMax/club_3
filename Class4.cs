

using System;
using System.Collections.Generic;
using System.Text;

namespace Club
{
    public class Usuario
    {
        // Cambiar a campos de instancia (no estáticos)
        private string nombreUsuario;
        private string pass;
        private static bool esAdmin;

        public Usuario()
        {
            nombreUsuario = "Grupo9";
            pass = "1234";
            //esAdmin = false;
        }

        //public Usuario(string nombreUsuario, string pass, bool esAdmin)
        public Usuario(string nombreUsuario, string pass)
        {
            this.nombreUsuario = nombreUsuario;
            this.pass = pass;
           // this.esAdmin = esAdmin;
        }

        // Propiedades C# en lugar de métodos get/set
        public string NombreUsuario
        {
            get { return nombreUsuario; }
            set { nombreUsuario = value; }
        }

        public string Pass
        {
            get { return pass; }
            set { pass = value; }
        }

        public bool EsAdmin
        {
            get { return esAdmin; }
            set { esAdmin = value; }
        }

        // Mantener los métodos por compatibilidad (opcional)
        public void setNombreUsuario(string nombreUsuario)
        {
            this.nombreUsuario = nombreUsuario;
        }

        public string getNombreUsuario()
        {
            return nombreUsuario;
        }

        public string getPass()
        {
            return pass;
        }

        public static bool getEsAdmin()
        {
            return esAdmin;
        }

        public static void setEsAdmin(bool esAdmin)
        {
            esAdmin = esAdmin;
        }

        public void setPass(string pass)
        {
            this.pass = pass;
        }
    }
}

