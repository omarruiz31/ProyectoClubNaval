using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRM_MenuPersonas : Form
    {
        public FRM_MenuPersonas()
        {
            InitializeComponent();
        }

        private void BUT_AgregarPersona_Click(object sender, EventArgs e)
        {
            FRR_AltaPersona altaPersona = new FRR_AltaPersona();
            altaPersona.Show();

        }

        private void BUT_EliminarPersona_Click(object sender, EventArgs e)
        {
            FRM_EliminarPersona eliminarPersona = new FRM_EliminarPersona();
            eliminarPersona.Show();

        }

        private void BUT_ConsultarPersonaPorId_Click(object sender, EventArgs e)
        {
            FRM_ConsultarPersonaPorId consultar = new FRM_ConsultarPersonaPorId();
            consultar.Show();

        }

        private void BUT_ActualizarPersona_Click(object sender, EventArgs e)
        {
            FRM_ActualizarPersona actualizarPersona = new FRM_ActualizarPersona();
            actualizarPersona.Show();

        }

        private void BUT_ConsultarPersonas_Click(object sender, EventArgs e)
        {
            FRM_ConsultarPersonas consultarPersonas = new FRM_ConsultarPersonas();
            consultarPersonas.Show();

        }

        private void BUT_ConsultarPersonasPorCargo_Click(object sender, EventArgs e)
        {
            FRM_ConsultarPersonasPorCargo consultarPorCargo = new FRM_ConsultarPersonasPorCargo();
            consultarPorCargo.Show();
        }
    }
}
