using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
namespace Club
{
    public partial class Socios : Form
    {
        public ConexionDB ConexionDB1 = new ConexionDB();
        public Socio socio = new Socio();
        private int idSocio = 0;
        public Socios(ConexionDB Conexion)
        {
            InitializeComponent();
            this.ConexionDB1 = Conexion;
        }
        public void limpiarCampos()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
        }
        public void CargarSocio()
        {
            txtNombre.Text = socio.Nombre;
            txtApellido.Text = socio.Apellido;
            txtEmail.Text = socio.Email;
            txtTelefono.Text = socio.Telefono;
            txtDireccion.Text = socio.Direccion;

        }
        public void TomarSocio()
        {
            socio.Nombre = txtNombre.Text.Trim();
            socio.Apellido = txtApellido.Text.Trim();
            socio.Email = txtEmail.Text.Trim();
            socio.Telefono = txtTelefono.Text.Trim();
            socio.Direccion = txtDireccion.Text.Trim();
        }
        private bool ExisteSocio(string nombre, string apellido)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT COUNT(*) 
                       FROM socio
                       WHERE nombre = @nombre
                       AND apellido = @apellido";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad > 0;
            }
        }
        private void BuscarSocio(string texto)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                conexion.Open();

                string sql = @"SELECT *
                       FROM socio
                       WHERE nombre LIKE @texto
                       OR apellido LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvSocios.DataSource = dt;
            }
        }
        private void dgvSocios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvSocios.Rows[e.RowIndex];

                idSocio = Convert.ToInt32(fila.Cells["id"].Value);

                socio.Nombre = fila.Cells["nombre"].Value.ToString();
                socio.Apellido = fila.Cells["apellido"].Value.ToString();
                socio.Direccion = fila.Cells["direccion"].Value.ToString();
                socio.Telefono = fila.Cells["telefono"].Value.ToString();
                socio.Email = fila.Cells["email"].Value.ToString();
                CargarSocio();
            }
        }
        private void CargarSocios()
        {

            using (MySqlConnection BD = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    BD.Open();

                    MySqlCommand cmd = new MySqlCommand("ListarSocios", BD);
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSocios.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != "" && txtApellido.Text != "" && txtEmail.Text != "" && txtTelefono.Text != "" && txtDireccion.Text != "")
            {
                if (ExisteSocio(socio.Nombre, socio.Apellido))
                {
                    MessageBox.Show("El socio ya se encuentra registrado.");

                }
                else
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                    {
                        try
                        {
                            conexion.Open();
                            string query = "INSERT INTO socio (nombre, apellido, direccion, telefono, email) VALUES (@nombre, @apellido, @direccion, @telefono, @email)";

                            using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                            {

                                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                                cmd.Parameters.AddWithValue("@apellido", txtApellido.Text.Trim());
                                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                                int filasAfectadas = cmd.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    string mensaje = "¡Datos guardados exitosamente!.";
                                    string titulo = "Error del Sistema";
                                    MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                                    limpiarCampos();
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

        private void Socios_Load(object sender, EventArgs e)
        {
            CargarSocios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSocio == 0)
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
                try
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                    {
                        conexion.Open();

                        string sql = "DELETE FROM socio WHERE id=@id";

                        MySqlCommand cmd = new MySqlCommand(sql, conexion);

                        cmd.Parameters.AddWithValue("@id", idSocio);

                        int resultado = cmd.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            MessageBox.Show("Registro eliminado.");

                            limpiarCampos();
                            idSocio = 0;
                            CargarSocios();
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1451)
                    {
                        MessageBox.Show(
                            "No es posible eliminar este registro porque está siendo utilizado en otras tablas del sistema.",
                            "Restricción de Integridad",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Error de Base de Datos: " + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                }
            }
        

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                BuscarSocio(socio.Nombre);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            {
                if (idSocio == 0)
                {
                    MessageBox.Show("Seleccione un registro.");
                    return;
                }

                using (MySqlConnection conexion = new MySqlConnection(ConexionDB1.ConnectionString))
                {
                    conexion.Open();

                    string sql = @"UPDATE socio
                       SET nombre=@nombre,
                           apellido=@apellido,
                           telefono=@telefono
                       WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conexion);

                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@apellido", txtApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", idSocio);

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Registro actualizado.");

                        limpiarCampos();
                        idSocio = 0;
                        CargarSocios();
                    }
                }
            }
        }
    }
}
