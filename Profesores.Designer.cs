namespace Club
{
    partial class Profesores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnElminar = new Button();
            btnModificar = new Button();
            dgvProfesores = new DataGridView();
            btnExit = new Button();
            btnBuscar = new Button();
            btnNew = new Button();
            txtEspecialidad = new TextBox();
            txtApellido = new TextBox();
            txtName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtSueldo = new TextBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProfesores).BeginInit();
            SuspendLayout();
            // 
            // btnElminar
            // 
            btnElminar.Location = new Point(231, 334);
            btnElminar.Name = "btnElminar";
            btnElminar.Size = new Size(75, 23);
            btnElminar.TabIndex = 23;
            btnElminar.Text = "Eliminar";
            btnElminar.UseVisualStyleBackColor = true;
            btnElminar.Click += btnElminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(125, 334);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 22;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // dgvProfesores
            // 
            dgvProfesores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProfesores.Location = new Point(362, 93);
            dgvProfesores.Name = "dgvProfesores";
            dgvProfesores.Size = new Size(411, 264);
            dgvProfesores.TabIndex = 21;
            dgvProfesores.CellClick += dgvProfesores_CellClick;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(269, 280);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 20;
            btnExit.Text = "Regresar";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(175, 280);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 19;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(79, 280);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(75, 23);
            btnNew.TabIndex = 18;
            btnNew.Text = "Nuevo";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(103, 190);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.PlaceholderText = "Especialidad";
            txtEspecialidad.Size = new Size(187, 23);
            txtEspecialidad.TabIndex = 17;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(103, 144);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "Apellido";
            txtApellido.Size = new Size(187, 23);
            txtApellido.TabIndex = 16;
            // 
            // txtName
            // 
            txtName.Location = new Point(103, 101);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "nombre";
            txtName.Size = new Size(187, 23);
            txtName.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 193);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 14;
            label3.Text = "Especialidad";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 147);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 13;
            label2.Text = "Apellido";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 109);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 12;
            label1.Text = "Nombre";
            // 
            // txtSueldo
            // 
            txtSueldo.Location = new Point(103, 229);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.PlaceholderText = "Sueldo";
            txtSueldo.Size = new Size(187, 23);
            txtSueldo.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 232);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 24;
            label4.Text = "Sueldo";
            // 
            // Profesores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Yellow;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSueldo);
            Controls.Add(label4);
            Controls.Add(btnElminar);
            Controls.Add(btnModificar);
            Controls.Add(dgvProfesores);
            Controls.Add(btnExit);
            Controls.Add(btnBuscar);
            Controls.Add(btnNew);
            Controls.Add(txtEspecialidad);
            Controls.Add(txtApellido);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Profesores";
            Text = "Profesores";
            Load += Profesores_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProfesores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnElminar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button btnElminar;
        private Button btnModificar;
        private DataGridView dgvProfesores;
        private Button btnExit;
        private Button btnBuscar;
        private Button btnNew;
        private TextBox txtEspecialidad;
        private TextBox txtApellido;
        private TextBox txtName;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtSueldo;
        private Label label4;
    }
}