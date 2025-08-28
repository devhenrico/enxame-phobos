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
    public partial class frmGerenciarFilme : Form
    {
        UsuarioDTO userDTO = new UsuarioDTO();

        public frmGerenciarFilme()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            frmCadastrarFilme obj = new frmCadastrarFilme();
            obj.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            frmEditarFilme obj = new frmEditarFilme();
            obj.ShowDialog();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            frmExcluirFilme obj = new frmExcluirFilme();
            obj.ShowDialog();
        }

        private void btnFilmes_Click(object sender, EventArgs e)
        {
            frmFilmes obj = new frmFilmes(userDTO);
            obj.ShowDialog();
        }
    }
}
