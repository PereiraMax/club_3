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
    public partial class Listado_de_Morosos : Form
    {
        public ConexionDB ConexionDB1 = new ConexionDB();


        public Listado_de_Morosos(ConexionDB Conexion)
        {
            InitializeComponent();
            this.ConexionDB1 = Conexion;
        }
        private void CargarListadoMorosos()
        {
            using (MySqlConnection BD = new MySqlConnection(ConexionDB1.ConnectionString))
            {
                try
                {
                    BD.Open();

                    // Llamamos al procedimiento almacenado definido en tu script SQL
                    string sql = "SociosConCuotaVencida";
                    MySqlCommand cmd = new MySqlCommand(sql, BD);

                    // CRUCIAL: Aquí sí va StoredProcedure porque usamos el SP de la base de datos
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    // Llenamos el DataTable con los resultados (id, nombre, apellido, fechaVencimiento)
                    da.Fill(dt);

                    // Asignamos la fuente de datos al control solicitado
                    dGVMorosos.DataSource = dt;

                    // Opcional: Mejorar los encabezados de las columnas para el usuario
                    FormatearGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar el listado de morosos: " + ex.Message,
                                    "Error de Conexión",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }
        private void FormatearGrid()
        {
            if (dGVMorosos.Columns["id"] != null) dGVMorosos.Columns["id"].HeaderText = "Nro Socio";
            if (dGVMorosos.Columns["nombre"] != null) dGVMorosos.Columns["nombre"].HeaderText = "Nombre";
            if (dGVMorosos.Columns["apellido"] != null) dGVMorosos.Columns["apellido"].HeaderText = "Apellido";
            if (dGVMorosos.Columns["fechaVencimiento"] != null)
            {
                dGVMorosos.Columns["fechaVencimiento"].HeaderText = "F. Vencimiento";
                dGVMorosos.Columns["fechaVencimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarListadoMorosos();
        }
        private void Listado_de_Morosos_Load(object sender, EventArgs e)
        {
            CargarListadoMorosos();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
