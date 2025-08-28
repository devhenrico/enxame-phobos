using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using EnxamePhobos.UI.utilities;
using System;

namespace EnxamePhobos.UI
{
    public partial class Login : System.Web.UI.Page
    {
        UsuarioDTO userDTO = new UsuarioDTO();
        UsuarioBLL userBLL = new UsuarioBLL();

        //load Page
        protected void Page_Load(object sender, EventArgs e)
        {
            //lblResult.Text = "Bem-vindo a StreamPlay!";
        }

        //entrar
        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                lblResult.Text = "Faça o login ou crie uma conta.";
                txtEmail.Focus();
                return;
            }

            userDTO = userBLL.AuthenticUserBLL(email, senha);

            if (userDTO != null)
            {
                if (userDTO.SenhaUsuario == senha)
                {
                    Session["UserId"] = userDTO.IdUsuario;
                    Session["User"] = userDTO.NomeUsuario.Trim();
                    Session["Email"] = userDTO.EmailUsuario.Trim();
                    Session["Senha"] = userDTO.SenhaUsuario.Trim();
                    Session["Numero"] = userDTO.NumeroUsuario.Trim();
                    Session["Data"] = userDTO.DataNascimento.ToString("dd/MM/yyyy");
                    Session["FotoPerfil"] = userDTO.FotoPerfil;
                    Session["UsuarioTp"] = userDTO.UsuarioTp;

                    switch (userDTO.UsuarioTp)
                    {
                        case "1":
                            Response.Redirect("~/index_adm.html");
                            break;

                        case "2":
                            Response.Redirect("~/index_user.html");
                            break;
                    }
                }
                else
                {
                    lblResult.Text = "Faça o login ou crie uma conta.";
                    txtEmail.Text = txtSenha.Text = string.Empty;
                    txtEmail.Focus();
                }
            }
            else
            {
                lblResult.Text = "Faça o login ou crie uma conta.";
                txtEmail.Text = txtSenha.Text = string.Empty;
                txtEmail.Focus();
            }
        }

        protected void btnCadastrar_Click(object sender, EventArgs e)
        {
            Response.Redirect("newuser/NewUser.aspx");
        }

        protected void btnNewPassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("newpassword/NewPassword.aspx");
        }
    }
}