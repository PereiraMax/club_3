namespace Club
{
    partial class Listado_de_Morosos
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
            dGVMorosos = new DataGridView();
            btnActualizar = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dGVMorosos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(179, 19);
            label1.Name = "label1";
            label1.Size = new Size(422, 65);
            label1.TabIndex = 0;
            label1.Text = "Listado de Morosos";
            // 
            // dGVMorosos
            // 
            dGVMorosos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGVMorosos.Location = new Point(188, 105);
            dGVMorosos.Name = "dGVMorosos";
            dGVMorosos.Size = new Size(395, 150);
            dGVMorosos.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(645, 45);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(132, 39);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(645, 105);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(132, 39);
            btnExit.TabIndex = 3;
            btnExit.Text = "Regresar ";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Listado_de_Morosos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumPurple;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnActualizar);
            Controls.Add(dGVMorosos);
            Controls.Add(label1);
            Name = "Listado_de_Morosos";
            Text = "Listado_de_Morosos";
            Load += Listado_de_Morosos_Load;
            ((System.ComponentModel.ISupportInitialize)dGVMorosos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dGVMorosos;
        private Button btnActualizar;
        private Button btnExit;
    }
}