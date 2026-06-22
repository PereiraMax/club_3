namespace Club
{
    partial class Actividad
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
            dgvActividades = new DataGridView();
            btnExit = new Button();
            btnBuscar = new Button();
            btnNew = new Button();
            txtHorario = new TextBox();
            txtName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            listProfesores = new ListBox();
            ((System.ComponentModel.ISupportInitialize)dgvActividades).BeginInit();
            SuspendLayout();
            // 
            // btnElminar
            // 
            btnElminar.Location = new Point(231, 334);
            btnElminar.Name = "btnElminar";
            btnElminar.Size = new Size(75, 23);
            btnElminar.TabIndex = 37;
            btnElminar.Text = "Eliminar";
            btnElminar.UseVisualStyleBackColor = true;
            btnElminar.Click += btnElminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(125, 334);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 36;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // dgvActividades
            // 
            dgvActividades.AccessibleRole = AccessibleRole.None;
            dgvActividades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActividades.Location = new Point(362, 93);
            dgvActividades.Name = "dgvActividades";
            dgvActividades.Size = new Size(411, 264);
            dgvActividades.TabIndex = 35;
            dgvActividades.CellClick += dgvActividades_CellClick;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(269, 280);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 34;
            btnExit.Text = "Regresar";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(175, 280);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 33;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(79, 280);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(75, 23);
            btnNew.TabIndex = 32;
            btnNew.Text = "Nuevo";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtHorario
            // 
            txtHorario.Location = new Point(103, 144);
            txtHorario.Name = "txtHorario";
            txtHorario.PlaceholderText = "Apellido";
            txtHorario.Size = new Size(187, 23);
            txtHorario.TabIndex = 30;
            // 
            // txtName
            // 
            txtName.Location = new Point(103, 101);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "nombre";
            txtName.Size = new Size(187, 23);
            txtName.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 193);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 28;
            label3.Text = "Profesor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 147);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 27;
            label2.Text = "Horario";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 109);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 26;
            label1.Text = "Nombre";
            // 
            // listProfesores
            // 
            listProfesores.FormattingEnabled = true;
            listProfesores.Location = new Point(102, 193);
            listProfesores.Name = "listProfesores";
            listProfesores.Size = new Size(188, 79);
            listProfesores.TabIndex = 38;
            // 
            // Actividad
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listProfesores);
            Controls.Add(btnElminar);
            Controls.Add(btnModificar);
            Controls.Add(dgvActividades);
            Controls.Add(btnExit);
            Controls.Add(btnBuscar);
            Controls.Add(btnNew);
            Controls.Add(txtHorario);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Actividad";
            Text = "Actividad";
            Load += Actividad_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActividades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnElminar;
        private Button btnModificar;
        private DataGridView dgvActividades;
        private Button btnExit;
        private Button btnBuscar;
        private Button btnNew;
        private TextBox txtHorario;
        private TextBox txtName;
        private Label label3;
        private Label label2;
        private Label label1;
        private ListBox listProfesores;
    }
}