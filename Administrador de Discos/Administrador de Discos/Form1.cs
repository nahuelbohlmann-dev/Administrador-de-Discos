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
    public partial class FrmDiscos : Form
    {
        private List<Disco> listaDisco;
        public FrmDiscos()
        {
            InitializeComponent();
        }

        private void FrmDiscos_Load(object sender, EventArgs e)
        {
            DiscoBusiness business = new DiscoBusiness();
            listaDisco = business.Listar();
            dgvDiscos.DataSource = listaDisco;
            CargarImagen(listaDisco[0].UrlImagen);
        }

        private void dgvDiscos_SelectionChanged(object sender, EventArgs e)
        {
            Disco seleccionado = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
            CargarImagen(seleccionado.UrlImagen);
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
    }
}
