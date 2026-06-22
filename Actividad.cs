using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Club
{


    public partial class Actividad : Form
    {
        public ConexionDB ConexionDB1 = new ConexionDB();
        public Actividades actividades = new Actividades();
        private int idActividad = 0;
        public Actividad(ConexionDB Conexion)
        {
            InitializeComponent();
            this.ConexionDB1 = Conexion;
        }

        private void Actividad_Load(object sender, EventArgs e)
        {
            CargarComboProfesores();
            CargarActividades();
        }
        public void LimpiarCampos()
        {
            txtName.Text = "";
            txtHorario.Text = "";
            if (listProfesores.Items.Count > 0) listProfesores.SelectedIndex = 0;
            idActividad = 0;
        }

        // Poblamos el ComboBox con los profesores de la BD
        private void CargarComboProfesores()
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    conexion.Open();
                    string sql = "SELECT id, CONCAT(nombre, ' ', apellido) AS NombreCompleto FROM profesor";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    listProfesores.DataSource = dt;
                    listProfesores.DisplayMember = "NombreCompleto"; // Lo que el usuario ve
                    listProfesores.ValueMember = "id";               // El valor que guardamos
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar lista de profesores: " + ex.Message);
                }
            }
        }

        public void TomarActividad()
        {
            actividades.Nombre = txtName.Text.Trim();
            actividades.Horario = txtHorario.Text.Trim();
            actividades.IdProfesor = Convert.ToInt32(listProfesores.SelectedValue);
        }

        public void CargarActividadForm()
        {
            txtName.Text = actividades.Nombre;
            txtHorario.Text = actividades.Horario;
            listProfesores.SelectedValue = actividades.IdProfesor;
        }

        private bool ExisteActividad(string nombre, string horario)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();
                string sql = "SELECT COUNT(*) FROM actividad WHERE nombre=@nombre AND horario=@horario";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@horario", horario);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }

        private void CargarActividades()
        {
            using (MySqlConnection BD = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    BD.Open();
                    // Cruzamos con profesor para mostrar un Grid limpio y entendible
                    string sql = @"SELECT a.id, a.nombre, a.horario, 
                                          CONCAT(p.nombre, ' ', p.apellido) AS Profesor, 
                                          a.idProfesor 
                                   FROM actividad a 
                                   INNER JOIN profesor p ON a.idProfesor = p.id";

                    MySqlCommand cmd = new MySqlCommand(sql, BD);
                    cmd.CommandType = CommandType.Text;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvActividades.DataSource = dt;

                    // Ocultamos la columna del ID técnico del profesor si existe
                    if (dgvActividades.Columns["idProfesor"] != null)
                        dgvActividades.Columns["idProfesor"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void BuscarActividad(string texto)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();
                string sql = @"SELECT a.id, a.nombre, a.horario, 
                                      CONCAT(p.nombre, ' ', p.apellido) AS Profesor, 
                                      a.idProfesor
                               FROM actividad a
                               INNER JOIN profesor p ON a.idProfesor = p.id
                               WHERE a.nombre LIKE @texto OR a.horario LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvActividades.DataSource = dt;
            }
        }

        private void dgvActividades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvActividades.Rows[e.RowIndex];

                idActividad = Convert.ToInt32(fila.Cells["id"].Value);
                actividades.Nombre = fila.Cells["nombre"].Value.ToString();
                actividades.Horario = fila.Cells["horario"].Value.ToString();
                actividades.IdProfesor = Convert.ToInt32(fila.Cells["idProfesor"].Value);

                CargarActividadForm();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtHorario.Text != "" && listProfesores.SelectedValue != null)
            {
                TomarActividad();

                if (ExisteActividad(actividades.Nombre, actividades.Horario))
                {
                    MessageBox.Show("La actividad en ese horario ya existe.");
                    return;
                }

                using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                {
                    conexion.Open();
                    string sql = @"INSERT INTO actividad (nombre, horario, idProfesor) 
                                   VALUES (@nombre, @horario, @idProfesor)";

                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@nombre", actividades.Nombre);
                    cmd.Parameters.AddWithValue("@horario", actividades.Horario);
                    cmd.Parameters.AddWithValue("@idProfesor", actividades.IdProfesor);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Actividad guardada.");
                        LimpiarCampos();
                        CargarActividades();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor complete todos los campos.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idActividad == 0)
            {
                MessageBox.Show("Seleccione una actividad de la lista.");
                return;
            }

            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();
                string sql = @"UPDATE actividad 
                               SET nombre=@nombre, horario=@horario, idProfesor=@idProfesor 
                               WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@nombre", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@horario", txtHorario.Text.Trim());
                cmd.Parameters.AddWithValue("@idProfesor", listProfesores.SelectedValue);
                cmd.Parameters.AddWithValue("@id", idActividad);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Actividad actualizada.");
                    LimpiarCampos();
                    CargarActividades();
                }
            }
        }

        private void btnElminar_Click(object sender, EventArgs e)
        {
            if (idActividad == 0)
            {
                MessageBox.Show("Seleccione una actividad.");
                return;
            }

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                {
                    conexion.Open();
                    string sql = "DELETE FROM actividad WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@id", idActividad);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Actividad eliminada.");
                        LimpiarCampos();
                        CargarActividades();
                    }
                }
            }
            catch (MySqlException ex)
            {

                if (ex.Number == 1451)
                {
                    MessageBox.Show("No se puede eliminar la actividad porque ya cuenta con alumnos inscritos.",
                                    "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "")
            {
                BuscarActividad(txtName.Text.Trim());
            }
            else
            {
                CargarActividades();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }


}
