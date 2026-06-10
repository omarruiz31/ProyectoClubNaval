namespace ProyectoClubNaval
{
    partial class FRM_ActualizarPersona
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
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            TXTBOX_IdPersona = new TextBox();
            TXTBOX_Nombre = new TextBox();
            TXTBOX_Telefono = new TextBox();
            TXTBOX_Direccion = new TextBox();
            TXTBOX_Correo = new TextBox();
            BUT_Actualizar = new Button();
            BUT_SeleccionarFoto = new Button();
            BUT_Buscar = new Button();
            COMBOX_Cargo = new ComboBox();
            PICBOX_ImgPerfil = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(250, 15);
            label1.Name = "label1";
            label1.Size = new Size(300, 40);
            label1.TabIndex = 0;
            label1.Text = "✏️ Actualizar Persona";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label2.Location = new Point(30, 280);
            label2.Name = "label2";
            label2.Size = new Size(60, 25);
            label2.TabIndex = 1;
            label2.Text = "Cargo";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label3.Location = new Point(30, 240);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 2;
            label3.Text = "Correo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label4.Location = new Point(30, 200);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 3;
            label4.Text = "Dirección";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label5.Location = new Point(30, 160);
            label5.Name = "label5";
            label5.Size = new Size(81, 25);
            label5.TabIndex = 4;
            label5.Text = "Teléfono";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label6.Location = new Point(30, 120);
            label6.Name = "label6";
            label6.Size = new Size(78, 25);
            label6.TabIndex = 5;
            label6.Text = "Nombre";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label7.Location = new Point(30, 80);
            label7.Name = "label7";
            label7.Size = new Size(84, 25);
            label7.TabIndex = 6;
            label7.Text = "ID Persona";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label8.Location = new Point(500, 65);
            label8.Name = "label8";
            label8.Size = new Size(42, 25);
            label8.TabIndex = 7;
            label8.Text = "Foto";
            // 
            // TXTBOX_IdPersona
            // 
            TXTBOX_IdPersona.Font = new Font("Segoe UI", 10F);
            TXTBOX_IdPersona.Location = new Point(140, 80);
            TXTBOX_IdPersona.Name = "TXTBOX_IdPersona";
            TXTBOX_IdPersona.Size = new Size(150, 30);
            TXTBOX_IdPersona.TabIndex = 8;
            // 
            // TXTBOX_Nombre
            // 
            TXTBOX_Nombre.Font = new Font("Segoe UI", 10F);
            TXTBOX_Nombre.Location = new Point(140, 120);
            TXTBOX_Nombre.Name = "TXTBOX_Nombre";
            TXTBOX_Nombre.Size = new Size(300, 30);
            TXTBOX_Nombre.TabIndex = 9;
            // 
            // TXTBOX_Telefono
            // 
            TXTBOX_Telefono.Font = new Font("Segoe UI", 10F);
            TXTBOX_Telefono.Location = new Point(140, 160);
            TXTBOX_Telefono.Name = "TXTBOX_Telefono";
            TXTBOX_Telefono.Size = new Size(300, 30);
            TXTBOX_Telefono.TabIndex = 10;
            // 
            // TXTBOX_Direccion
            // 
            TXTBOX_Direccion.Font = new Font("Segoe UI", 10F);
            TXTBOX_Direccion.Location = new Point(140, 200);
            TXTBOX_Direccion.Name = "TXTBOX_Direccion";
            TXTBOX_Direccion.Size = new Size(300, 30);
            TXTBOX_Direccion.TabIndex = 11;
            // 
            // TXTBOX_Correo
            // 
            TXTBOX_Correo.Font = new Font("Segoe UI", 10F);
            TXTBOX_Correo.Location = new Point(140, 240);
            TXTBOX_Correo.Name = "TXTBOX_Correo";
            TXTBOX_Correo.Size = new Size(300, 30);
            TXTBOX_Correo.TabIndex = 13;
            // 
            // BUT_Actualizar
            // 
            BUT_Actualizar.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_Actualizar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Actualizar.ForeColor = System.Drawing.Color.White;
            BUT_Actualizar.Location = new Point(30, 395);
            BUT_Actualizar.Name = "BUT_Actualizar";
            BUT_Actualizar.Size = new Size(250, 40);
            BUT_Actualizar.TabIndex = 14;
            BUT_Actualizar.Text = "✓ Actualizar Persona";
            BUT_Actualizar.UseVisualStyleBackColor = false;
            BUT_Actualizar.Click += BUT_Actualizar_Click;
            // 
            // BUT_SeleccionarFoto
            // 
            BUT_SeleccionarFoto.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            BUT_SeleccionarFoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BUT_SeleccionarFoto.ForeColor = System.Drawing.Color.White;
            BUT_SeleccionarFoto.Location = new Point(500, 380);
            BUT_SeleccionarFoto.Name = "BUT_SeleccionarFoto";
            BUT_SeleccionarFoto.Size = new Size(250, 35);
            BUT_SeleccionarFoto.TabIndex = 15;
            BUT_SeleccionarFoto.Text = "📷 Seleccionar Foto";
            BUT_SeleccionarFoto.UseVisualStyleBackColor = false;
            BUT_SeleccionarFoto.Click += BUT_SeleccionarFoto_Click;
            // 
            // BUT_Buscar
            // 
            BUT_Buscar.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_Buscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_Buscar.ForeColor = System.Drawing.Color.White;
            BUT_Buscar.Location = new Point(310, 80);
            BUT_Buscar.Name = "BUT_Buscar";
            BUT_Buscar.Size = new Size(130, 30);
            BUT_Buscar.TabIndex = 16;
            BUT_Buscar.Text = "🔍 Buscar";
            BUT_Buscar.UseVisualStyleBackColor = false;
            BUT_Buscar.Click += BUT_Buscar_Click;
            // 
            // COMBOX_Cargo
            // 
            COMBOX_Cargo.BackColor = System.Drawing.Color.White;
            COMBOX_Cargo.Font = new Font("Segoe UI", 10F);
            COMBOX_Cargo.FormattingEnabled = true;
            COMBOX_Cargo.Location = new Point(140, 280);
            COMBOX_Cargo.Name = "COMBOX_Cargo";
            COMBOX_Cargo.Size = new Size(300, 32);
            COMBOX_Cargo.TabIndex = 17;
            // 
            // PICBOX_ImgPerfil
            // 
            PICBOX_ImgPerfil.BorderStyle = BorderStyle.FixedSingle;
            PICBOX_ImgPerfil.Location = new Point(500, 100);
            PICBOX_ImgPerfil.Name = "PICBOX_ImgPerfil";
            PICBOX_ImgPerfil.Size = new Size(250, 270);
            PICBOX_ImgPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            PICBOX_ImgPerfil.TabIndex = 18;
            PICBOX_ImgPerfil.TabStop = false;
            // 
            // FRM_ActualizarPersona
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(PICBOX_ImgPerfil);
            Controls.Add(COMBOX_Cargo);
            Controls.Add(BUT_Buscar);
            Controls.Add(BUT_SeleccionarFoto);
            Controls.Add(BUT_Actualizar);
            Controls.Add(TXTBOX_Correo);
            Controls.Add(TXTBOX_Direccion);
            Controls.Add(TXTBOX_Telefono);
            Controls.Add(TXTBOX_Nombre);
            Controls.Add(TXTBOX_IdPersona);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FRM_ActualizarPersona";
            Text = "Club Naval - Actualizar Persona";
            Load += FRM_ActualizarPersona_Load;
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox TXTBOX_IdPersona;
        private TextBox TXTBOX_Nombre;
        private TextBox TXTBOX_Telefono;
        private TextBox TXTBOX_Direccion;
        private TextBox textBox5;
        private TextBox TXTBOX_Correo;
        private Button BUT_Actualizar;
        private Button BUT_SeleccionarFoto;
        private Button BUT_Buscar;
        private ComboBox COMBOX_Cargo;
        private PictureBox PICBOX_ImgPerfil;
    }
}