namespace Club
{
    partial class frmValidacionUsuario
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
            pictureBox1 = new PictureBox();
            lbltxt1 = new Label();
            lbltxtpass = new Label();
            txtUsuario = new TextBox();
            txtPass = new TextBox();
            btnAceptar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.usuarioclave;
            pictureBox1.Location = new Point(53, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(295, 177);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lbltxt1
            // 
            lbltxt1.AutoSize = true;
            lbltxt1.Location = new Point(415, 57);
            lbltxt1.Name = "lbltxt1";
            lbltxt1.Size = new Size(53, 15);
            lbltxt1.TabIndex = 1;
            lbltxt1.Text = "Usuario :";
            lbltxt1.Click += lbltxt1_Click;
            // 
            // lbltxtpass
            // 
            lbltxtpass.AutoSize = true;
            lbltxtpass.Location = new Point(395, 98);
            lbltxtpass.Name = "lbltxtpass";
            lbltxtpass.Size = new Size(73, 15);
            lbltxtpass.TabIndex = 2;
            lbltxtpass.Text = "Contraseña: ";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(484, 49);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Usuario";
            txtUsuario.Size = new Size(195, 23);
            txtUsuario.TabIndex = 3;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(484, 90);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "password";
            txtPass.Size = new Size(195, 23);
            txtPass.TabIndex = 4;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(604, 148);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // frmValidacionUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 271);
            Controls.Add(btnAceptar);
            Controls.Add(txtPass);
            Controls.Add(txtUsuario);
            Controls.Add(lbltxtpass);
            Controls.Add(lbltxt1);
            Controls.Add(pictureBox1);
            Name = "frmValidacionUsuario";
            Text = "Validacion de Usuario";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lbltxt1;
        private Label lbltxtpass;
        private TextBox txtUsuario;
        private TextBox txtPass;
        private Button btnAceptar;
    }
}