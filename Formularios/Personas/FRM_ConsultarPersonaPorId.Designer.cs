namespace ProyectoClubNaval
{
    partial class FRM_ConsultarPersonaPorId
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
            TXTBOX_IdPersona = new TextBox();
            TXTBOX_Nombre = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            TXTBOX_Correo = new TextBox();
            TXTBOX_Direccion = new TextBox();
            TXTBOX_Telefono = new TextBox();
            TXTBOX_Cargo = new TextBox();
            PICBOX_ImgPerfil = new PictureBox();
            BUT_Consultar = new Button();
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(180, 15);
            label1.Name = "label1";
            label1.Size = new Size(440, 40);
            label1.TabIndex = 0;
            label1.Text = "🔍 Consultar Persona por ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label2.Location = new Point(30, 80);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 1;
            label2.Text = "ID Persona";
            // 
            // TXTBOX_IdPersona
            // 
            TXTBOX_IdPersona.Font = new Font("Segoe UI", 10F);
            TXTBOX_IdPersona.Location = new Point(150, 80);
            TXTBOX_IdPersona.Name = "TXTBOX_IdPersona";
            TXTBOX_IdPersona.Size = new Size(200, 30);
            TXTBOX_IdPersona.TabIndex = 3;
            // 
            // TXTBOX_Nombre
            // 
            TXTBOX_Nombre.Location = new Point(139, 179);
            TXTBOX_Nombre.Name = "TXTBOX_Nombre";
            TXTBOX_Nombre.ReadOnly = true;
            TXTBOX_Nombre.Size = new Size(125, 27);
            TXTBOX_Nombre.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 182);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 5;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 231);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 6;
            label4.Text = "Teléfono: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(55, 277);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 7;
            label5.Text = "Dirección: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(55, 325);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 8;
            label6.Text = "Correo: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(55, 377);
            label7.Name = "label7";
            label7.Size = new Size(56, 20);
            label7.TabIndex = 9;
            label7.Text = "Cargo: ";
            // 
            // TXTBOX_Correo
            // 
            TXTBOX_Correo.Location = new Point(139, 322);
            TXTBOX_Correo.Name = "TXTBOX_Correo";
            TXTBOX_Correo.ReadOnly = true;
            TXTBOX_Correo.Size = new Size(125, 27);
            TXTBOX_Correo.TabIndex = 10;
            // 
            // TXTBOX_Direccion
            // 
            TXTBOX_Direccion.Location = new Point(139, 277);
            TXTBOX_Direccion.Name = "TXTBOX_Direccion";
            TXTBOX_Direccion.ReadOnly = true;
            TXTBOX_Direccion.Size = new Size(125, 27);
            TXTBOX_Direccion.TabIndex = 11;
            // 
            // TXTBOX_Telefono
            // 
            TXTBOX_Telefono.Location = new Point(139, 231);
            TXTBOX_Telefono.Name = "TXTBOX_Telefono";
            TXTBOX_Telefono.ReadOnly = true;
            TXTBOX_Telefono.Size = new Size(125, 27);
            TXTBOX_Telefono.TabIndex = 12;
            // 
            // TXTBOX_Cargo
            // 
            TXTBOX_Cargo.Location = new Point(139, 370);
            TXTBOX_Cargo.Name = "TXTBOX_Cargo";
            TXTBOX_Cargo.ReadOnly = true;
            TXTBOX_Cargo.Size = new Size(125, 27);
            TXTBOX_Cargo.TabIndex = 13;
            // 
            // PICBOX_ImgPerfil
            // 
            PICBOX_ImgPerfil.Location = new Point(465, 182);
            PICBOX_ImgPerfil.Name = "PICBOX_ImgPerfil";
            PICBOX_ImgPerfil.Size = new Size(174, 215);
            PICBOX_ImgPerfil.TabIndex = 14;
            PICBOX_ImgPerfil.TabStop = false;
            // 
            // BUT_Consultar
            // 
            BUT_Consultar.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_Consultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_Consultar.ForeColor = System.Drawing.Color.White;
            BUT_Consultar.Location = new Point(370, 80);
            BUT_Consultar.Name = "BUT_Consultar";
            BUT_Consultar.Size = new Size(140, 30);
            BUT_Consultar.TabIndex = 15;
            BUT_Consultar.Text = "🔍 Consultar";
            BUT_Consultar.UseVisualStyleBackColor = false;
            BUT_Consultar.Click += BUT_Consultar_Click_1;
            // 
            // FRM_ConsultarPersonaPorId
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(BUT_Consultar);
            Controls.Add(PICBOX_ImgPerfil);
            Controls.Add(TXTBOX_Cargo);
            Controls.Add(TXTBOX_Telefono);
            Controls.Add(TXTBOX_Direccion);
            Controls.Add(TXTBOX_Correo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(TXTBOX_Nombre);
            Controls.Add(TXTBOX_IdPersona);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FRM_ConsultarPersonaPorId";
            Text = "Club Naval - Consultar Persona";
            Load += FRM_ConsultarPersonaPorId_Load;
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox TXTBOX_IdPersona;
        private TextBox TXTBOX_Nombre;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox TXTBOX_Correo;
        private TextBox TXTBOX_Direccion;
        private TextBox TXTBOX_Telefono;
        private TextBox TXTBOX_Cargo;
        private PictureBox PICBOX_ImgPerfil;
        private Button BUT_Consultar;
    }
}