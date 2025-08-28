using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.newpassword
{
    public partial class NewPassword : System.Web.UI.Page
    {
        UsuarioBLL userBLL = new UsuarioBLL();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAtualizar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senhaNova = txtSenhaNova.Text.Trim();
            string confirmaSenha = txtConfirmaSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome))
            {
                lblMessage.Text = "Insira seu nome";
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "Insira seu email";
                return;
            }

            if (string.IsNullOrEmpty(senhaNova))
            {
                lblMessage.Text = "Insira sua nova senha";
                return;
            }

            if (senhaNova.Length != 8)
            {
                lblMessage.Text = "A senha deve conter exatamente 8 caracteres.";
                return;
            }

            if (string.IsNullOrEmpty(confirmaSenha))
            {
                lblMessage.Text = "Confirme sua nova senha";
                return;
            }

            if (senhaNova != confirmaSenha)
            {
                lblMessage.Text = "As senhas não coincidem. Por favor, verifique e tente novamente.";
                return;
            }

            try
            {
                UsuarioDTO userByName = userBLL.SearchNameBLL(nome);
                if (userByName == null)
                {
                    lblMessage.Text = "Nome não encontrado!";
                    return;
                }

                UsuarioDTO userByEmail = userBLL.SearchEmailBLL(email);
                if (userByEmail == null)
                {
                    lblMessage.Text = "Email não encontrado!";
                    return;
                }

                if (userByEmail.SenhaUsuario == senhaNova)
                {
                    lblMessage.Text = "A nova senha não pode ser igual à senha atual.";
                    return;
                }

                userByEmail.SenhaUsuario = senhaNova;
                userBLL.UpdateUserBLL(userByEmail);

                lblMessage.Text = "Senha atualizada com sucesso!";

                Response.Redirect("/Login.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Erro: {ex.Message}";
            }
        }
        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}