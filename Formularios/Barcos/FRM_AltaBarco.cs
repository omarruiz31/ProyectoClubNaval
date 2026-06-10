using BussinesLogic;
using Entities;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoClubNaval.Formularios.Barcos
{
    public partial class FRM_AltaBarco : Form
    {
        private string rutaFoto = "";

        public FRM_AltaBarco()
        {
            InitializeComponent();
        }

        private void FRM_AltaBarco_Load(object sender, EventArgs e)
        {

        }

        private void BUT_SeleccionarFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "Seleccionar foto del barco";
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string nombreArchivo = Path.GetFileName(ofd.FileName);

                rutaFoto = Path.Combine("Imagenes", "Barcos", nombreArchivo);

                string rutaCompletaSalida = Path.Combine(Application.StartupPath, rutaFoto);

                string carpetaDestino = Path.GetDirectoryName(rutaCompletaSalida);

                if (!Directory.Exists(carpetaDestino))
                {
                    Directory.CreateDirectory(carpetaDestino);
                }

                File.Copy(ofd.FileName, rutaCompletaSalida, true);

                PICBOX_ImgBarco.Image = Image.FromFile(rutaCompletaSalida);
                PICBOX_ImgBarco.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void BUT_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (TXTBOX_Matricula.Text.Trim() == "")
                {
                    MessageBox.Show("La matrícula no puede estar vacía.");
                    TXTBOX_Matricula.Focus();
                    return;
                }

                if (TXTBOX_NoAmarre.Text.Trim() == "")
                {
                    MessageBox.Show("El número de amarre no puede estar vacío.");
                    TXTBOX_NoAmarre.Focus();
                    return;
                }

                if (TXTBOX_Nombre.Text.Trim() == "")
                {
                    MessageBox.Show("El nombre del barco no puede estar vacío.");
                    TXTBOX_Nombre.Focus();
                    return;
                }

                if (TXTBOX_Cuota.Text.Trim() == "")
                {
                    MessageBox.Show("La cuota no puede estar vacía.");
                    TXTBOX_Cuota.Focus();
                    return;
                }

                if (!double.TryParse(TXTBOX_Cuota.Text, out double cuota))
                {
                    MessageBox.Show("La cuota debe ser un número válido. Ejemplo: 1500.50");
                    TXTBOX_Cuota.Focus();
                    return;
                }

                if (TXTBOX_IdOwner.Text.Trim() == "")
                {
                    MessageBox.Show("Debes escribir el ID del dueño.");
                    TXTBOX_IdOwner.Focus();
                    return;
                }

                if (!TXTBOX_IdOwner.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El ID del dueño solo debe contener números.");
                    TXTBOX_IdOwner.Focus();
                    return;
                }

                int idOwner = int.Parse(TXTBOX_IdOwner.Text);

                VOBarco barco = new VOBarco(
                    TXTBOX_Matricula.Text,
                    TXTBOX_NoAmarre.Text,
                    TXTBOX_Nombre.Text,
                    cuota,
                    idOwner,
                    rutaFoto,
                    true
                );

                bool resultado = BLLBarco.Insertar(barco);

                if (resultado)
                {
                    MessageBox.Show("Barco guardado correctamente.");
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el barco.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el barco: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            TXTBOX_Matricula.Clear();
            TXTBOX_NoAmarre.Clear();
            TXTBOX_Nombre.Clear();
            TXTBOX_Cuota.Clear();
            TXTBOX_IdOwner.Clear();
            PICBOX_ImgBarco.Image = null;
            rutaFoto = "";
        }
    }
}