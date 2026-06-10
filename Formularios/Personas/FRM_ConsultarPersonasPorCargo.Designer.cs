namespace ProyectoClubNaval
{
    partial class FRM_ConsultarPersonasPorCargo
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
            COMBOX_Cargo = new ComboBox();
            BUT_Consultar = new Button();
            DGV_Personas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGV_Personas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
            label1.Location = new Point(300, 15);
            label1.Name = "label1";
            label1.Size = new Size(525, 40);
            label1.TabIndex = 0;
            label1.Text = "📊 Consultar Personas por Cargo";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(91, 140);
            label2.Name = "label2";
            label2.Size = new Size(69, 28);
            label2.TabIndex = 1;
            label2.Text = "Cargo:";
            // 
            // COMBOX_Cargo
            // 
            COMBOX_Cargo.FormattingEnabled = true;
            COMBOX_Cargo.Location = new Point(166, 140);
            COMBOX_Cargo.Name = "COMBOX_Cargo";
            COMBOX_Cargo.Size = new Size(151, 28);
            COMBOX_Cargo.TabIndex = 2;
            COMBOX_Cargo.SelectedIndexChanged += COMBOX_Cargo_SelectedIndexChanged;
            // 
            // BUT_Consultar
            // 
            BUT_Consultar.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
            BUT_Consultar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BUT_Consultar.ForeColor = System.Drawing.Color.White;
            BUT_Consultar.Location = new Point(80, 110);
            BUT_Consultar.Name = "BUT_Consultar";
            BUT_Consultar.Size = new Size(200, 40);
            BUT_Consultar.TabIndex = 3;
            BUT_Consultar.Text = "🔄 Consultar";
            BUT_Consultar.UseVisualStyleBackColor = false;
            BUT_Consultar.Click += BUT_Consultar_Click;
            // 
            // DGV_Personas
            // 
            DGV_Personas.BackgroundColor = System.Drawing.Color.White;
            DGV_Personas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_Personas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            DGV_Personas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGV_Personas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            DGV_Personas.Location = new Point(17, 180);
            DGV_Personas.Name = "DGV_Personas";
            DGV_Personas.RowHeadersWidth = 51;
            DGV_Personas.Size = new Size(1096, 300);
            DGV_Personas.TabIndex = 4;
            // 
            // FRM_ConsultarPersonasPorCargo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            ClientSize = new Size(1125, 510);
            Controls.Add(DGV_Personas);
            Controls.Add(BUT_Consultar);
            Controls.Add(COMBOX_Cargo);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FRM_ConsultarPersonasPorCargo";
            Text = "Club Naval - Personas por Cargo";
            Load += FRM_ConsultarPersonasPorCargo_Load;
            ((System.ComponentModel.ISupportInitialize)DGV_Personas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox COMBOX_Cargo;
        private Button BUT_Consultar;
        private DataGridView DGV_Personas;
    }
}