namespace ProyectoClubNaval
{
    partial class FRR_AltaPersona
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
            LBL_AltaPersona = new Label();
            LBL_Nombre = new Label();
            LBL_Telefono = new Label();
            LBL_Direccion = new Label();
            LBL_Correo = new Label();
            LBL_Cargo = new Label();
            label7 = new Label();
            BUT_Guardar = new Button();
            COMBOX_Cargo = new ComboBox();
            PICBOX_ImgPerfil = new PictureBox();
            label8 = new Label();
            Seleccionar = new FileSystemWatcher();
            BUT_Seleccionar = new Button();
            OFDSeleccionar = new OpenFileDialog();
            TXTBOX_Nombre = new TextBox();
            TXTBOX_Telefono = new TextBox();
            TXTBOX_Direccion = new TextBox();
            TXTBOX_Correo = new TextBox();
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Seleccionar).BeginInit();
            SuspendLayout();
            // 
            // LBL_AltaPersona
            // 
            LBL_AltaPersona.AutoSize = true;
            LBL_AltaPersona.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            LBL_AltaPersona.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            LBL_AltaPersona.Location = new Point(30, 25);
            LBL_AltaPersona.Name = "LBL_AltaPersona";
            LBL_AltaPersona.Size = new Size(220, 40);
            LBL_AltaPersona.TabIndex = 0;
            LBL_AltaPersona.Text = "👤 Agregar Persona";
            LBL_AltaPersona.Click += label1_Click;
            // 
            // LBL_Nombre
            // 
            LBL_Nombre.AutoSize = true;
            LBL_Nombre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LBL_Nombre.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            LBL_Nombre.Location = new Point(30, 100);
            LBL_Nombre.Name = "LBL_Nombre";
            LBL_Nombre.RightToLeft = RightToLeft.No;
            LBL_Nombre.Size = new Size(78, 25);
            LBL_Nombre.TabIndex = 1;
            LBL_Nombre.Text = "Nombre";
            // 
            // LBL_Telefono
            // 
            LBL_Telefono.AutoSize = true;
            LBL_Telefono.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LBL_Telefono.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            LBL_Telefono.Location = new Point(30, 150);
            LBL_Telefono.Name = "LBL_Telefono";
            LBL_Telefono.Size = new Size(81, 25);
            LBL_Telefono.TabIndex = 2;
            LBL_Telefono.Text = "Teléfono";
            // 
            // LBL_Direccion
            // 
            LBL_Direccion.AutoSize = true;
            LBL_Direccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LBL_Direccion.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            LBL_Direccion.Location = new Point(30, 200);
            LBL_Direccion.Name = "LBL_Direccion";
            LBL_Direccion.Size = new Size(90, 25);
            LBL_Direccion.TabIndex = 3;
            LBL_Direccion.Text = "Dirección";
            // 
            // LBL_Correo
            // 
            LBL_Correo.AutoSize = true;
            LBL_Correo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LBL_Correo.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            LBL_Correo.Location = new Point(30, 250);
            LBL_Correo.Name = "LBL_Correo";
            LBL_Correo.Size = new Size(66, 25);
            LBL_Correo.TabIndex = 4;
            LBL_Correo.Text = "Correo";
            // 
            // LBL_Cargo
            // 
            LBL_Cargo.AutoSize = true;
            LBL_Cargo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LBL_Cargo.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            LBL_Cargo.Location = new Point(30, 300);
            LBL_Cargo.Name = "LBL_Cargo";
            LBL_Cargo.Size = new Size(60, 25);
            LBL_Cargo.TabIndex = 5;
            LBL_Cargo.Text = "Cargo";
            LBL_Cargo.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15F);
            label7.Location = new Point(664, 354);
            label7.Name = "label7";
            label7.Size = new Size(0, 35);
            label7.TabIndex = 6;
            label7.Click += label7_Click;
            // 
            // BUT_Guardar
            // 
            BUT_Guardar.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_Guardar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Guardar.ForeColor = System.Drawing.Color.White;
            BUT_Guardar.Location = new Point(30, 360);
            BUT_Guardar.Name = "BUT_Guardar";
            BUT_Guardar.Size = new Size(300, 45);
            BUT_Guardar.TabIndex = 7;
            BUT_Guardar.Text = "✓ Guardar Persona";
            BUT_Guardar.UseVisualStyleBackColor = false;
            BUT_Guardar.Click += BUT_Guardar_Click;
            // 
            // COMBOX_Cargo
            // 
            COMBOX_Cargo.BackColor = System.Drawing.Color.White;
            COMBOX_Cargo.DropDownStyle = ComboBoxStyle.DropDownList;
            COMBOX_Cargo.Font = new Font("Segoe UI", 10F);
            COMBOX_Cargo.FormattingEnabled = true;
            COMBOX_Cargo.Location = new Point(150, 300);
            COMBOX_Cargo.Name = "COMBOX_Cargo";
            COMBOX_Cargo.Size = new Size(180, 32);
            COMBOX_Cargo.TabIndex = 8;
            COMBOX_Cargo.SelectedIndexChanged += COMBOX_Cargo_SelectedIndexChanged;
            // 
            // PICBOX_ImgPerfil
            // 
            PICBOX_ImgPerfil.BorderStyle = BorderStyle.FixedSingle;
            PICBOX_ImgPerfil.Location = new Point(500, 100);
            PICBOX_ImgPerfil.Name = "PICBOX_ImgPerfil";
            PICBOX_ImgPerfil.Size = new Size(260, 290);
            PICBOX_ImgPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            PICBOX_ImgPerfil.TabIndex = 9;
            PICBOX_ImgPerfil.TabStop = false;
            PICBOX_ImgPerfil.Click += PICBOX_ImgPerfil_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15F);
            label8.Location = new Point(635, 136);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.No;
            label8.Size = new Size(0, 35);
            label8.TabIndex = 10;
            label8.Click += label8_Click;
            // 
            // Seleccionar
            // 
            Seleccionar.EnableRaisingEvents = true;
            Seleccionar.SynchronizingObject = BUT_Seleccionar;
            // 
            // BUT_Seleccionar
            // 
            BUT_Seleccionar.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            BUT_Seleccionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BUT_Seleccionar.ForeColor = System.Drawing.Color.White;
            BUT_Seleccionar.Location = new Point(500, 400);
            BUT_Seleccionar.Name = "BUT_Seleccionar";
            BUT_Seleccionar.Size = new Size(260, 30);
            BUT_Seleccionar.TabIndex = 15;
            BUT_Seleccionar.Text = "📷 Seleccionar Foto";
            BUT_Seleccionar.UseVisualStyleBackColor = false;
            BUT_Seleccionar.Click += button2_Click;
            // 
            // OFDSeleccionar
            // 
            OFDSeleccionar.FileName = "openFileDialog1";
            OFDSeleccionar.FileOk += OFDSeleccionar_FileOk;
            // 
            // TXTBOX_Nombre
            // 
            TXTBOX_Nombre.Font = new Font("Segoe UI", 10F);
            TXTBOX_Nombre.Location = new Point(150, 100);
            TXTBOX_Nombre.Name = "TXTBOX_Nombre";
            TXTBOX_Nombre.Size = new Size(300, 30);
            TXTBOX_Nombre.TabIndex = 11;
            TXTBOX_Nombre.TextChanged += textBox1_TextChanged;
            // 
            // TXTBOX_Telefono
            // 
            TXTBOX_Telefono.Font = new Font("Segoe UI", 10F);
            TXTBOX_Telefono.Location = new Point(150, 150);
            TXTBOX_Telefono.Name = "TXTBOX_Telefono";
            TXTBOX_Telefono.Size = new Size(300, 30);
            TXTBOX_Telefono.TabIndex = 12;
            TXTBOX_Telefono.TextChanged += TXTBOX_Telefono_TextChanged;
            // 
            // TXTBOX_Direccion
            // 
            TXTBOX_Direccion.Font = new Font("Segoe UI", 10F);
            TXTBOX_Direccion.Location = new Point(150, 200);
            TXTBOX_Direccion.Name = "TXTBOX_Direccion";
            TXTBOX_Direccion.Size = new Size(300, 30);
            TXTBOX_Direccion.TabIndex = 13;
            // 
            // TXTBOX_Correo
            // 
            TXTBOX_Correo.Font = new Font("Segoe UI", 10F);
            TXTBOX_Correo.Location = new Point(150, 250);
            TXTBOX_Correo.Name = "TXTBOX_Correo";
            TXTBOX_Correo.Size = new Size(300, 30);
            TXTBOX_Correo.TabIndex = 14;
            // 
            // FRR_AltaPersona
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(850, 450);
            Controls.Add(BUT_Seleccionar);
            Controls.Add(TXTBOX_Correo);
            Controls.Add(TXTBOX_Direccion);
            Controls.Add(TXTBOX_Telefono);
            Controls.Add(TXTBOX_Nombre);
            Controls.Add(label8);
            Controls.Add(PICBOX_ImgPerfil);
            Controls.Add(COMBOX_Cargo);
            Controls.Add(BUT_Guardar);
            Controls.Add(label7);
            Controls.Add(LBL_Cargo);
            Controls.Add(LBL_Correo);
            Controls.Add(LBL_Direccion);
            Controls.Add(LBL_Telefono);
            Controls.Add(LBL_Nombre);
            Controls.Add(LBL_AltaPersona);
            Name = "FRR_AltaPersona";
            Text = "Club Naval - Agregar Persona";
            Load += FRR_AltaPersona_Load;
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgPerfil).EndInit();
            ((System.ComponentModel.ISupportInitialize)Seleccionar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LBL_AltaPersona;
        private Label LBL_Nombre;
        private Label LBL_Telefono;
        private Label LBL_Direccion;
        private Label LBL_Correo;
        private Label LBL_Cargo;
        private Label label7;
        private Button BUT_Guardar;
        private ComboBox COMBOX_Cargo;
        private PictureBox PICBOX_ImgPerfil;
        private Label label8;
        private FileSystemWatcher Seleccionar;
        private OpenFileDialog OFDSeleccionar;
        private TextBox TXTBOX_Correo;
        private TextBox TXTBOX_Direccion;
        private TextBox TXTBOX_Telefono;
        private TextBox TXTBOX_Nombre;
        private Button BUT_Seleccionar;
    }
}