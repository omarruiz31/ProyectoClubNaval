using BussinesLogic;
using Entities;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoClubNaval
{
    public partial class FRM_ActualizarPersona : Form
    {
        private string rutaFoto = "";

        public FRM_ActualizarPersona()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void FRM_ActualizarPersona_Load(object sender, EventArgs e)
        {
            COMBOX_Cargo.DropDownStyle = ComboBoxStyle.DropDownList;

            COMBOX_Cargo.Items.Clear();
            COMBOX_Cargo.Items.Add("Socio");
            COMBOX_Cargo.Items.Add("Capitán");
            COMBOX_Cargo.Items.Add("Socio_Capitán");

            COMBOX_Cargo.SelectedIndex = 0;
        }

        private void BUT_Buscar_Click(object sender, EventArgs e)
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
                    MessageBox.Show("No se encontró una persona con ese ID.");
                    LimpiarCampos();
                    return;
                }

                TXTBOX_Nombre.Text = persona.Nombre;
                TXTBOX_Telefono.Text = persona.Telefono;
                TXTBOX_Direccion.Text = persona.Direccion;
                TXTBOX_Correo.Text = persona.Correo;

                if (persona.Cargo != null)
                    COMBOX_Cargo.SelectedIndex = Convert.ToInt32(persona.Cargo) - 1;

                rutaFoto = persona.UrlFoto;
                CargarImagenPersona(rutaFoto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar la persona: " + ex.Message);
            }
        }

        private void BUT_SeleccionarFoto_Click(object sender, EventArgs e)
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

        private void BUT_Actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (TXTBOX_IdPersona.Text.Trim() == "")
                {
                    MessageBox.Show("Primero debes buscar una persona por ID.");
                    TXTBOX_IdPersona.Focus();
                    return;
                }

                if (!TXTBOX_IdPersona.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El ID solo debe contener números.");
                    TXTBOX_IdPersona.Focus();
                    return;
                }

                if (TXTBOX_Telefono.Text.Trim() == "")
                {
                    MessageBox.Show("El campo teléfono no puede estar vacío.");
                    TXTBOX_Telefono.Focus();
                    return;
                }

                if (!TXTBOX_Telefono.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El teléfono solo debe contener números.");
                    TXTBOX_Telefono.Focus();
                    return;
                }

                VOPersona persona = new VOPersona(
                    int.Parse(TXTBOX_IdPersona.Text),
                    TXTBOX_Telefono.Text,
                    TXTBOX_Direccion.Text,
                    TXTBOX_Nombre.Text,
                    TXTBOX_Correo.Text,
                    COMBOX_Cargo.SelectedIndex + 1,
                    true,
                    rutaFoto
                );

                BLLPersona.Actualizar(persona);

                MessageBox.Show("Persona actualizada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar la persona: " + ex.Message);
            }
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

        private void LimpiarCampos()
        {
            TXTBOX_Nombre.Clear();
            TXTBOX_Telefono.Clear();
            TXTBOX_Direccion.Clear();
            TXTBOX_Correo.Clear();
            COMBOX_Cargo.SelectedIndex = 0;
            PICBOX_ImgPerfil.Image = null;
            rutaFoto = "";
        }
    }
}