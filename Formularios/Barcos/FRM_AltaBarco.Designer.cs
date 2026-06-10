namespace ProyectoClubNaval.Formularios.Barcos
{
    partial class FRM_AltaBarco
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
            TXTBOX_Matricula = new TextBox();
            TXTBOX_IdOwner = new TextBox();
            TXTBOX_Cuota = new TextBox();
            TXTBOX_Nombre = new TextBox();
            TXTBOX_NoAmarre = new TextBox();
            PICBOX_ImgBarco = new PictureBox();
            BUT_SeleccionarFoto = new Button();
            BUT_Guardar = new Button();
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgBarco).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(240, 15);
            label1.Name = "label1";
            label1.Size = new Size(320, 40);
            label1.TabIndex = 0;
            label1.Text = "🚢 Agregar Barco";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label2.Location = new Point(30, 85);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 1;
            label2.Text = "Matrícula";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label3.Location = new Point(30, 135);
            label3.Name = "label3";
            label3.Size = new Size(100, 25);
            label3.TabIndex = 2;
            label3.Text = "No. Amarre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label4.Location = new Point(30, 185);
            label4.Name = "label4";
            label4.Size = new Size(120, 25);
            label4.TabIndex = 3;
            label4.Text = "Nombre Barco";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label5.Location = new Point(30, 235);
            label5.Name = "label5";
            label5.Size = new Size(60, 25);
            label5.TabIndex = 4;
            label5.Text = "Cuota";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label6.Location = new Point(30, 285);
            label6.Name = "label6";
            label6.Size = new Size(86, 25);
            label6.TabIndex = 5;
            label6.Text = "ID Dueño";
            // 
            // TXTBOX_Matricula
            // 
            TXTBOX_Matricula.Font = new Font("Segoe UI", 10F);
            TXTBOX_Matricula.Location = new Point(180, 85);
            TXTBOX_Matricula.Name = "TXTBOX_Matricula";
            TXTBOX_Matricula.Size = new Size(280, 30);
            TXTBOX_Matricula.TabIndex = 6;
            // 
            // TXTBOX_IdOwner
            // 
            TXTBOX_IdOwner.Font = new Font("Segoe UI", 10F);
            TXTBOX_IdOwner.Location = new Point(180, 285);
            TXTBOX_IdOwner.Name = "TXTBOX_IdOwner";
            TXTBOX_IdOwner.Size = new Size(280, 30);
            TXTBOX_IdOwner.TabIndex = 7;
            // 
            // TXTBOX_Cuota
            // 
            TXTBOX_Cuota.Font = new Font("Segoe UI", 10F);
            TXTBOX_Cuota.Location = new Point(180, 235);
            TXTBOX_Cuota.Name = "TXTBOX_Cuota";
            TXTBOX_Cuota.Size = new Size(280, 30);
            TXTBOX_Cuota.TabIndex = 8;
            // 
            // TXTBOX_Nombre
            // 
            TXTBOX_Nombre.Font = new Font("Segoe UI", 10F);
            TXTBOX_Nombre.Location = new Point(180, 185);
            TXTBOX_Nombre.Name = "TXTBOX_Nombre";
            TXTBOX_Nombre.Size = new Size(280, 30);
            TXTBOX_Nombre.TabIndex = 9;
            // 
            // TXTBOX_NoAmarre
            // 
            TXTBOX_NoAmarre.Font = new Font("Segoe UI", 10F);
            TXTBOX_NoAmarre.Location = new Point(180, 135);
            TXTBOX_NoAmarre.Name = "TXTBOX_NoAmarre";
            TXTBOX_NoAmarre.Size = new Size(280, 30);
            TXTBOX_NoAmarre.TabIndex = 10;
            // 
            // PICBOX_ImgBarco
            // 
            PICBOX_ImgBarco.BorderStyle = BorderStyle.FixedSingle;
            PICBOX_ImgBarco.Location = new Point(500, 85);
            PICBOX_ImgBarco.Name = "PICBOX_ImgBarco";
            PICBOX_ImgBarco.Size = new Size(270, 330);
            PICBOX_ImgBarco.SizeMode = PictureBoxSizeMode.StretchImage;
            PICBOX_ImgBarco.TabIndex = 12;
            PICBOX_ImgBarco.TabStop = false;
            // 
            // BUT_SeleccionarFoto
            // 
            BUT_SeleccionarFoto.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            BUT_SeleccionarFoto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_SeleccionarFoto.ForeColor = System.Drawing.Color.White;
            BUT_SeleccionarFoto.Location = new Point(500, 430);
            BUT_SeleccionarFoto.Name = "BUT_SeleccionarFoto";
            BUT_SeleccionarFoto.Size = new Size(270, 35);
            BUT_SeleccionarFoto.TabIndex = 13;
            BUT_SeleccionarFoto.Text = "📷 Seleccionar Foto";
            BUT_SeleccionarFoto.UseVisualStyleBackColor = false;
            BUT_SeleccionarFoto.Click += BUT_SeleccionarFoto_Click;
            // 
            // BUT_Guardar
            // 
            BUT_Guardar.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_Guardar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Guardar.ForeColor = System.Drawing.Color.White;
            BUT_Guardar.Location = new Point(30, 430);
            BUT_Guardar.Name = "BUT_Guardar";
            BUT_Guardar.Size = new Size(430, 35);
            BUT_Guardar.TabIndex = 14;
            BUT_Guardar.Text = "✓ Guardar Barco";
            BUT_Guardar.UseVisualStyleBackColor = false;
            BUT_Guardar.Click += BUT_Guardar_Click;
            // 
            // FRM_AltaBarco
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 485);
            Controls.Add(BUT_Guardar);
            Controls.Add(BUT_SeleccionarFoto);
            Controls.Add(PICBOX_ImgBarco);
            Controls.Add(TXTBOX_NoAmarre);
            Controls.Add(TXTBOX_Nombre);
            Controls.Add(TXTBOX_Cuota);
            Controls.Add(TXTBOX_IdOwner);
            Controls.Add(TXTBOX_Matricula);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FRM_AltaBarco";
            Text = "Club Naval - Agregar Barco";
            Load += FRM_AltaBarco_Load;
            ((System.ComponentModel.ISupportInitialize)PICBOX_ImgBarco).EndInit();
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
        private TextBox TXTBOX_Matricula;
        private TextBox TXTBOX_IdOwner;
        private TextBox TXTBOX_Cuota;
        private TextBox TXTBOX_Nombre;
        private TextBox TXTBOX_NoAmarre;
        private PictureBox PICBOX_ImgBarco;
        private Button BUT_SeleccionarFoto;
        private Button BUT_Guardar;
    }
}