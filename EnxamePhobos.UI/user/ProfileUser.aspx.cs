using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EnxamePhobos.UI.utilities;

namespace EnxamePhobos.UI.user
{
    public partial class ProfileUser : System.Web.UI.Page
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        FilmeBLL filmeBLL = new FilmeBLL();
        SerieBLL serieBLL = new SerieBLL();

        string msg = "O campo precisa ser preenchido corretamente!";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtNome.Text = Session["User"].ToString();
                txtEmail.Text = Session["Email"].ToString();
                txtSenha.Attributes["value"] = Session["Senha"].ToString();
                txtNumero.Text = Session["Numero"].ToString();
                txtDataNascimento.Text = Convert.ToDateTime(Session["Data"]).ToString("dd/MM/yyyy");
                imgUsuarioLogado.ImageUrl = Session["FotoPerfil"].ToString();
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/index_user.html");
        }

        protected void btnSair_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/index.html");
        }

        protected bool ValidaPage()
        {
            bool valid = true;

            if (string.IsNullOrEmpty(txtNome.Text))
            {
                lblNomeUsuario.Text = msg;
                txtNome.Focus();
                valid = false;
            }

            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                lblEmailUsuario.Text = msg;
                txtEmail.Focus();
                valid = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$"))
            {
                lblEmailUsuario.Text = "O email deve estar no formato usuario@dominio.com.";
                txtEmail.Focus();
                valid = false;
            }

            if (string.IsNullOrEmpty(txtNumero.Text))
            {
                lblNumeroUsuario.Text = msg;
                txtNumero.Focus();
                valid = false;
            }

            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                lblSenhaUsuario.Text = msg;
                txtSenha.Focus();
                valid = false;
            }
            else if (txtSenha.Text.Length != 8)
            {
                lblSenhaUsuario.Text = "A senha deve conter exatamente 8 caracteres.";
                txtSenha.Focus();
                valid = false;
            }

            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                lblDataNascimento.Text = msg;
                txtDataNascimento.Focus();
                valid = false;
            }

            return valid;
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidaPage())
            {
                userDTO.IdUsuario = int.Parse(Session["UserId"].ToString());
                userDTO.NomeUsuario = txtNome.Text;
                userDTO.EmailUsuario = txtEmail.Text;
                userDTO.SenhaUsuario = txtSenha.Text;
                userDTO.NumeroUsuario = txtNumero.Text;
                userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text);
                userDTO.UsuarioTp = Session["UsuarioTp"].ToString();

                if (Fup.HasFile)
                {
                    string fileName = $"perfil-{userDTO.IdUsuario}.png";
                    string serverPath = Server.MapPath($"~/img/{fileName}");

                    using (System.Drawing.Image originalImage = System.Drawing.Image.FromStream(Fup.PostedFile.InputStream))
                    {
                        int targetSize = 512;

                        Bitmap circularImage = new Bitmap(targetSize, targetSize);

                        using (Graphics g = Graphics.FromImage(circularImage))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.Clear(Color.Transparent);

                            using (GraphicsPath path = new GraphicsPath())
                            {
                                path.AddEllipse(0, 0, targetSize, targetSize);
                                g.SetClip(path);
                            }

                            float scale = Math.Max((float)targetSize / originalImage.Width, (float)targetSize / originalImage.Height);
                            int newWidth = (int)(originalImage.Width * scale);
                            int newHeight = (int)(originalImage.Height * scale);

                            int posX = (targetSize - newWidth) / 2;
                            int posY = (targetSize - newHeight) / 2;

                            g.DrawImage(originalImage, posX, posY, newWidth, newHeight);
                        }

                        circularImage.Save(serverPath, ImageFormat.Png);
                    }

                    userDTO.FotoPerfil = $"~/img/{fileName}";
                    Session["FotoPerfil"] = userDTO.FotoPerfil;
                }
                else
                {
                    userDTO.FotoPerfil = imgUsuarioLogado.ImageUrl;
                }

                userBLL.UpdateUserBLL(userDTO);

                Session["User"] = userDTO.NomeUsuario;
                Session["Email"] = userDTO.EmailUsuario;
                Session["Senha"] = userDTO.SenhaUsuario;
                Session["Numero"] = userDTO.NumeroUsuario;
                Session["Data"] = userDTO.DataNascimento;
                Session["FotoPerfil"] = userDTO.FotoPerfil;

                lblMessage.Text = "Alterações salvas com sucesso!";
            }
        }

        protected void btnExcluirConta_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                try
                {
                    int userId = int.Parse(Session["UserId"].ToString());

                    List<FavoritoFilmeDTO> filmesFavoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(userId);
                    foreach (var favorito in filmesFavoritos)
                    {
                        filmeBLL.RemoverFavoritoBLL(userId, favorito.FilmeId);
                    }

                    List<FavoritoSerieDTO> seriesFavoritas = serieBLL.ListarFavoritosPorUsuarioBLL(userId);
                    foreach (var favorito in seriesFavoritas)
                    {
                        serieBLL.RemoverFavoritoBLL(userId, favorito.SerieId);
                    }

                    userBLL.DeleteUserBLL(userId);

                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("~/index.html", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Erro: {ex.Message}";
                }
            }
            else
            {
                Response.Redirect("~/Login.aspx");
                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}