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
    public partial class frmRecuperar : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        public frmRecuperar()
        {
            InitializeComponent();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senhaNova = txtSenhaNova.Text.Trim();
            string confirmaSenha = txtConfirmaSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("O campo 'Nome' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("O campo 'Email' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(senhaNova))
            {
                MessageBox.Show("O campo 'Senha' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (senhaNova.Length != 8)
            {
                MessageBox.Show("A senha deve conter exatamente 8 caracteres.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(confirmaSenha))
            {
                MessageBox.Show("O campo 'Confirmar Senha' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (senhaNova != confirmaSenha)
            {
                MessageBox.Show("As senhas não coincidem. Por favor, verifique e tente novamente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Verifica se o nome existe no banco de dados
                UsuarioDTO userByName = userBLL.SearchNameBLL(nome);
                if (userByName == null)
                {
                    MessageBox.Show("Nome não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verifica se o email corresponde a um usuário no banco de dados
                UsuarioDTO userByEmail = userBLL.SearchEmailBLL(email);
                if (userByEmail == null)
                {
                    MessageBox.Show("Email não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verifica se a senha nova é diferente da senha atual
                if (userByEmail.SenhaUsuario == senhaNova)
                {
                    MessageBox.Show("A nova senha não pode ser igual à senha atual.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Atualiza a senha do usuário
                userByEmail.SenhaUsuario = senhaNova;
                userBLL.UpdateUserBLL(userByEmail);

                // Limpando os campos
                txtNome.Text = txtEmail.Text = txtSenhaNova.Text = txtConfirmaSenha.Text = string.Empty;
                txtNome.Focus();

                MessageBox.Show("Senha atualizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
