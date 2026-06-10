namespace ProyectoClubNaval
{
    partial class FRM_Principal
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
            BUT_Barcos = new Button();
            BUT_Personas = new Button();
            BUT_Salidas = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // BUT_Barcos
            // 
            BUT_Barcos.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_Barcos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Barcos.ForeColor = System.Drawing.Color.White;
            BUT_Barcos.Location = new Point(50, 280);
            BUT_Barcos.Name = "BUT_Barcos";
            BUT_Barcos.Size = new Size(200, 50);
            BUT_Barcos.TabIndex = 0;
            BUT_Barcos.Text = "🚢 Barcos";
            BUT_Barcos.UseVisualStyleBackColor = false;
            BUT_Barcos.Click += BUT_Barcos_Click;
            // 
            // BUT_Personas
            // 
            BUT_Personas.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_Personas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Personas.ForeColor = System.Drawing.Color.White;
            BUT_Personas.Location = new Point(300, 280);
            BUT_Personas.Name = "BUT_Personas";
            BUT_Personas.Size = new Size(200, 50);
            BUT_Personas.TabIndex = 1;
            BUT_Personas.Text = "👥 Personas";
            BUT_Personas.UseVisualStyleBackColor = false;
            BUT_Personas.Click += BUT_Personas_Click;
            // 
            // BUT_Salidas
            // 
            BUT_Salidas.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_Salidas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Salidas.ForeColor = System.Drawing.Color.White;
            BUT_Salidas.Location = new Point(550, 280);
            BUT_Salidas.Name = "BUT_Salidas";
            BUT_Salidas.Size = new Size(200, 50);
            BUT_Salidas.TabIndex = 2;
            BUT_Salidas.Text = "⛵ Salidas";
            BUT_Salidas.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(150, 50);
            label1.Name = "label1";
            label1.Size = new Size(500, 45);
            label1.TabIndex = 3;
            label1.Text = "🌊 Club Naval Titanic";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            label2.Location = new Point(220, 150);
            label2.Name = "label2";
            label2.Size = new Size(360, 32);
            label2.TabIndex = 4;
            label2.Text = "¿Qué deseas hacer hoy?";
            label2.Click += label2_Click;
            // 
            // FRM_Principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BUT_Salidas);
            Controls.Add(BUT_Personas);
            Controls.Add(BUT_Barcos);
            Name = "FRM_Principal";
            Text = "Club Naval - Sistema de Gestión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BUT_Barcos;
        private Button BUT_Personas;
        private Button BUT_Salidas;
        private Label label1;
        private Label label2;
    }
}