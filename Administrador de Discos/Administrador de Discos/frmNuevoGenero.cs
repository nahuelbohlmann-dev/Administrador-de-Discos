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
    public partial class frmNuevoGenero : Form
    {
        private Estilo genero = null;
        public frmNuevoGenero()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            EstiloBusiness business = new EstiloBusiness();

            try
            {
                //se verifica si se quiere agregar un genero
                //si esta null, significa que no esta precargado los campos, por ende se quiero agregar y no modificar
                if(genero == null)
                {
                    //se genera instancia
                    genero = new Estilo();
                }

                genero.Descripcion = txtNombre.Text;
                genero.Detalles = rtbDescripcion.Text;

                //si es distinto de blanco, es posible que se quiera modificar y no agregar
                if(genero.Descripcion != "")
                {
                    //se verifica por id. Si el id es 0 signfica que es un nuevo registro por ende se agrega
                    if(genero.Id == 0)
                    {
                        business.Agregar_Genero(genero);
                        MessageBox.Show("Agregado Existosamente");
                    }
                    else
                    {
                        business.Modificar_Genero(genero);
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
