using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmGerenciarSerie : Form
    {
        UsuarioDTO userDTO = new UsuarioDTO();
        public frmGerenciarSerie()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            frmCadastrarSerie obj = new frmCadastrarSerie();
            obj.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            frmEditarSerie obj = new frmEditarSerie();
            obj.ShowDialog();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            frmExcluirSerie obj = new frmExcluirSerie();
            obj.ShowDialog();
        }

        private void btnSeries_Click(object sender, EventArgs e)
        {
            frmSeries obj = new frmSeries(userDTO);
            obj.ShowDialog();
        }
    }
}