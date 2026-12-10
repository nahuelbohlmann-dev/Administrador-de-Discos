using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Business;

namespace Administrador_de_Discos
{
    public partial class FrmDiscos : Form
    {
        private List<Disco> listaDisco;
        public FrmDiscos()
        {
            InitializeComponent();
        }

        private void FrmDiscos_Load(object sender, EventArgs e)
        {
            Cargar();
            cboCampo.Items.Add("Genero");
            cboCampo.Items.Add("Formato");
            cboCampo.Items.Add("Fecha Lanzamiento");
        }

        private void dgvDiscos_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvDiscos.CurrentRow != null)
            {
                Disco seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                CargarImagen(seleccionado.UrlImagen);
            }
        }

        //Actualiza la vista del DataGridView
        private void Cargar()
        {
            DiscoBusiness business = new DiscoBusiness();
            //excepcion para evitar que se rompa si UrlImagen es NULL
            try
            {
                listaDisco = business.Listar();
                dgvDiscos.DataSource = listaDisco;
                OcultarColumnas();
                CargarImagen(listaDisco[0].UrlImagen);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void OcultarColumnas()
        {
            //es innecesario ver la url de la imagen, entonces se quita su visibilidad
            dgvDiscos.Columns["UrlImagen"].Visible = false;
            dgvDiscos.Columns["Id"].Visible = false;
        }

        private void CargarImagen(string imagen)
        {
            try
            {
                pbDisco.Load(imagen);
            }
            catch (Exception)
            {
                pbDisco.Load("https://img.icons8.com/color/1200/image.jpg");
            }
        }

        private void btnAltaDisco_Click(object sender, EventArgs e)
        {
            frmAltaDisco nuevo_disco = new frmAltaDisco();
            nuevo_disco.ShowDialog();
            Cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            //para cargar los datos del disco seleccionado
            Disco seleccionado;
            seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;

            //utilizacion de mismo formulario para modificar disco, solo que con constructor de la form sobrecargado
            frmAltaDisco modif_disco = new frmAltaDisco(seleccionado);
            modif_disco.ShowDialog();
            Cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DiscoBusiness business = new DiscoBusiness();
            Disco seleccionado;
            try
            {
                //mensaje bimodal: primero responder para que se realice la accion o no
                DialogResult respuesta = MessageBox.Show("¿Estas seguro?\n Esta accion no es reversible", "Eliminar Disco", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                //si el mensaje bimodal da el Yes, entonces se continua con la eliminacion
                if(respuesta == DialogResult.Yes)
                {
                    seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                    business.Eliminar_Disco(seleccionado.Id);
                    Cargar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
               
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            DiscoBusiness business = new DiscoBusiness();
            Disco seleccionado;
            try
            {
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el disco?\n Esta accion es reversible, solo oculta el registro", "Dar de baja disco", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(respuesta == DialogResult.Yes)
                {
                    seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                    business.Desactivar_Disco(seleccionado.Id);
                    Cargar();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
            
        }

        private void txtFiltroRapido_TextChanged(object sender, EventArgs e)
        {
            List<Disco> listafiltrada;
            string filtro = txtFiltroRapido.Text;

            if (filtro != "")
            {
                //uso de expresion lambda. En cada vuelta guarda un objeto y despues el siguiente y asi
                //Si el titulo almacenado (en esta vuelta) contiene al titulo que esta en la caja de texto, entonces devuelve ese objeto
                //Es similar a un foreach, todos los que sean verdaderos se guardan en la lista
                listafiltrada = listaDisco.FindAll(x => x.Titulo.ToLower().Contains(filtro.ToLower()));

            }
            else
            {
                listafiltrada = listaDisco;
            }

            dgvDiscos.DataSource = null;
            dgvDiscos.DataSource = listafiltrada;
            OcultarColumnas();
        }

        private void cboCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = cboCampo.SelectedItem.ToString();

            if(opcion == "Fecha Lanzamiento")
            {
                cboCriterio.Items.Clear();
                cboCriterio.Items.Add("Año");
                cboCriterio.Items.Add("Mes");
                cboCriterio.Items.Add("Fecha exacta (AAAA-MM-DD)");
            }
            else
            {
                cboCriterio.Items.Clear();
                cboCriterio.Items.Add("Comienza con...");
                cboCriterio.Items.Add("Contiene a...");
                cboCriterio.Items.Add("Termina con...");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DiscoBusiness business = new DiscoBusiness();
            try
            {
                string campo = cboCampo.SelectedItem.ToString();
                string criterio = cboCriterio.SelectedItem.ToString();
                string filtro = txtFiltroAvanzado.Text;
                dgvDiscos.DataSource = business.filtrar(campo, criterio, filtro);


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
