
namespace Club
{
    public partial class MenuGeneral : Form
    {
        private Usuario usuarioActual;
        public ConexionDB conexionDB1 = new ConexionDB();
        public ConexionDB ConexionDB1 { get; private set; }
        public MenuGeneral(ConexionDB ConexionDB1)
        {
            InitializeComponent();
            this.ConexionDB1 = ConexionDB1;
            if (usuarioActual == null)
            {
                usuarioActual = new Usuario("Grupo9", "1234");
                if (!ValidarUsuario())
                {
                    MessageBox.Show("No se pudo validar el usuario. La aplicación se cerrará.");
                    Application.Exit();
                    return;
                }            // Si llegamos aquí, el usuario está validado
                MessageBox.Show("Bienvenido al sistema " + usuarioActual.getNombreUsuario() +
                             " (Admin: " + usuarioActual.EsAdmin + ")");
                this.Text = usuarioActual.getNombreUsuario();
            }
            else
            {
                using (Socios modalConfig = new Socios(ConexionDB1))
                {
                    this.Hide();
                    modalConfig.ShowDialog();
                    this.Show();
                }
            }
        }
        private bool ValidarUsuario()
        {
            int intentosMaximos = 3;
            int intentos = 0;

            while (intentos < intentosMaximos)
            {
                using (frmValidacionUsuario formValidacion = new frmValidacionUsuario(usuarioActual))
                {
                    // Mostrar el formulario de validación
                    DialogResult resultado = formValidacion.ShowDialog();

                    // Verificar si la validación fue exitosa
                    if (usuarioActual.EsAdmin)
                    {
                        // MessageBox.Show("LLEgo");
                        formValidacion.Close();
                        return true; // Validación exitosa
                    }

                    intentos++;
                    if (intentos < intentosMaximos)
                    {
                        MessageBox.Show($"Intento {intentos} de {intentosMaximos}. " +
                                      "Por favor, intente nuevamente.");
                    }
                }
            }

            return false; // Agotó los intentos o canceló
        }

        private void btnSocio_Click(object sender, EventArgs e)
        {
            // Verificar si el usuario tiene permisos de administrador
            if (!usuarioActual.EsAdmin)
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.");
                return;
            }

            using (Socios modalConfig = new Socios(ConexionDB1))
            {
                this.Hide();
                modalConfig.ShowDialog();
                this.Show();
            }
        }

        private void MenuGeneral_Load(object sender, EventArgs e)
        {
            // Configuración adicional del formulario si es necesario
        }

        private void btnConexion_Click(object sender, EventArgs e)
        {
            using (Conexion frmConexion = new Conexion(conexionDB1))
            {
                frmConexion.ShowDialog();
                conexionDB1 = frmConexion.getConexionDB();
                MessageBox.Show("Conexion actualizada" + conexionDB1.ConnectionString);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!usuarioActual.EsAdmin)
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.");
                return;
            }
            using (Profesores modalConfig = new Profesores(ConexionDB1))
            {
                this.Hide();
                modalConfig.ShowDialog();
                this.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Verificar si el usuario tiene permisos de administrador
            if (!usuarioActual.EsAdmin)
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.");
                return;
            }

            using (Nosocios modalConfig = new Nosocios(ConexionDB1))
            {
                this.Hide();
                modalConfig.ShowDialog();
                this.Show();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!usuarioActual.EsAdmin)
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.");
                return;
            }

            using (Actividad modalConfig = new Actividad(ConexionDB1))
            {
                this.Hide();
                modalConfig.ShowDialog();
                this.Show();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!usuarioActual.EsAdmin)
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.");
                return;
            }

            using (Listado_de_Morosos modalConfig = new Listado_de_Morosos(ConexionDB1))
            {
                this.Hide();
                modalConfig.ShowDialog();
                this.Show();
            }
        }
    }
}
