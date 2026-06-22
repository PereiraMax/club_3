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
    public partial class Profesores : Form

    {
        public ConexionDB ConexionDB1 = new ConexionDB();
        public Profesor profesor = new Profesor();
        private int idProfesor = 0;
        public Profesores(ConexionDB Conexion)
        {
            InitializeComponent();
            this.ConexionDB1 = Conexion;
        }
        public void LimpiarCampos()
        {
            txtName.Text = "";
            txtApellido.Text = "";
            txtEspecialidad.Text = "";
            txtSueldo.Text = "";
        }
        public void TomarProfesor()
        {
            profesor.Nombre = txtName.Text.Trim();
            profesor.Apellido = txtApellido.Text.Trim();
            profesor.Especialidad = txtEspecialidad.Text.Trim();
            profesor.Sueldo = Convert.ToDecimal(txtSueldo.Text);
        }
        public void CargarProfesor()
        {
            txtName.Text = profesor.Nombre;
            txtApellido.Text = profesor.Apellido;
            txtEspecialidad.Text = profesor.Especialidad;
            txtSueldo.Text = profesor.Sueldo.ToString();
        }
        private bool ExisteProfesor(string nombre, string apellido)
        {
            using (MySqlConnection conexion =
                new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT COUNT(*)
                       FROM profesor
                       WHERE nombre=@nombre
                       AND apellido=@apellido";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad > 0;
            }
        }
        private void CargarProfesores()
        {
            using (MySqlConnection BD =new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    BD.Open();
                    string sql = @"SELECT * FROM profesor";
                    MySqlCommand cmd = new MySqlCommand(sql, BD);

                    cmd.CommandType = CommandType.Text;

                    MySqlDataAdapter da =new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvProfesores.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void BuscarProfesor(string texto)
        {
            using (MySqlConnection conexion =
                new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT *
                       FROM profesor
                       WHERE nombre LIKE @texto
                       OR apellido LIKE @texto
                       OR especialidad LIKE @texto";

                MySqlCommand cmd =
                    new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@texto",
                    "%" + texto + "%");

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvProfesores.DataSource = dt;
            }
        }
        private void dgvProfesores_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    dgvProfesores.Rows[e.RowIndex];

                idProfesor =
                    Convert.ToInt32(fila.Cells["id"].Value);

                profesor.Nombre =
                    fila.Cells["nombre"].Value.ToString();

                profesor.Apellido =
                    fila.Cells["apellido"].Value.ToString();

                profesor.Especialidad =
                    fila.Cells["especialidad"].Value.ToString();

                profesor.Sueldo =
                    Convert.ToDecimal(
                        fila.Cells["sueldo"].Value);

                CargarProfesor();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {


            if (txtName.Text != "" &&
                txtApellido.Text != "" &&
                txtEspecialidad.Text != "" &&
                txtSueldo.Text != "")
            {
                TomarProfesor();

                if (ExisteProfesor(
                    profesor.Nombre,
                    profesor.Apellido))
                {
                    MessageBox.Show(
                        "El profesor ya existe.");
                    return;
                }

                using (MySqlConnection conexion =
                    new MySqlConnection(
                        ConexionDB1.ConnectionString))
                {
                    conexion.Open();

                    string sql = @"INSERT INTO profesor
                          (nombre,apellido,
                           especialidad,sueldo)
                          VALUES
                          (@nombre,@apellido,
                           @especialidad,@sueldo)";

                    MySqlCommand cmd =
                        new MySqlCommand(sql, conexion);

                    cmd.Parameters.AddWithValue(
                        "@nombre", profesor.Nombre);

                    cmd.Parameters.AddWithValue(
                        "@apellido", profesor.Apellido);

                    cmd.Parameters.AddWithValue(
                        "@especialidad",
                        profesor.Especialidad);

                    cmd.Parameters.AddWithValue(
                        "@sueldo", profesor.Sueldo);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show(
                            "Profesor guardado.");

                        LimpiarCampos();
                        CargarProfesores();
                    }
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            if (idProfesor == 0)
            {
                MessageBox.Show(
                    "Seleccione un profesor.");
                return;
            }

            using (MySqlConnection conexion =
                new MySqlConnection(
                    ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"UPDATE profesor
                       SET nombre=@nombre,
                           apellido=@apellido,
                           especialidad=@especialidad,
                           sueldo=@sueldo
                       WHERE id=@id";

                MySqlCommand cmd =
                    new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue(
                    "@nombre",
                    txtName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@apellido",
                    txtApellido.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@especialidad",
                    txtEspecialidad.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@sueldo",
                    Convert.ToDecimal(
                        txtSueldo.Text));

                cmd.Parameters.AddWithValue(
                    "@id", idProfesor);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(
                        "Profesor actualizado.");

                    LimpiarCampos();
                    idProfesor = 0;

                    CargarProfesores();
                }
            }
        }

        private void btnEliminar_Click(
    object sender,
    EventArgs e)
        {
            if (idProfesor == 0)
            {
                MessageBox.Show(
                    "Seleccione un profesor.");
                return;
            }

            try
            {
                using (MySqlConnection conexion =
                    new MySqlConnection(
                        ConexionDB1.ConnectionString))
                {
                    conexion.Open();

                    string sql =
                        "DELETE FROM profesor WHERE id=@id";

                    MySqlCommand cmd =
                        new MySqlCommand(sql, conexion);

                    cmd.Parameters.AddWithValue(
                        "@id", idProfesor);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show(
                            "Profesor eliminado.");

                        LimpiarCampos();

                        idProfesor = 0;

                        CargarProfesores();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1451)
                {
                    MessageBox.Show(
                        "No puede eliminarse porque el profesor está asociado a actividades, rutinas o asistencias.",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Profesores_Load(object sender, EventArgs e)
        {
            CargarProfesores();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "")
            {
                profesor.Nombre = txtName.Text.Trim();
                BuscarProfesor(profesor.Nombre);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
