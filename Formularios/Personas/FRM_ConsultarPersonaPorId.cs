using BussinesLogic;
using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace ProyectoClubNaval
{
    public partial class FRM_ConsultarPersonaPorId : Form
    {
        public FRM_ConsultarPersonaPorId()
        {
            InitializeComponent();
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

        private void LimpiarCampos()
        {
            TXTBOX_Nombre.Clear();
            TXTBOX_Telefono.Clear();
            TXTBOX_Direccion.Clear();
            TXTBOX_Correo.Clear();
            TXTBOX_Cargo.Clear();
            PICBOX_ImgPerfil.Image = null;
        }

        private void CargarImagenPersona(string rutaGuardada)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaGuardada))
                {
                    PICBOX_ImgPerfil.Image = null;
                    return;
                }

                string rutaCompleta;

                if (Path.IsPathRooted(rutaGuardada))
                {
                    rutaCompleta = rutaGuardada;
                }
                else
                {
                    rutaCompleta = Path.Combine(Application.StartupPath, rutaGuardada);
                }

                if (File.Exists(rutaCompleta))
                {
                    PICBOX_ImgPerfil.Image = Image.FromFile(rutaCompleta);
                    PICBOX_ImgPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    PICBOX_ImgPerfil.Image = null;
                    MessageBox.Show("No se encontró la imagen en la ruta: " + rutaCompleta);
                }
            }
            catch (Exception ex)
            {
                PICBOX_ImgPerfil.Image = null;
                MessageBox.Show("Error al cargar la imagen: " + ex.Message);
            }
        }

        private void BUT_Consultar_Click_1(object sender, EventArgs e)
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

                VOPersona persona = BLLPersona.ConsultarPersonaPorId(TXTBOX_IdPersona.Text);

                if (persona == null)
                {
                    MessageBox.Show("No se encontró una persona con ese ID. Intenta con otro.");
                    LimpiarCampos();
                    return;
                }

                TXTBOX_Nombre.Text = persona.Nombre;
                TXTBOX_Telefono.Text = persona.Telefono;
                TXTBOX_Direccion.Text = persona.Direccion;
                TXTBOX_Correo.Text = persona.Correo;
                TXTBOX_Cargo.Text = ObtenerNombreCargo(persona.Cargo);

                CargarImagenPersona(persona.UrlFoto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la persona: " + ex.Message);
            }
        }

        private void FRM_ConsultarPersonaPorId_Load(object sender, EventArgs e)
        {

        }
    }
}