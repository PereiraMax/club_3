namespace Club
{
    partial class Conexion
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
            btnDefault = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtIp = new TextBox();
            txtPuerto = new TextBox();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnCambiar = new Button();
            txtPatch = new Label();
            SuspendLayout();
            // 
            // btnDefault
            // 
            btnDefault.Location = new Point(193, 200);
            btnDefault.Name = "btnDefault";
            btnDefault.Size = new Size(75, 23);
            btnDefault.TabIndex = 0;
            btnDefault.Text = "Default";
            btnDefault.UseVisualStyleBackColor = true;
            btnDefault.Click += btnDefault_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(103, 45);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 1;
            label1.Text = "Servidor IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(103, 73);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 2;
            label2.Text = "DataBase";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(103, 105);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 3;
            label3.Text = "Usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(103, 139);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 4;
            label4.Text = "Clave";
            // 
            // txtIp
            // 
            txtIp.Location = new Point(193, 37);
            txtIp.Name = "txtIp";
            txtIp.PlaceholderText = "127.0.0.1";
            txtIp.Size = new Size(209, 23);
            txtIp.TabIndex = 5;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(193, 66);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.PlaceholderText = "club";
            txtPuerto.Size = new Size(209, 23);
            txtPuerto.TabIndex = 6;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(193, 97);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "root";
            txtUser.Size = new Size(209, 23);
            txtUser.TabIndex = 7;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(193, 131);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(209, 23);
            txtPass.TabIndex = 8;
            // 
            // btnCambiar
            // 
            btnCambiar.Location = new Point(327, 200);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(75, 23);
            btnCambiar.TabIndex = 9;
            btnCambiar.Text = "Cambiar";
            btnCambiar.UseVisualStyleBackColor = true;
            btnCambiar.Click += btnCambiar_Click;
            // 
            // txtPatch
            // 
            txtPatch.AutoSize = true;
            txtPatch.Location = new Point(193, 262);
            txtPatch.Name = "txtPatch";
            txtPatch.Size = new Size(99, 15);
            txtPatch.TabIndex = 10;
            txtPatch.Text = "Patch Conexion...";
            // 
            // Conexion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPatch);
            Controls.Add(btnCambiar);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(txtPuerto);
            Controls.Add(txtIp);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDefault);
            Name = "Conexion";
            Text = "Conexion";
            Load += Conexion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDefault;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtIp;
        private TextBox txtPuerto;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnCambiar;
        private Label txtPatch;
    }
}