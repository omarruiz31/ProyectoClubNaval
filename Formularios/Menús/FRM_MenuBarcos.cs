using ProyectoClubNaval.Formularios.Barcos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoClubNaval.Formularios.Menús
{
    public partial class FRM_MenuBarcos : Form
    {
        public FRM_MenuBarcos()
        {
            InitializeComponent();
        }

        private void BUT_AgregarBarco_Click(object sender, EventArgs e)
        {
            FRM_AltaBarco altaBarco = new FRM_AltaBarco();
            altaBarco.Show();
        }
    }
}
