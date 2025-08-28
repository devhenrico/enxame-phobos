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
    public partial class frmGerenciarUser : Form
    {
        public frmGerenciarUser()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            frmCadastrarUser obj = new frmCadastrarUser();
            obj.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            frmEditarUser obj = new frmEditarUser();
            obj.ShowDialog();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            frmExcluirUser obj = new frmExcluirUser();
            obj.ShowDialog();
        }
    }
}
