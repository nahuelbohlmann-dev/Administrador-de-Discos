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

namespace Administrador_de_Discos
{
    public partial class frmAltaDisco : Form
    {
        public frmAltaDisco()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Disco disco = new Disco();
            DiscoBusiness business = new DiscoBusiness();

            try
            {
                disco.Titulo = txtTitulo.Text;
                disco.Genero = (Estilo)cbxGenero.SelectedItem;
                disco.Formato = (TipoEdicion)cbxFormato.SelectedItem;
                disco.UrlImagen = txtUrlImagen.Text;
                disco.FechaLanzamiento = dtpFechaLanzamiento.Value;

                //se agrega disco
                business.Agregar_Disco(disco);
                MessageBox.Show("Agregado exitosamente");
                this.Close();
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
    }
}
