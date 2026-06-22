using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace Club
{


    public partial class Nosocios : Form
    {
        public ConexionDB ConexionDB1 = new ConexionDB();
        public Nosocio noSocio = new Nosocio();
        private int idNoSocio = 0;
        public Nosocios(ConexionDB Conexion)
        {
            InitializeComponent();
            this.ConexionDB1 = Conexion;
        }
        public void limpiarCampos()
        {
            txtName.Text = "";
            txtApellido.Text = "";
            txtPhone.Text = "";

        }
        public void TomarDatos()
        {
            noSocio.Nombre = txtName.Text.Trim();
            noSocio.Apellido = txtApellido.Text.Trim();
            noSocio.Telefono = txtPhone.Text.Trim();
        }
        public void CargarDatos()
        {
            txtName.Text = noSocio.Nombre;
            txtApellido.Text = noSocio.Apellido;
            txtPhone.Text = noSocio.Telefono;
        }
        private bool ExisteNoSocio(string nombre, string apellido)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT COUNT(*) 
                       FROM nosocio
                       WHERE nombre = @nombre
                       AND apellido = @apellido";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad > 0;
            }
        }
        private void BuscarNoSocio(string texto)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT *
                       FROM nosocio
                       WHERE nombre LIKE @texto
                       OR apellido LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvNoSocios.DataSource = dt;
            }
        }
        private void CargarNoSocios()
        {

            using (MySqlConnection BD = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    BD.Open();

                    MySqlCommand cmd = new MySqlCommand("ListarNoSocios", BD);
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNoSocios.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void dgvNoSocios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvNoSocios.Rows[e.RowIndex];

                idNoSocio = Convert.ToInt32(fila.Cells["id"].Value);

                noSocio.Nombre = fila.Cells["nombre"].Value.ToString();
                noSocio.Apellido = fila.Cells["apellido"].Value.ToString();
                noSocio.Telefono = fila.Cells["telefono"].Value.ToString();
                CargarDatos();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Nosocios_Load(object sender, EventArgs e)
        {
            CargarNoSocios();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtApellido.Text != "" && txtPhone.Text != "")
            {
                TomarDatos();
                if (ExisteNoSocio(noSocio.Nombre, noSocio.Apellido))
                {
                    MessageBox.Show("El no socio ya se encuentra registrado.");

                }
                else
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                    {
                        try
                        {
                            conexion.Open();
                            string query = "INSERT INTO nosocio (nombre, apellido, telefono) VALUES (@nombre, @apellido, @telefono)";

                            using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                            {

                                cmd.Parameters.AddWithValue("@nombre", noSocio.Nombre);
                                cmd.Parameters.AddWithValue("@apellido", noSocio.Apellido);
                                cmd.Parameters.AddWithValue("@telefono", noSocio.Telefono);
                                int filasAfectadas = cmd.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    string mensaje = "¡Datos guardados exitosamente!.";
                                    string titulo = "Error del Sistema";
                                    MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                                    limpiarCampos();
                                    CargarNoSocios();
                                }
                                else
                                {
                                    string mensaje = "No se pudo guardar la información.";
                                    string titulo = "Error del Sistema";
                                    MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

                                }
                            }
                        }
                        catch (MySqlException ex)
                        {
                            string mensaje = $"Error de MySQL: {ex.Message}";
                            string titulo = "Error del Sistema";
                            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                        catch (Exception ex)
                        {
                            string mensaje = $"Error general: {ex.Message}";
                            string titulo = "Error del Sistema";
                            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                }
            }
            else
            {
                string mensaje = "Complete todos los campos requeridos.";
                string titulo = "Error del Sistema";
                MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "")
            {   noSocio.Nombre = txtName.Text.Trim();
                BuscarNoSocio(noSocio.Nombre);
            }

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            {
                if (idNoSocio == 0)
                {
                    MessageBox.Show("Seleccione un registro.");
                    return;
                }

                using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                {
                    conexion.Open();

                    string sql = @"UPDATE nosocio
                       SET nombre=@nombre,
                           apellido=@apellido,
                           telefono=@telefono
                       WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conexion);

                    cmd.Parameters.AddWithValue("@nombre", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@apellido", txtApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefono", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", idNoSocio);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Registro actualizado.");

                        limpiarCampos();
                        idNoSocio = 0;
                        CargarNoSocios();
                    }
                }
            }
        }

        private void btnElminar_Click(object sender, EventArgs e)
        {

            if (idNoSocio == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar el registro?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                {
                    conexion.Open();

                    string sql = "DELETE FROM nosocio WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conexion);

                    cmd.Parameters.AddWithValue("@id", idNoSocio);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Registro eliminado.");

                        limpiarCampos();
                        idNoSocio = 0;
                        CargarNoSocios();
                    }
                }
            }
        }

        private void dgvNoSocios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

