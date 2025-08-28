using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using EnxamePhobos.UI.utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.newuser
{
    public partial class NewUser : System.Web.UI.Page
    {

        // Recursos globais
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetFocus(txtNome);
            }
        }

        protected void btnProximaNome_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                lblNome.Text = "Insira seu nome";
                return;
            }

            lblNome.Text = "";
            MultiViewCadastro.ActiveViewIndex = 1;

            SetFocus(txtEmail);
        }

        protected void btnProximaEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                lblEmail.Text = "Insira seu email";
                return;
            }

            string email = txtEmail.Text;
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern))
            {
                lblEmail.Text = "Digite um email válido";
                return;
            }

            lblEmail.Text = "";
            MultiViewCadastro.ActiveViewIndex = 2;

            SetFocus(txtCelular);
        }

        protected void btnProximaCelular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCelular.Text))
            {
                lblCelular.Text = "Insira seu número de celular";
                return;
            }

            lblCelular.Text = "";
            MultiViewCadastro.ActiveViewIndex = 3;

            SetFocus(txtDataNascimento);
        }

        protected void btnProximaDataNascimento_Click(object sender, EventArgs e)
        {
            DateTime dataNascimento;
            if (!DateTime.TryParse(txtDataNascimento.Text, out dataNascimento))
            {
                lblDataNascimento.Text = "Insira sua data de nascimento";
                return;
            }

            if (dataNascimento < new DateTime(1753, 1, 1) || dataNascimento > DateTime.Today)
            {
                lblDataNascimento.Text = "Insira uma data de nascimento válida";
                return;
            }

            lblDataNascimento.Text = "";
            MultiViewCadastro.ActiveViewIndex = 4;

            SetFocus(txtSenha);
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                lblSenha.Text = "Insira sua senha";
                return;
            }

            string senha = txtSenha.Text;

            if (senha.Length != 8)
            {
                lblSenha.Text = "A senha deve ter exatamente 8 caracteres";
                return;
            }

            lblSenha.Text = "";

            string nomeUsuario = txtNome.Text;
            TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
            nomeUsuario = textInfo.ToTitleCase(nomeUsuario.ToLower());
            userDTO.NomeUsuario = nomeUsuario;
            userDTO.EmailUsuario = txtEmail.Text;
            userDTO.SenhaUsuario = senha;
            userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text);
            userDTO.NumeroUsuario = txtCelular.Text;
            userBLL.CreateNewUserBLL(userDTO);

            Response.Redirect("/Login.aspx");
        }

        protected void btnVoltarNome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
        protected void btnVoltarEmail_Click(object sender, EventArgs e)
        {
            MultiViewCadastro.ActiveViewIndex = 0;
        }

        protected void btnVoltarCelular_Click(object sender, EventArgs e)
        {
            MultiViewCadastro.ActiveViewIndex = 1;
        }

        protected void btnVoltarDataNascimento_Click(object sender, EventArgs e)
        {
            MultiViewCadastro.ActiveViewIndex = 2;
        }

        protected void btnVoltarCadastro_Click(object sender, EventArgs e)
        {
            MultiViewCadastro.ActiveViewIndex = 3;
        }
    }
}