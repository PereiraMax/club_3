namespace Club
{
    partial class Nosocios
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtName = new TextBox();
            txtApellido = new TextBox();
            txtPhone = new TextBox();
            btnNew = new Button();
            button2 = new Button();
            button3 = new Button();
            dgvNoSocios = new DataGridView();
            btnModificar = new Button();
            btnElminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNoSocios).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 56);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            label1.Click += this.label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 94);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido";
            label2.Click += this.label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 140);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Teléfono";
            label3.Click += this.label3_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(117, 48);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "nombre";
            txtName.Size = new Size(187, 23);
            txtName.TabIndex = 3;
            txtName.TextChanged += this.txtName_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(117, 91);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "Apellido";
            txtApellido.Size = new Size(187, 23);
            txtApellido.TabIndex = 4;
            txtApellido.TextChanged += this.txtApellido_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(117, 137);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Teléfono";
            txtPhone.Size = new Size(187, 23);
            txtPhone.TabIndex = 5;
            txtPhone.TextChanged += this.txtPhone_TextChanged;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(93, 227);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(75, 23);
            btnNew.TabIndex = 6;
            btnNew.Text = "Nuevo";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // button2
            // 
            button2.Location = new Point(189, 227);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "Buscar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(283, 227);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 8;
            button3.Text = "Regresar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dgvNoSocios
            // 
            dgvNoSocios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNoSocios.Location = new Point(376, 40);
            dgvNoSocios.Name = "dgvNoSocios";
            dgvNoSocios.Size = new Size(411, 264);
            dgvNoSocios.TabIndex = 9;
            dgvNoSocios.CellClick += dgvNoSocios_CellClick;
            dgvNoSocios.CellContentClick += dgvNoSocios_CellContentClick;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(139, 281);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 10;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnElminar
            // 
            btnElminar.Location = new Point(245, 281);
            btnElminar.Name = "btnElminar";
            btnElminar.Size = new Size(75, 23);
            btnElminar.TabIndex = 11;
            btnElminar.Text = "Eliminar";
            btnElminar.UseVisualStyleBackColor = true;
            btnElminar.Click += btnElminar_Click;
            // 
            // Nosocios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GreenYellow;
            ClientSize = new Size(800, 450);
            Controls.Add(btnElminar);
            Controls.Add(btnModificar);
            Controls.Add(dgvNoSocios);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnNew);
            Controls.Add(txtPhone);
            Controls.Add(txtApellido);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Nosocios";
            Text = "Nosocios";
            Load += Nosocios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNoSocios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtName;
        private TextBox txtApellido;
        private TextBox txtPhone;
        private Button btnNew;
        private Button button2;
        private Button button3;
        private DataGridView dgvNoSocios;
        private Button btnModificar;
        private Button btnElminar;
    }
}