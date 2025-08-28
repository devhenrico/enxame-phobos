using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using EnxamePhobos.UI.utilities;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.adm
{
    public partial class ManageAdm : System.Web.UI.Page
    {
        //recursos globais
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        FilmeBLL filmeBLL = new FilmeBLL();
        SerieBLL serieBLL = new SerieBLL();

        string msg = "O campo precisa ser preenchido corretamente!";

        //page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGv1();
                LoadDdl1();
                txtIdUsuario.Enabled = false;

                if (Session["FotoPerfil"] != null)
                {
                    string fotoPerfilUrl = Session["FotoPerfil"].ToString();
                    imgUsuarioLogado.ImageUrl = fotoPerfilUrl;
                }
            }
        }

        protected void gv1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gv1, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";
            }
        }

        //popular gv1
        public void LoadGv1()
        {
            gv1.DataSource = userBLL.GetUserBLL();
            gv1.DataBind();
        }

        //popular ddl1
        public void LoadDdl1()
        {
            ddl1.DataSource = userBLL.GetTypeUserBLL();
            ddl1.DataBind();
            ddl1.Items.Insert(0, new ListItem("Selecionar o Tipo de Usuário", ""));
        }

        //validapage
        public bool ValidaPage()
        {
            bool valid;

            if (string.IsNullOrEmpty(txtNomeUsuario.Text))
            {
                lblNomeUsuario.Text = msg;
                lblEmailUsuario.Text = lblNumeroUsuario.Text = lblSenhaUsuario.Text = lblDataNascimento.Text = string.Empty;
                txtNomeUsuario.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtEmailUsuario.Text))
            {
                lblEmailUsuario.Text = msg;
                lblNomeUsuario.Text = lblNumeroUsuario.Text = lblSenhaUsuario.Text = lblDataNascimento.Text = string.Empty;
                txtEmailUsuario.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtNumeroUsuario.Text))
            {
                lblNumeroUsuario.Text = msg;
                lblNomeUsuario.Text = lblEmailUsuario.Text = lblSenhaUsuario.Text = lblDataNascimento.Text = string.Empty;
                txtNumeroUsuario.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtSenhaUsuario.Text))
            {
                lblSenhaUsuario.Text = msg;
                lblNomeUsuario.Text = lblEmailUsuario.Text = lblNumeroUsuario.Text = lblDataNascimento.Text = string.Empty;
                txtSenhaUsuario.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                lblDataNascimento.Text = msg;
                lblNomeUsuario.Text = lblEmailUsuario.Text = lblNumeroUsuario.Text = lblSenhaUsuario.Text = string.Empty;
                txtDataNascimento.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtIdUsuario.Text) && !Fup.HasFile)
            {
                valid = false;
            }

            else
            {
                valid = true;
            }

            return valid;
        }

        //record
        protected void btnRecord_Click(object sender, EventArgs e)
        {
            if (ValidaPage())
            {
                // Preenchendo as propriedades do objeto
                userDTO.NomeUsuario = txtNomeUsuario.Text;
                userDTO.EmailUsuario = txtEmailUsuario.Text;
                userDTO.NumeroUsuario = txtNumeroUsuario.Text;
                userDTO.SenhaUsuario = txtSenhaUsuario.Text;
                DateTime dt = DateTime.Parse(txtDataNascimento.Text);
                userDTO.DataNascimento = dt;
                userDTO.UsuarioTp = ddl1.SelectedValue;

                // Verifica se o usuário enviou uma nova foto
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
                    userDTO.FotoPerfil = img1.ImageUrl;
                }

                if (string.IsNullOrEmpty(txtIdUsuario.Text))
                {
                    // Cadastrando registro na base
                    userBLL.CreateUserBLL(userDTO);
                    Clear.ClearControl(this);
                    txtNomeUsuario.Focus();
                    LoadGv1();
                    lblMessage.Text = $"Usuário {userDTO.NomeUsuario.ToUpper()} cadastrado com sucesso!";
                }
                else
                {
                    // Editando registro na base
                    userDTO.IdUsuario = int.Parse(txtIdUsuario.Text);
                    userBLL.UpdateUserBLL(userDTO);
                    Clear.ClearControl(this);
                    txtNomeUsuario.Focus();
                    LoadGv1();
                    lblMessage.Text = $"Usuário {userDTO.NomeUsuario.ToUpper()} editado com sucesso!";
                }

                Response.Redirect(Request.Url.AbsoluteUri);
            }
        }

        //clean
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear.ClearControl(this);
            txtNomeUsuario.Focus();
            LoadGv1();
            //resetar a cor do gv1
            gv1.SelectedRowStyle.Reset();
        }

        //delete
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(txtIdUsuario.Text.Trim());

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

            Clear.ClearControl(this);
            LoadGv1();
            txtSearch.Focus();

            lblMessage.Text = "Usuário excluído com sucesso!";
        }

        //searchname
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (int.TryParse(txtSearch.Text, out int idUser))
                {
                    userDTO = userBLL.SearchIDBLL(idUser);
                    if (userDTO != null)
                    {
                        PreencheCampos();

                        int rowIndex = -1;
                        for (int i = 0; i < gv1.Rows.Count; i++)
                        {
                            if (gv1.Rows[i].Cells[1].Text == userDTO.IdUsuario.ToString())
                            {
                                rowIndex = i;
                                break;
                            }
                        }

                        if (rowIndex != -1)
                        {
                            gv1.SelectedIndex = rowIndex;
                        }
                        else
                        {
                            gv1.SelectedIndex = -1;
                        }

                        gv1.DataSource = userBLL.GetUserBLL();
                        gv1.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "Nenhum usuário encontrado com o ID informado.";
                        gv1.SelectedIndex = -1;
                        LoadField();
                    }
                }
                else
                {
                    string searchTerm = txtSearch.Text.Trim().ToLower();

                    List<UsuarioDTO> usersByName = userBLL.GetUserBLL()
                        .Where(u => u.NomeUsuario.ToLower().Contains(searchTerm))
                        .ToList();

                    List<UsuarioDTO> usersByType = userBLL.GetUserBLL()
                        .Where(u => u.UsuarioTp.ToLower().Contains(searchTerm))
                        .ToList();

                    List<UsuarioDTO> resultados = usersByName.Union(usersByType).ToList();

                    if (resultados.Count > 0)
                    {
                        gv1.DataSource = resultados;
                        gv1.DataBind();

                        gv1.SelectedIndex = -1;
                        LoadField();
                    }
                    else
                    {
                        lblMessage.Text = "Nenhum usuário encontrado com o nome ou tipo de usuário informado.";
                        gv1.SelectedIndex = -1;
                        LoadField();
                    }
                }
            }
            else
            {
                lblMessage.Text = "Por favor, insira um ID, nome ou tipo de usuário para buscar.";
                gv1.SelectedIndex = -1;
                LoadField();
            }
        }

        private void LoadField()
        {
            txtIdUsuario.Text = string.Empty;
            txtNomeUsuario.Text = string.Empty;
            txtEmailUsuario.Text = string.Empty;
            txtNumeroUsuario.Text = string.Empty;
            txtSenhaUsuario.Text = string.Empty;
            txtDataNascimento.Text = string.Empty;
            ddl1.SelectedIndex = 0;
        }

        //clearfilter
        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            Clear.ClearControl(this);
            txtSearch.Text = string.Empty;
            gv1.SelectedRowStyle.Reset();
            LoadGv1();
            txtSearch.Focus();
        }

        //proeencher dados
        private void PreencheCampos()
        {
            txtIdUsuario.Text = userDTO.IdUsuario.ToString();
            img1.ImageUrl = userDTO.FotoPerfil;
            txtNomeUsuario.Text = userDTO.NomeUsuario;
            txtEmailUsuario.Text = userDTO.EmailUsuario;
            txtNumeroUsuario.Text = userDTO.NumeroUsuario;
            txtSenhaUsuario.Text = userDTO.SenhaUsuario;
            txtDataNascimento.Text = userDTO.DataNascimento.ToString("dd/MM/yyyy");
            ddl1.SelectedValue = userDTO.UsuarioTp;
        }

        //search gv1
        protected void gv1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idUser = int.Parse(gv1.SelectedRow.Cells[1].Text);
            userDTO = userBLL.SearchIDBLL(idUser);
            PreencheCampos();
            Clear.ClearMsg(this);
        }

        protected void btnSair_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/index.html");
        }
    }
}