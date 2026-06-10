namespace ProyectoClubNaval
{
    partial class FRM_MenuPersonas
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
            button1 = new Button();
            BUT_ActualizarPersona = new Button();
            BUT_EliminarPersona = new Button();
            BUT_ConsultarPersonaPorId = new Button();
            BUT_ConsultarPersonasPorCargo = new Button();
            BUT_ConsultarPersonas = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = System.Drawing.Color.White;
            button1.Location = new Point(50, 100);
            button1.Name = "button1";
            button1.Size = new Size(300, 45);
            button1.TabIndex = 0;
            button1.Text = "➕ Agregar Persona";
            button1.UseVisualStyleBackColor = false;
            button1.Click += BUT_AgregarPersona_Click;
            // 
            // BUT_ActualizarPersona
            // 
            BUT_ActualizarPersona.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            BUT_ActualizarPersona.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_ActualizarPersona.ForeColor = System.Drawing.Color.White;
            BUT_ActualizarPersona.Location = new Point(50, 165);
            BUT_ActualizarPersona.Name = "BUT_ActualizarPersona";
            BUT_ActualizarPersona.Size = new Size(300, 45);
            BUT_ActualizarPersona.TabIndex = 1;
            BUT_ActualizarPersona.Text = "✏️ Actualizar Persona";
            BUT_ActualizarPersona.UseVisualStyleBackColor = false;
            BUT_ActualizarPersona.Click += BUT_ActualizarPersona_Click;
            // 
            // BUT_EliminarPersona
            // 
            BUT_EliminarPersona.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            BUT_EliminarPersona.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_EliminarPersona.ForeColor = System.Drawing.Color.White;
            BUT_EliminarPersona.Location = new Point(50, 230);
            BUT_EliminarPersona.Name = "BUT_EliminarPersona";
            BUT_EliminarPersona.Size = new Size(300, 45);
            BUT_EliminarPersona.TabIndex = 2;
            BUT_EliminarPersona.Text = "🗑️ Eliminar Persona";
            BUT_EliminarPersona.UseVisualStyleBackColor = false;
            BUT_EliminarPersona.Click += BUT_EliminarPersona_Click;
            // 
            // BUT_ConsultarPersonaPorId
            // 
            BUT_ConsultarPersonaPorId.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_ConsultarPersonaPorId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_ConsultarPersonaPorId.ForeColor = System.Drawing.Color.White;
            BUT_ConsultarPersonaPorId.Location = new Point(450, 100);
            BUT_ConsultarPersonaPorId.Name = "BUT_ConsultarPersonaPorId";
            BUT_ConsultarPersonaPorId.Size = new Size(300, 45);
            BUT_ConsultarPersonaPorId.TabIndex = 3;
            BUT_ConsultarPersonaPorId.Text = "🔍 Consultar por ID";
            BUT_ConsultarPersonaPorId.UseVisualStyleBackColor = false;
            BUT_ConsultarPersonaPorId.Click += BUT_ConsultarPersonaPorId_Click;
            // 
            // BUT_ConsultarPersonasPorCargo
            // 
            BUT_ConsultarPersonasPorCargo.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_ConsultarPersonasPorCargo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_ConsultarPersonasPorCargo.ForeColor = System.Drawing.Color.White;
            BUT_ConsultarPersonasPorCargo.Location = new Point(450, 165);
            BUT_ConsultarPersonasPorCargo.Name = "BUT_ConsultarPersonasPorCargo";
            BUT_ConsultarPersonasPorCargo.Size = new Size(300, 45);
            BUT_ConsultarPersonasPorCargo.TabIndex = 4;
            BUT_ConsultarPersonasPorCargo.Text = "📊 Consultar por Cargo";
            BUT_ConsultarPersonasPorCargo.UseVisualStyleBackColor = false;
            BUT_ConsultarPersonasPorCargo.Click += BUT_ConsultarPersonasPorCargo_Click;
            // 
            // BUT_ConsultarPersonas
            // 
            BUT_ConsultarPersonas.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            BUT_ConsultarPersonas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BUT_ConsultarPersonas.ForeColor = System.Drawing.Color.White;
            BUT_ConsultarPersonas.Location = new Point(450, 230);
            BUT_ConsultarPersonas.Name = "BUT_ConsultarPersonas";
            BUT_ConsultarPersonas.Size = new Size(300, 45);
            BUT_ConsultarPersonas.TabIndex = 5;
            BUT_ConsultarPersonas.Text = "📋 Consultar Todas";
            BUT_ConsultarPersonas.UseVisualStyleBackColor = false;
            BUT_ConsultarPersonas.Click += BUT_ConsultarPersonas_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(230, 20);
            label1.Name = "label1";
            label1.Size = new Size(340, 40);
            label1.TabIndex = 6;
            label1.Text = "👥 Gestión de Personas";
            // 
            // FRM_MenuPersonas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(BUT_ConsultarPersonas);
            Controls.Add(BUT_ConsultarPersonasPorCargo);
            Controls.Add(BUT_ConsultarPersonaPorId);
            Controls.Add(BUT_EliminarPersona);
            Controls.Add(BUT_ActualizarPersona);
            Controls.Add(button1);
            Name = "FRM_MenuPersonas";
            Text = "Club Naval - Gestión de Personas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button BUT_ActualizarPersona;
        private Button BUT_EliminarPersona;
        private Button BUT_ConsultarPersonaPorId;
        private Button BUT_ConsultarPersonasPorCargo;
        private Button BUT_ConsultarPersonas;
        private Label label1;
    }
}