using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using EnxamePhobos.UI.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.adm
{
    public partial class ManageAdmFilme : System.Web.UI.Page
    {
        //recursos globais
        FilmeBLL filmeBLL = new FilmeBLL();
        FilmeDTO filmeDTO = new FilmeDTO();
        UsuarioDTO userDTO = new UsuarioDTO();

        string msg = "O campo precisa ser preenchido corretamente!";

        //page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGv2();
                LoadDDLClassificacao();
                LoadDDLGenero();
                txtIdFilme.Enabled = false;

                if (Session["FotoPerfil"] != null)
                {
                    string fotoPerfilUrl = Session["FotoPerfil"].ToString();
                    imgUsuarioLogado.ImageUrl = fotoPerfilUrl;
                }
            }
        }

        protected void gv2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gv2, "Select$" + e.Row.RowIndex);
                e.Row.Style["cursor"] = "pointer";
            }
        }

        //LoadGv2
        public void LoadGv2()
        {
            gv2.DataSource = filmeBLL.GetFilmeBLL();
            gv2.DataBind();
        }

        //LoadDDLClassificacao
        public void LoadDDLClassificacao()
        {
            ddlClassificacao.DataSource = filmeBLL.LoadDDLClassificacaoBLL();
            ddlClassificacao.DataBind();

            ddlClassificacao.Items.Insert(0, new ListItem("Selecionar a Classificação", ""));
        }

        //LoadDDLGenero
        public void LoadDDLGenero()
        {
            ddlGenero.DataSource = filmeBLL.LoadDDLGeneroBLL();
            ddlGenero.DataBind();

            ddlGenero.Items.Insert(0, new ListItem("Selecionar o Gênero", ""));
        }

        //ValidaPage
        public bool ValidaPage()
        {
            bool valid;

            if (string.IsNullOrEmpty(txtTitulo.Text))
            {
                lblTitulo.Text = msg;
                lblProdutora.Text = lblAno.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text  = string.Empty;
                txtTitulo.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtProdutora.Text))
            {
                lblProdutora.Text = msg;
                lblTitulo.Text = lblAno.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text  = string.Empty;
                txtProdutora.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtAno.Text) || !int.TryParse(txtAno.Text, out _))
            {
                lblAno.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text  = string.Empty;
                txtAno.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtDuracao.Text))
            {
                lblDuracao.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = lblDescricao.Text = lblLink.Text  = string.Empty;
                txtDuracao.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtDescricao.Text))
            {
                lblDescricao.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = txtDuracao.Text = lblLink.Text  = string.Empty;
                txtDescricao.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtLink.Text))
            {
                lblLink.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = txtDuracao.Text  = string.Empty;
                txtLink.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtIdFilme.Text) && !Fup.HasFile)
            {
                valid = false;
            }

            else
            {
                valid = true;
            }

            return valid;
        }

        //PreencheCampos
        public void PreencheCampos()
        {
            txtIdFilme.Text = filmeDTO.IdFilme.ToString();
            txtTitulo.Text = filmeDTO.TituloFilme;
            txtProdutora.Text = filmeDTO.ProdutoraFilme;
            txtAno.Text = filmeDTO.AnoFilme.ToString();
            txtDuracao.Text = filmeDTO.DuracaoFilme;
            txtDescricao.Text = filmeDTO.DescricaoFilme;
            txtLink.Text = filmeDTO.LinkFilme;
            ddlClassificacao.SelectedValue = filmeDTO.ClassificacaoId;
            ddlGenero.SelectedValue = filmeDTO.GeneroId;
            img2.ImageUrl = filmeDTO.UrlFilme;
        }

        //record
        protected void btnRecord_Click(object sender, EventArgs e)
        {

            if (ValidaPage())
            {
                //preenchendo as propriedades do objeto
                filmeDTO.TituloFilme = txtTitulo.Text.Trim();
                filmeDTO.ProdutoraFilme = txtProdutora.Text.Trim();
                filmeDTO.AnoFilme = int.Parse(txtAno.Text.Trim());
                filmeDTO.DuracaoFilme = txtDuracao.Text.Trim();
                filmeDTO.DescricaoFilme = txtDescricao.Text.Trim();
                filmeDTO.LinkFilme = txtLink.Text.Trim();
                filmeDTO.GeneroId = ddlGenero.SelectedValue;
                filmeDTO.ClassificacaoId = ddlClassificacao.SelectedValue;

                //imagem
                if (Fup.HasFile)
                {
                    string newFileName = $"filme-{filmeDTO.IdFilme}.png";
                    string serverPath = Server.MapPath($"~/img/{newFileName}");

                    Fup.PostedFile.SaveAs(serverPath);

                    string pathImg = $"~/img/{newFileName}";
                    filmeDTO.UrlFilme = pathImg;
                }
                else if (!string.IsNullOrEmpty(txtIdFilme.Text) && string.IsNullOrEmpty(filmeDTO.UrlFilme))
                {
                    filmeDTO.UrlFilme = img2.ImageUrl;
                }
                else
                {
                    filmeDTO.UrlFilme = null;
                }

                Session["FotoPerfil"] = userDTO.FotoPerfil;

                //checando qual procedimento invocar
                if (string.IsNullOrEmpty(txtIdFilme.Text))
                {
                    //cadastrando registro na base
                    filmeBLL.CreateFilmeBLL(filmeDTO);
                    Clear.ClearControl(this);
                    txtSearch.Focus();
                    LoadGv2();
                    lblMessage.Text = $"Filme {filmeDTO.TituloFilme.ToUpper()} cadastrado com sucesso!";

                }
                else
                {
                    //editando registro na base
                    filmeDTO.IdFilme = int.Parse(txtIdFilme.Text);
                    filmeBLL.UpdateFilmeBLL(filmeDTO);
                    Clear.ClearControl(this);
                    txtSearch.Focus();
                    LoadGv2();
                    lblMessage.Text = $"Filme {filmeDTO.TituloFilme.ToUpper()} editado com sucesso!";
                }

                Response.Redirect(Request.Url.AbsoluteUri);
            }
        }

        //clear
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear.ClearControl(this);
            gv2.SelectedRowStyle.Reset();
            txtSearch.Focus();
            LoadGv2();
        }

        //delete
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            filmeDTO.IdFilme = int.Parse(txtIdFilme.Text.Trim());

            //pegando nome do filme
            filmeDTO = filmeBLL.SearchIDBLL(filmeDTO.IdFilme);

            filmeBLL.DeleteFilmeBLL(filmeDTO.IdFilme);
            Clear.ClearControl(this);
            LoadGv2();
            txtSearch.Focus();
            lblMessage.Text = $"Filme {filmeDTO.TituloFilme.ToUpper()} excluído com sucesso!";
        }

        //clearfilter
        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            Clear.ClearControl(this);
            txtSearch.Text = string.Empty;
            gv2.SelectedRowStyle.Reset();
            LoadGv2();
            txtSearch.Focus();
        }

        //searchtitle
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (int.TryParse(txtSearch.Text, out int idFilme))
                {
                    filmeDTO = filmeBLL.SearchIDBLL(idFilme);
                    if (filmeDTO != null)
                    {
                        PreencheCampos();

                        int rowIndex = -1;
                        for (int i = 0; i < gv2.Rows.Count; i++)
                        {
                            if (gv2.Rows[i].Cells[1].Text == filmeDTO.IdFilme.ToString())
                            {
                                rowIndex = i;
                                break;
                            }
                        }

                        if (rowIndex != -1)
                        {
                            gv2.SelectedIndex = rowIndex;
                        }
                        else
                        {
                            gv2.SelectedIndex = -1;
                        }

                        gv2.DataSource = filmeBLL.GetFilmeBLL();
                        gv2.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "Nenhum filme encontrado com o ID informado.";
                        LoadField();
                        gv2.SelectedIndex = -1;
                    }
                }
                else
                {
                    string searchTerm = txtSearch.Text.Trim().ToLower();

                    List<FilmeDTO> filmesByTitle = filmeBLL.GetFilmeBLL()
                        .Where(f => f.TituloFilme.ToLower().Contains(searchTerm))
                        .ToList();

                    List<FilmeDTO> filmesByGenero = filmeBLL.GetFilmeBLL()
                        .Where(f => f.GeneroId.ToLower().Contains(searchTerm))
                        .ToList();

                    List<FilmeDTO> resultados = filmesByTitle.Union(filmesByGenero).ToList();

                    if (resultados.Count > 0)
                    {
                        gv2.DataSource = resultados;
                        gv2.DataBind();

                        var filmeExato = resultados.FirstOrDefault(f => f.TituloFilme.ToLower() == searchTerm);
                        if (filmeExato != null)
                        {
                            PreencheCampos();

                            int rowIndex = -1;
                            for (int i = 0; i < gv2.Rows.Count; i++)
                            {
                                if (gv2.Rows[i].Cells[1].Text == filmeExato.IdFilme.ToString())
                                {
                                    rowIndex = i;
                                    break;
                                }
                            }

                            if (rowIndex != -1)
                            {
                                gv2.SelectedIndex = rowIndex;
                            }
                        }
                        else
                        {
                            gv2.SelectedIndex = -1;
                            LoadField();
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Nenhum filme encontrado com o título ou gênero informado.";
                        gv2.SelectedIndex = -1;
                        LoadField();
                    }
                }
            }
            else
            {
                lblMessage.Text = "Por favor, insira um ID, título ou gênero para buscar.";
                gv2.SelectedIndex = -1;
                LoadField();
            }
        }

        private void LoadField()
        {
            txtIdFilme.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            txtProdutora.Text = string.Empty;
            txtAno.Text = string.Empty;
            txtDuracao.Text = string.Empty;
            txtDescricao.Text = string.Empty;
            txtLink.Text = string.Empty;
            ddlClassificacao.SelectedIndex = 0;
            ddlGenero.SelectedIndex = 0;
        }

        //search gv2
        protected void gv2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idFIlme = int.Parse(gv2.SelectedRow.Cells[1].Text);
            filmeDTO = filmeBLL.SearchIDBLL(idFIlme);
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