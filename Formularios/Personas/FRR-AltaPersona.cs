using BussinesLogic;
using Entities;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRR_AltaPersona : Form
    {

        private string rutaFoto = "";

        public FRR_AltaPersona()
        {
            InitializeComponent();
        }

        private void FRM_Alta_Persona_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void FRR_AltaPersona_Load(object sender, EventArgs e)
        {
            COMBOX_Cargo.DropDownStyle = ComboBoxStyle.DropDownList;

            COMBOX_Cargo.Items.Clear();

            COMBOX_Cargo.Items.Add("Socio");
            COMBOX_Cargo.Items.Add("Capitán");
            COMBOX_Cargo.Items.Add("Socio_Capitán");

        }

        private void OFDSeleccionar_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Seleccionar foto de perfil";
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string nombreArchivo = Path.GetFileName(ofd.FileName);

                rutaFoto = Path.Combine("Imagenes", "Personas", nombreArchivo);

                string rutaCompletaSalida = Path.Combine(Application.StartupPath, rutaFoto);

                string carpetaDestino = Path.GetDirectoryName(rutaCompletaSalida);

                if (!Directory.Exists(carpetaDestino))
                {
                    Directory.CreateDirectory(carpetaDestino);
                }

                File.Copy(ofd.FileName, rutaCompletaSalida, true);

                PICBOX_ImgPerfil.Image = Image.FromFile(rutaCompletaSalida);
                PICBOX_ImgPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void BUT_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (TXTBOX_Telefono.Text.Trim() == "")
                {
                    MessageBox.Show("El campo teléfono no puede estar vacío.");
                    TXTBOX_Telefono.Focus();
                    return;
                }

                if (!TXTBOX_Telefono.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El campo teléfono solo debe contener números.");
                    TXTBOX_Telefono.Focus();
                    return;
                }

                int cargo = COMBOX_Cargo.SelectedIndex + 1;

                VOPersona persona = new VOPersona(
                    TXTBOX_Telefono.Text,
                    TXTBOX_Direccion.Text,
                    TXTBOX_Nombre.Text,
                    TXTBOX_Correo.Text,
                    cargo,
                    true,
                    rutaFoto
                );

                BLLPersona.Insertar(persona);

                MessageBox.Show("Persona guardada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la persona: " + ex.Message);
            }
        }

        private void PICBOX_ImgPerfil_Click(object sender, EventArgs e)
        {

        }

        private void COMBOX_Cargo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TXTBOX_Telefono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
