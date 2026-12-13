using Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business;
using System.IO;
using System.Configuration;

namespace Administrador_de_Discos
{
    public partial class frmAltaDisco : Form
    {  
        //cuando se Agrege un disco, va estar nulo
        //cuando se Modifique un disco, va a estar cargado con el parametro pasado
        //En pocas palabras sirve para rellenar los campos en la form si es que se va a modificar el disco
        private Disco disco = null;
        private OpenFileDialog archivo = null;
        public frmAltaDisco()
        {
            InitializeComponent();
        }

        //sobrecarga del constructor para poder ser utilizado en la modificacion del disco
        public frmAltaDisco(Disco disco)
        {
            InitializeComponent();
            this.disco = disco;
            this.Text = "Modificar Disco";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            //Disco disco = new Disco();
            DiscoBusiness business = new DiscoBusiness();

            try
            {   
                //se verifica si que quiere agregar un disco o modificar un disco
                //si esta null, significa que se agrega un disco nuevo. Si disco no esta en null, se modifica el mismo
                if(disco == null)
                {
                    //se instancia al disco para que referencie a un espacio de memoria y no a null
                    disco = new Disco();
                }

                disco.Titulo = txtTitulo.Text;
                disco.Genero = (Estilo)cbxGenero.SelectedItem;
                disco.Formato = (TipoEdicion)cbxFormato.SelectedItem;
                disco.UrlImagen = txtUrlImagen.Text;
                disco.FechaLanzamiento = dtpFechaLanzamiento.Value;

                if(disco.Titulo != "")
                { 
                    //se verifica de nuevo a traves del id
                    if(disco.Id == 0)
                    {
                        //se agrega disco
                        business.Agregar_Disco(disco);
                        MessageBox.Show("Agregado exitosamente");
                    }
                    else
                    {
                        //se modifica disco
                        business.Modificar_Disco(disco);
                        this.Close();
                    }

                    //si se acepta, se guarda la imagen subida localmente en la carpeta. Solo si existe
                    //!(txtUrlImagen.Text.ToLower().Contains("http")) sirve para verificar que no haya una url de internet, ya que despues de subir una imagen local se puede cambiar https, lo cual seria un fallo de prevision
                    if (archivo != null && !(txtUrlImagen.Text.ToLower().Contains("http")))
                    {
                        //faltaria validacion por si se agregan mismas imagenes (locales) en diferentes registros
                        File.Copy(archivo.FileName, ConfigurationManager.AppSettings["disco-app"] + archivo.SafeFileName);
                    }

                    //despues de haber agregado, se cierra la form
                    this.Close();

                }
                else
                {
                    MessageBox.Show("El titulo no puede estar vacio", "Titulo es obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
        
            }
        }

        private void frmAltaDisco_Load(object sender, EventArgs e)
        {
            EstiloBusiness estilobusiness = new EstiloBusiness();
            TipoedicionBusiness tipoedicionbusiness = new TipoedicionBusiness();

            try
            {
                cbxGenero.DataSource = estilobusiness.Listar();
                cbxFormato.DataSource = tipoedicionbusiness.Listar();

                if(disco != null)
                {
                    txtTitulo.Text = disco.Titulo;
                    cbxGenero.Text = disco.Genero.ToString();
                    cbxFormato.Text = disco.Formato.ToString();
                    txtUrlImagen.Text = disco.UrlImagen;
                    dtpFechaLanzamiento.Text = disco.FechaLanzamiento.ToString();
                    //para que al abrir el form de alta ya precargue la imagen
                    CargarImagen(disco.UrlImagen);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void txtUrlImagen_Leave(object sender, EventArgs e)
        {
            CargarImagen(txtUrlImagen.Text);
        }

        private void CargarImagen(string imagen)
        {
            try
            {
                pbxDisco.Load(imagen);
            }
            catch (Exception)
            {
                pbxDisco.Load("https://img.icons8.com/color/1200/image.jpg");
            }
        }

        private void btnAgregarImagenLocal_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo = new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg;|jpeg|*.jpeg;|png|*.png;|webp|*.webp";

            //showdialog abre el file explorer, donde aparece Ok y Cancel
            if(archivo.ShowDialog() == DialogResult.OK)
            {
                txtUrlImagen.Text = archivo.FileName;
                CargarImagen(archivo.FileName);
            }
        }

    }
}
