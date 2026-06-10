using BussinesLogic;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRM_EliminarPersona : Form
    {
        public FRM_EliminarPersona()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BUT_Eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (TXTBOX_IdPersona.Text.Trim() == "")
                {
                    MessageBox.Show("Debes escribir el ID de la persona.");
                    TXTBOX_IdPersona.Focus();
                    return;
                }

                if (!TXTBOX_IdPersona.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El ID solo debe contener números.");
                    TXTBOX_IdPersona.Focus();
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que deseas eliminar esta persona?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.Yes)
                {
                    BLLPersona.Eliminar(TXTBOX_IdPersona.Text);

                    MessageBox.Show("Persona eliminada correctamente.");

                    TXTBOX_IdPersona.Clear();
                    TXTBOX_IdPersona.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar la persona: " + ex.Message);
            }
        }
    }
}
