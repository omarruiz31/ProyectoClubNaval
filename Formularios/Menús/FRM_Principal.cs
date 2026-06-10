using ProyectoClubNaval.Formularios.Menús;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRM_Principal : Form
    {
        public FRM_Principal()
        {
            InitializeComponent();
        }

        private void BUT_Personas_Click(object sender, EventArgs e)
        {
            FRM_MenuPersonas menuPersonas = new FRM_MenuPersonas();
            menuPersonas.Show();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BUT_Barcos_Click(object sender, EventArgs e)
        {
            FRM_MenuBarcos menuBarcos = new FRM_MenuBarcos();
            menuBarcos.Show();
        }
    }
}
