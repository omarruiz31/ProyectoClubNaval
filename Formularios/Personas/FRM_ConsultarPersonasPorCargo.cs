using BussinesLogic;
using Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRM_ConsultarPersonasPorCargo : Form
    {
        public FRM_ConsultarPersonasPorCargo()
        {
            InitializeComponent();
        }

        private void FRM_ConsultarPersonasPorCargo_Load(object sender, EventArgs e)
        {
            CargarCargos();
            ConfigurarDataGridView();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CargarCargos()
        {
            COMBOX_Cargo.DropDownStyle = ComboBoxStyle.DropDownList;

            COMBOX_Cargo.Items.Clear();
            COMBOX_Cargo.Items.Add("Socio");
            COMBOX_Cargo.Items.Add("Capitán");
            COMBOX_Cargo.Items.Add("Socio_Capitán");
        }

        private void ConfigurarDataGridView()
        {
            DGV_Personas.Columns.Clear();

            DGV_Personas.Columns.Add("IdPersona", "ID");
            DGV_Personas.Columns.Add("Nombre", "Nombre");
            DGV_Personas.Columns.Add("Telefono", "Teléfono");
            DGV_Personas.Columns.Add("Direccion", "Dirección");
            DGV_Personas.Columns.Add("Correo", "Correo");
            DGV_Personas.Columns.Add("Cargo", "Cargo");
            DGV_Personas.Columns.Add("Disponibilidad", "Disponibilidad");
            DGV_Personas.Columns.Add("UrlFoto", "Foto");

            DGV_Personas.ReadOnly = true;
            DGV_Personas.AllowUserToAddRows = false;
            DGV_Personas.AllowUserToDeleteRows = false;
            DGV_Personas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_Personas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void BUT_Consultar_Click(object sender, EventArgs e)
        {
            try
            {
                DGV_Personas.Rows.Clear();

                int cargo = COMBOX_Cargo.SelectedIndex + 1;

                List<VOPersona> personas = BLLPersona.ConsultarPersonasPorCargo(cargo.ToString(), true);

                if (personas.Count == 0)
                {
                    MessageBox.Show("No se encontraron personas con ese cargo.");
                    return;
                }

                foreach (VOPersona persona in personas)
                {
                    DGV_Personas.Rows.Add(
                        persona.IdPersona,
                        persona.Nombre,
                        persona.Telefono,
                        persona.Direccion,
                        persona.Correo,
                        ObtenerNombreCargo(persona.Cargo),
                        persona.Disponibilidad,
                        persona.UrlFoto
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron consultar las personas por cargo: " + ex.Message);
            }
        }

        private string ObtenerNombreCargo(int? cargo)
        {
            if (cargo == 1)
                return "Socio";
            else if (cargo == 2)
                return "Capitán";
            else if (cargo == 3)
                return "Socio_Capitán";
            else
                return "Desconocido";
        }

        private void COMBOX_Cargo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}