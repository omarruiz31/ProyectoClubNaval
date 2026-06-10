namespace ProyectoClubNaval
{
    partial class FRM_ConsultarPersonas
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
            DGV_Personas = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)DGV_Personas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(350, 15);
            label1.Name = "label1";
            label1.Size = new Size(410, 40);
            label1.TabIndex = 0;
            label1.Text = "📋 Consultar Todas las Personas";
            // 
            // DGV_Personas
            // 
            DGV_Personas.BackgroundColor = System.Drawing.Color.White;
            DGV_Personas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Personas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            DGV_Personas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGV_Personas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            DGV_Personas.Location = new Point(20, 100);
            DGV_Personas.Name = "DGV_Personas";
            DGV_Personas.RowHeadersWidth = 51;
            DGV_Personas.Size = new Size(1070, 300);
            DGV_Personas.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.ForeColor = System.Drawing.Color.White;
            button1.Location = new Point(400, 60);
            button1.Name = "button1";
            button1.Size = new Size(310, 32);
            button1.TabIndex = 2;
            button1.Text = "🔄 Cargar Todas las Personas";
            button1.UseVisualStyleBackColor = false;
            button1.Click += BUT_Consultar_Click;
            // 
            // FRM_ConsultarPersonas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(1111, 450);
            Controls.Add(button1);
            Controls.Add(DGV_Personas);
            Controls.Add(label1);
            Name = "FRM_ConsultarPersonas";
            Text = "Club Naval - Consultar Personas";
            Load += FRM_ConsultarPersonas_Load;
            ((System.ComponentModel.ISupportInitialize)DGV_Personas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView DGV_Personas;
        private Button button1;
    }
}