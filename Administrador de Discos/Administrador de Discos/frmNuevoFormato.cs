using Business;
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

namespace Administrador_de_Discos
{
    public partial class frmNuevoFormato : Form
    {
        TipoEdicion formato = null;
        public frmNuevoFormato()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            TipoedicionBusiness business = new TipoedicionBusiness();

            try
            {
                //verifico si el campo formato esta null, si esta null se quiero agregar un nuevo
                if(formato == null)
                {
                    //se instancia
                    formato = new TipoEdicion();
                }

                formato.Descripcion = txtNombre.Text;
                formato.Detalles = rtbDescripcion.Text;

                //se verifica si nombre no esta blanco, porque si esta relleno puede ser que se quiera modificar
                if(formato.Descripcion != "")
                {
                    //si id es 0, entonces significa que no existe registro del formato por ende se lo quiere agregar
                    if(formato.Id == 0)
                    {
                        business.Agregar_Formato(formato);
                        MessageBox.Show("Agregado Exitosamente");
                    }
                    else
                    {
                        business.Modificar_Formato(formato);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
