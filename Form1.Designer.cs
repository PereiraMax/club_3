namespace Club
{
    partial class MenuGeneral
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuGeneral));
            btnSocio = new Button();
            button2 = new Button();
            btnConexion = new Button();
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // btnSocio
            // 
            btnSocio.BackColor = Color.LightCoral;
            btnSocio.Location = new Point(55, 74);
            btnSocio.Name = "btnSocio";
            btnSocio.Size = new Size(121, 38);
            btnSocio.TabIndex = 0;
            btnSocio.Text = "Socio";
            btnSocio.UseVisualStyleBackColor = false;
            btnSocio.Click += btnSocio_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.YellowGreen;
            button2.Location = new Point(55, 118);
            button2.Name = "button2";
            button2.Size = new Size(121, 42);
            button2.TabIndex = 1;
            button2.Text = "NoSocio";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnConexion
            // 
            btnConexion.Location = new Point(55, 267);
            btnConexion.Name = "btnConexion";
            btnConexion.Size = new Size(153, 47);
            btnConexion.TabIndex = 2;
            btnConexion.Text = "Conexión a Base de Datos";
            btnConexion.UseVisualStyleBackColor = true;
            btnConexion.Click += btnConexion_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Yellow;
            button1.Location = new Point(55, 166);
            button1.Name = "button1";
            button1.Size = new Size(121, 40);
            button1.TabIndex = 3;
            button1.Text = "Profesores";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.MediumPurple;
            button3.Location = new Point(55, 212);
            button3.Name = "button3";
            button3.Size = new Size(121, 40);
            button3.TabIndex = 4;
            button3.Text = "Actividades";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.SkyBlue;
            button4.Location = new Point(228, 267);
            button4.Name = "button4";
            button4.Size = new Size(153, 47);
            button4.TabIndex = 5;
            button4.Text = "Listado de Morosos";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // MenuGeneral
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(btnConexion);
            Controls.Add(button2);
            Controls.Add(btnSocio);
            Name = "MenuGeneral";
            Text = "Form1";
            Load += MenuGeneral_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnSocio;
        private Button button2;
        private Button btnConexion;
        private Button button1;
        private Button button3;
        private Button button4;
    }
}
