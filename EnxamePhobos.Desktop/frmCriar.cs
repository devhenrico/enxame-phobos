using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmCriar : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        public frmCriar()
        {
            InitializeComponent();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            // Validação dos campos obrigatórios
            if (string.IsNullOrEmpty(txtNomeUsuario.Text))
            {
                MessageBox.Show("O campo 'Nome' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtEmailUsuario.Text))
            {
                MessageBox.Show("O campo 'Email' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string regex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(txtEmailUsuario.Text, regex))
            {
                MessageBox.Show("O e-mail deve estar no formato 'usuario@dominio.com'.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtSenhaUsuario.Text))
            {
                MessageBox.Show("O campo 'Senha' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string senha = txtSenhaUsuario.Text;

            if (senha.Length != 8)
            {
                MessageBox.Show("A senha deve conter exatamente 8 caracteres.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtNumeroUsuario.Text))
            {
                MessageBox.Show("O campo 'Número de Celular' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                MessageBox.Show("O campo 'Data de Nascmiento' precisa ser preenchido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Formatando o nome do usuário
            string nomeUsuario = txtNomeUsuario.Text;
            TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
            nomeUsuario = textInfo.ToTitleCase(nomeUsuario.ToLower());

            // Atribuindo valores ao DTO do usuário
            userDTO.NomeUsuario = nomeUsuario;
            userDTO.EmailUsuario = txtEmailUsuario.Text;
            userDTO.SenhaUsuario = senha;
            userDTO.NumeroUsuario = txtNumeroUsuario.Text;
            userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text);


            // Criando o novo usuário
            userBLL.CreateNewUserBLL(userDTO);

            // Limpando os campos
            txtNomeUsuario.Text = txtEmailUsuario.Text = txtSenhaUsuario.Text = txtNumeroUsuario.Text = txtDataNascimento.Text = string.Empty;
            txtNomeUsuario.Focus();

            MessageBox.Show($"Usuário {userDTO.NomeUsuario.ToUpper()} cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
