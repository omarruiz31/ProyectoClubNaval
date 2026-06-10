namespace ProyectoClubNaval
{
    partial class FRM_EliminarPersona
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
            BUT_Eliminar = new Button();
            label1 = new Label();
            TXTBOX_IdPersona = new TextBox();
            IDPersona = new Label();
            SuspendLayout();
            // 
            // BUT_Eliminar
            // 
            BUT_Eliminar.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            BUT_Eliminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BUT_Eliminar.ForeColor = System.Drawing.Color.White;
            BUT_Eliminar.Location = new Point(280, 250);
            BUT_Eliminar.Name = "BUT_Eliminar";
            BUT_Eliminar.Size = new Size(240, 50);
            BUT_Eliminar.TabIndex = 0;
            BUT_Eliminar.Text = "🗑️ Eliminar Persona";
            BUT_Eliminar.UseVisualStyleBackColor = false;
            BUT_Eliminar.Click += BUT_Eliminar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(240, 40);
            label1.Name = "label1";
            label1.Size = new Size(320, 40);
            label1.TabIndex = 1;
            label1.Text = "⚠️ Eliminar Persona";
            // 
            // TXTBOX_IdPersona
            // 
            TXTBOX_IdPersona.Font = new Font("Segoe UI", 11F);
            TXTBOX_IdPersona.Location = new Point(220, 140);
            TXTBOX_IdPersona.Name = "TXTBOX_IdPersona";
            TXTBOX_IdPersona.Size = new Size(360, 32);
            TXTBOX_IdPersona.TabIndex = 2;
            // 
            // IDPersona
            // 
            IDPersona.AutoSize = true;
            IDPersona.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            IDPersona.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            IDPersona.Location = new Point(70, 143);
            IDPersona.Name = "IDPersona";
            IDPersona.Size = new Size(130, 28);
            IDPersona.TabIndex = 3;
            IDPersona.Text = "ID Persona";
            IDPersona.Click += label2_Click;
            // 
            // FRM_EliminarPersona
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(800, 450);
            Controls.Add(IDPersona);
            Controls.Add(TXTBOX_IdPersona);
            Controls.Add(label1);
            Controls.Add(BUT_Eliminar);
            Name = "FRM_EliminarPersona";
            Text = "Club Naval - Eliminar Persona";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BUT_Eliminar;
        private Label label1;
        private TextBox TXTBOX_IdPersona;
        private Label IDPersona;
    }
}