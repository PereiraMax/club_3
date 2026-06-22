using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Club
{
    public partial class Conexion : Form
    {
        
        ConexionDB conexionDB1 = new ConexionDB();
        public Conexion(ConexionDB conexion)
        {
            InitializeComponent();
            this.conexionDB1 = conexion;

        }

        private void Conexion_Load(object sender, EventArgs e)
        {

        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            conexionDB1.server = "localhost";
            conexionDB1.database = "club";
            conexionDB1.uid = "root";
            conexionDB1.pwd = "";
            txtIp.Text = conexionDB1.server;
            txtPuerto.Text = conexionDB1.database;
            txtUser.Text = conexionDB1.uid;
            txtPass.Text = conexionDB1.pwd;
            txtPatch.Text = conexionDB1.ConnectionString;
            this.Close();
        }
        public ConexionDB getConexionDB()
        {
            return this.conexionDB1;
        }
        private void btnCambiar_Click(object sender, EventArgs e)
        {
            conexionDB1.server = txtIp.Text;
            conexionDB1.database = txtPuerto.Text;
            conexionDB1.uid = txtUser.Text;
            conexionDB1.pwd = txtPass.Text;
            txtPatch.Text = conexionDB1.ConnectionString;
            this.Close();
        }
    }
}
