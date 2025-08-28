using EnxamePhobos.BLL;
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
    public partial class frmLogin : Form
    {
        UsuarioDTO user = new UsuarioDTO();
        UsuarioBLL userBLL = new UsuarioBLL();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            //pegar as informacoes digitadas pelo usuario
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();
            loginUser(email, senha);
        }

        private void loginUser(string email, string senha)
        {
            //chamando o procedimento de autenticacao
            user = userBLL.AuthenticUserBLL(email, senha);
            if (user != null)
            {
                switch (user.UsuarioTp)
                {
                    case "1":
                        Session.nomeUsuario = user.NomeUsuario.Trim();
                        mdiAdm obj = new mdiAdm();
                        obj.Show();
                        this.Visible = false;
                        break;
                    case "2":
                        Session.nomeUsuario = user.NomeUsuario.Trim();
                        mdiUser obj2 = new mdiUser();
                        obj2.Show();
                        this.Visible = false;
                        break;
                }
            }
            else
            {
                MessageBox.Show($"Usuário {txtEmail.Text.ToUpper()} não cadastrado!");
                txtEmail.Text = txtSenha.Text = string.Empty;
                txtEmail.Focus();
            }
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();
            if (e.KeyCode == Keys.Enter)
            {
                loginUser(email, senha);
            }
        }

        private void btnRedefinir_Click(object sender, EventArgs e)
        {
            frmRecuperar obj = new frmRecuperar();
            obj.ShowDialog();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            frmCriar obj = new frmCriar();
            obj.ShowDialog();
        }
    }
}
