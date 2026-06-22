
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Club
{
    public partial class frmValidacionUsuario : Form
    {
        private Usuario usuario; // Campo para almacenar la referencia

        public frmValidacionUsuario(Usuario usuario)
        {
            InitializeComponent();
            this.usuario = usuario; // Usar la instancia pasada como parámetro

            // Mostrar información del usuario (para depuración)
           // MessageBox.Show("Usuario: " + usuario.getNombreUsuario() + " Pass: " + usuario.getPass());
        }

        private void lbltxt1_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Verificar credenciales usando la instancia almacenada
            /*MessageBox.Show("Usuario ingresado: " + txtUsuario.Text +
                          " = " + usuario.getNombreUsuario() +
                          " Pass: " + txtPass.Text +
                          " = " + usuario.getPass());*/

            if (txtUsuario.Text == usuario.getNombreUsuario() &&
                txtPass.Text == usuario.getPass())
            {
                   // usuario.setEsAdmin(true);
                   usuario.EsAdmin = true; // Usar la propiedad en lugar del método setEsAdmin
                MessageBox.Show("¡Usuario validado correctamente! Es admin: " + usuario.EsAdmin);
                frmValidacionUsuario.ActiveForm.Close(); // Cerrar el formulario de validación)
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                txtUsuario.Clear();
                txtPass.Clear();
                txtUsuario.Focus();
            }
        }
    }
}