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
        private List<Estilo> listaGenero;
        private List<TipoEdicion> listaFormato;
        public FrmDiscos()
        {
            InitializeComponent();
            FiltroFecha(0);
        }

        private void FrmDiscos_Load(object sender, EventArgs e)
        {
            Cargar(1);
            cboCampo.Items.Add("Genero");
            cboCampo.Items.Add("Formato");
            cboCampo.Items.Add("Fecha Lanzamiento");

            cbxVista.Items.Add("Disco");
            cbxVista.Items.Add("Genero");
            cbxVista.Items.Add("Formato");
        }

        private void dgvDiscos_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvDiscos.CurrentRow != null)
            {
                Disco seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                CargarImagen(seleccionado.UrlImagen);
            }
        }

        private void dgvGenero_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvGenero.CurrentRow != null)
            {
                Estilo seleccionado = (Estilo)dgvGenero.CurrentRow.DataBoundItem;
            }
        }

        private void dgvFormato_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvFormato.CurrentRow != null)
            {
                TipoEdicion seleccionado = (TipoEdicion)dgvFormato.CurrentRow.DataBoundItem;
            }
        }

        //Actualiza la vista del DataGridView
        //Ahora soporta filtrar por Discos, Genero, Formato
        private void Cargar(int categoria)
        {
            switch (categoria)
            {
                case 1: //actualiza vista por Disco completo
                    DiscoBusiness business = new DiscoBusiness();
                    //excepcion para evitar que se rompa si UrlImagen es NULL
                    try
                    {
                        listaDisco = business.Listar();
                        dgvDiscos.DataSource = listaDisco;
                        OcultarColumnas();

                        //manejo de visibilidad de datagridview
                        dgvDiscos.Visible = true;
                        dgvGenero.Visible = false;
                        dgvFormato.Visible = false;

                        //cargar imagen de disco
                        CargarImagen(listaDisco[0].UrlImagen);

                        //visibilidad imagen
                        pbDisco.Visible = true;
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                    break;
                case 2: //actualiza vista por Genero
                    EstiloBusiness business_genero = new EstiloBusiness();

                    try
                    {
                        listaGenero = business_genero.Listar();
                        dgvGenero.DataSource = listaGenero;

                        //manejo de visibilidad de datagridview
                        dgvGenero.Visible = true;
                        dgvDiscos.Visible = false;
                        dgvFormato.Visible = false;

                        //visibilidad imagen
                        pbDisco.Visible = false;
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                    break;
                case 3: //actualiza vista por Formato
                    TipoedicionBusiness business_formato = new TipoedicionBusiness();

                    try
                    {
                        listaFormato = business_formato.Listar();
                        dgvFormato.DataSource = listaFormato;

                        //manejo de visibilidad de datagridview
                        dgvFormato.Visible = true;
                        dgvDiscos.Visible = false;
                        dgvGenero.Visible = false;

                        //visibilidad imagen
                        pbDisco.Visible = false;
                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                    break;

            }
        }

        //se oculta columnas en la vista del data grid view (solo para datagridview de disco completo)
        private void OcultarColumnas()
        {
            //es innecesario ver la url de la imagen, entonces se quita su visibilidad
            dgvDiscos.Columns["UrlImagen"].Visible = false;
            dgvDiscos.Columns["Id"].Visible = false;
        }

        private void FiltroFecha(int opt)
        {
            //if (activo)
            //{
            //    dtpFiltroFecha.Visible = true;
            //    txtFiltroAvanzado.Visible = false;
            //    //txtFiltroAvanzado.Text = dtpFiltroFecha.Value.ToString();
            //}
            //else
            //{
            //    dtpFiltroFecha.Visible = false;
            //    txtFiltroAvanzado.Visible = true;
            //}
            
            switch (opt)
            {
                case 1: //Año
                    nudFiltroAnio.Visible = true;
                    break;
                case 2: //Mes
                    nudFiltroMes.Visible = true;
                    break;
                case 3: //Fecha Exacta
                    dtpFiltroFecha.Visible = true;
                    break;
                default:
                    break;
            }

            if(opt != 1)
            {
                nudFiltroAnio.Visible = false;
            }

            if(opt != 2)
            {
                nudFiltroMes.Visible = false;
            }

            if(opt != 3)
            {
                dtpFiltroFecha.Visible = false;
            }
        }

        //metodo para verificar si hay una fila elegida o no se elegio nada (fila null)
        private bool DiscoSeleccionado()
        {
            DataGridViewRow fila_seleccionada = dgvDiscos.CurrentRow;

            if(fila_seleccionada != null)
            {
                return true;
            }
            else
            {
                MessageBox.Show("Primero debes elegir un disco", "Ningun disco seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
            Cargar(1);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            //para cargar los datos del disco seleccionado
            Disco seleccionado;

            //verificar si disco se selecciono
            if (DiscoSeleccionado())
            {
                seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;

                //utilizacion de mismo formulario para modificar disco, solo que con constructor de la form sobrecargado
                frmAltaDisco modif_disco = new frmAltaDisco(seleccionado);
                modif_disco.ShowDialog();
                Cargar(1);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DiscoBusiness business = new DiscoBusiness();
            Disco seleccionado;
            try
            {
                //verificar si disco se selecciono
                if (DiscoSeleccionado())
                {
                    //mensaje bimodal: primero responder para que se realice la accion o no
                    DialogResult respuesta = MessageBox.Show("¿Estas seguro?\n Esta accion no es reversible", "Eliminar Disco", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    //si el mensaje bimodal da el Yes, entonces se continua con la eliminacion
                    if(respuesta == DialogResult.Yes)
                    {
                        seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                        business.Eliminar_Disco(seleccionado.Id);
                        Cargar(1);
                    }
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
                //verifica si se selecciono un disco
                if(DiscoSeleccionado())
                {
                    DialogResult respuesta = MessageBox.Show("¿Dar de baja el disco?\n Esta accion es reversible, solo oculta el registro", "Dar de baja disco", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
                        business.Desactivar_Disco(seleccionado.Id);
                        Cargar(1);
                    }
                }
          
            }
            catch (Exception ex)
            {
                throw ex;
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
                cboCriterio.Items.Add("Fecha Exacta");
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
                if (cboCampo.SelectedItem != null && cboCriterio.SelectedItem != null && (txtFiltroAvanzado.Text != "" || dtpFiltroFecha.Value != DateTime.Now))
                {
                    string campo = cboCampo.SelectedItem.ToString();
                    string criterio = cboCriterio.SelectedItem.ToString();
                    string filtro;
                    //if (criterio == "Fecha Exacta")
                    //{
                    //    filtro = dtpFiltroFecha.Value.ToString();
                    //}
                    //else
                    //{
                    //    filtro = txtFiltroAvanzado.Text;
                    //}
                    if(campo == "Fecha Lanzamiento")
                    {
                        switch (criterio)
                        {
                            case "Año":
                                filtro = (Convert.ToInt32(nudFiltroAnio.Value)).ToString();
                                break;
                            case "Mes":
                                filtro = (Convert.ToInt32(nudFiltroMes)).ToString();
                                break;
                            case "Fecha Exacta":
                                filtro = dtpFiltroFecha.Value.ToString();
                                break;
                            default:
                                filtro = txtFiltroAvanzado.Text;
                                break;
                        }
                    }
                    else
                    {
                        filtro = txtFiltroAvanzado.Text;
                    }

                    dgvDiscos.DataSource = business.filtrar(campo, criterio, filtro);
                }
                else
                {
                    MessageBox.Show("Es obligatorio rellenar los campos para utilizar Filtro Avanzado", "Rellenar campos", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void cboCriterio_SelectedIndexChanged(object sender, EventArgs e)
        {
            string criterio = cboCriterio.SelectedItem.ToString();
            if(cboCampo.SelectedItem.ToString() == "Fecha Lanzamiento")
            {
                switch (criterio)
                {
                    case "Año":
                        FiltroFecha(1);
                        break;
                    case "Mes":
                        FiltroFecha(2);
                        break;
                    case "Fecha Exacta":
                        FiltroFecha(3);
                        break;
                }
            }
            else
            {
                FiltroFecha(0);
            }
        }

        private void btnNuevoGenero_Click(object sender, EventArgs e)
        {
            frmNuevoGenero nuevo_genero = new frmNuevoGenero();
            nuevo_genero.ShowDialog();
            Cargar(2);
        }

        private void btnNuevoFormato_Click(object sender, EventArgs e)
        {
            frmNuevoFormato nuevo_formato = new frmNuevoFormato();
            nuevo_formato.ShowDialog();
            Cargar(3);
        }

        private void btnModificarGenero_Click(object sender, EventArgs e)
        {
            frmNuevoGenero modif_genero = new frmNuevoGenero();
            modif_genero.Text = "Modificar Genero";
            modif_genero.ShowDialog();
            Cargar(2);
        }

        private void btnModificarFormato_Click(object sender, EventArgs e)
        {
            frmNuevoFormato modif_formato = new frmNuevoFormato();
            modif_formato.Text = "Modificar Formato";
            modif_formato.ShowDialog();
            Cargar(3);
        }

        //sirve para filtrar la vista. Se puede filtrar por: Discos, Genero, Formato
        private void cbxVista_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cbxVista.SelectedItem.ToString())
            {
                case "Disco": //se refrescar vista con registros Discos completos
                    Cargar(1);
                    break;
                case "Genero": //se refresca vista con registro de Generos musicales
                    Cargar(2);
                    break;
                case "Formato": //se refresca vista con registro de Formatos musicales
                    Cargar(3);
                    break;
            }
        }

    }
}