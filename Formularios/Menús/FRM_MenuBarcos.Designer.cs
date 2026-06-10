namespace ProyectoClubNaval.Formularios.Menús
{
    partial class FRM_MenuBarcos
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
            BUT_AgregarBarco = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(250, 25);
            label1.Name = "label1";
            label1.Size = new Size(300, 40);
            label1.TabIndex = 7;
            label1.Text = "🚢 Gestión de Barcos";
            // 
            // BUT_AgregarBarco
            // 
            BUT_AgregarBarco.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_AgregarBarco.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_AgregarBarco.ForeColor = System.Drawing.Color.White;
            BUT_AgregarBarco.Location = new Point(50, 100);
            BUT_AgregarBarco.Name = "BUT_AgregarBarco";
            BUT_AgregarBarco.Size = new Size(300, 45);
            BUT_AgregarBarco.TabIndex = 8;
            BUT_AgregarBarco.Text = "➕ Agregar Barco";
            BUT_AgregarBarco.UseVisualStyleBackColor = false;
            BUT_AgregarBarco.Click += BUT_AgregarBarco_Click;
            // 
            // button2
            // 
            button2.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.ForeColor = System.Drawing.Color.White;
            button2.Location = new Point(50, 165);
            button2.Name = "button2";
            button2.Size = new Size(300, 45);
            button2.TabIndex = 9;
            button2.Text = "✏️ Actualizar Barco";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button3.ForeColor = System.Drawing.Color.White;
            button3.Location = new Point(50, 230);
            button3.Name = "button3";
            button3.Size = new Size(300, 45);
            button3.TabIndex = 10;
            button3.Text = "🗑️ Eliminar Barco";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button4.ForeColor = System.Drawing.Color.White;
            button4.Location = new Point(450, 100);
            button4.Name = "button4";
            button4.Size = new Size(300, 45);
            button4.TabIndex = 11;
            button4.Text = "🔍 Consultar Barco por ID";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button5.ForeColor = System.Drawing.Color.White;
            button5.Location = new Point(450, 165);
            button5.Name = "button5";
            button5.Size = new Size(300, 45);
            button5.TabIndex = 12;
            button5.Text = "📋 Ver Todos los Barcos";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            button6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button6.ForeColor = System.Drawing.Color.White;
            button6.Location = new Point(450, 230);
            button6.Name = "button6";
            button6.Size = new Size(300, 45);
            button6.TabIndex = 13;
            button6.Text = "👤 Barcos por Dueño";
            button6.UseVisualStyleBackColor = false;
            // 
            // FRM_MenuBarcos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(BUT_AgregarBarco);
            Controls.Add(label1);
            Name = "FRM_MenuBarcos";
            Text = "Club Naval - Gestión de Barcos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button BUT_AgregarBarco;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}