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
    public partial class ManageAdmSerie : System.Web.UI.Page
    {
        SerieBLL serieBLL = new SerieBLL();
        SerieDTO serieDTO = new SerieDTO();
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
                txtIdSerie.Enabled = false;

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
            gv2.DataSource = serieBLL.GetSerieBLL();
            gv2.DataBind();
        }

        //LoadDDLClassificacao
        public void LoadDDLClassificacao()
        {
            ddlClassificacao.DataSource = serieBLL.LoadDDLClassificacaoBLL();
            ddlClassificacao.DataBind();

            ddlClassificacao.Items.Insert(0, new ListItem("Selecionar a Classificação", ""));
        }

        //LoadDDLGenero
        public void LoadDDLGenero()
        {
            ddlGenero.DataSource = serieBLL.LoadDDLGeneroBLL();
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
                lblProdutora.Text = lblAno.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text = string.Empty;
                txtTitulo.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtProdutora.Text))
            {
                lblProdutora.Text = msg;
                lblTitulo.Text = lblAno.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text = string.Empty;
                txtProdutora.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtAno.Text) || !int.TryParse(txtAno.Text, out _))
            {
                lblAno.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text = string.Empty;
                txtAno.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtDuracao.Text))
            {
                lblDuracao.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = lblDescricao.Text = lblLink.Text = string.Empty;
                txtDuracao.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtDescricao.Text))
            {
                lblDescricao.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = txtDuracao.Text = lblLink.Text = string.Empty;
                txtDescricao.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtLink.Text))
            {
                lblLink.Text = msg;
                lblTitulo.Text = lblProdutora.Text = lblAno.Text = txtDuracao.Text = string.Empty;
                txtLink.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtIdSerie.Text) && !Fup.HasFile)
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
            txtIdSerie.Text = serieDTO.IdSerie.ToString();
            txtTitulo.Text = serieDTO.TituloSerie;
            txtProdutora.Text = serieDTO.ProdutoraSerie;
            txtAno.Text = serieDTO.AnoSerie.ToString();
            txtDuracao.Text = serieDTO.DuracaoSerie;
            txtDescricao.Text = serieDTO.DescricaoSerie;
            txtLink.Text = serieDTO.LinkSerie;
            ddlClassificacao.SelectedValue = serieDTO.ClassificacaoId;
            ddlGenero.SelectedValue = serieDTO.GeneroId;
            img2.ImageUrl = serieDTO.UrlSerie;
        }

        //record
        protected void btnRecord_Click(object sender, EventArgs e)
        {

            if (ValidaPage())
            {
                //preenchendo as propriedades do objeto
                serieDTO.TituloSerie = txtTitulo.Text.Trim();
                serieDTO.ProdutoraSerie = txtProdutora.Text.Trim();
                serieDTO.AnoSerie = int.Parse(txtAno.Text.Trim());
                serieDTO.DuracaoSerie = txtDuracao.Text.Trim();
                serieDTO.DescricaoSerie = txtDescricao.Text.Trim();
                serieDTO.LinkSerie = txtLink.Text.Trim();
                serieDTO.GeneroId = ddlGenero.SelectedValue;
                serieDTO.ClassificacaoId = ddlClassificacao.SelectedValue;

                //imagem
                if (Fup.HasFile)
                {
                    string newFileName = $"serie-{serieDTO.IdSerie}.png";
                    string serverPath = Server.MapPath($"~/img/{newFileName}");

                    Fup.PostedFile.SaveAs(serverPath);

                    string pathImg = $"~/img/{newFileName}";
                    serieDTO.UrlSerie = pathImg;
                }
                else if (!string.IsNullOrEmpty(txtIdSerie.Text) && string.IsNullOrEmpty(serieDTO.UrlSerie))
                {
                    serieDTO.UrlSerie = img2.ImageUrl;
                }
                else
                {
                    serieDTO.UrlSerie = null;
                }

                Session["FotoPerfil"] = userDTO.FotoPerfil;

                //checando qual procedimento invocar
                if (string.IsNullOrEmpty(txtIdSerie.Text))
                {
                    //cadastrando registro na base
                    serieBLL.CreateSerieBLL(serieDTO);
                    Clear.ClearControl(this);
                    txtSearch.Focus();
                    LoadGv2();
                    lblMessage.Text = $"Série {serieDTO.TituloSerie.ToUpper()} cadastrada com sucesso!";

                }
                else
                {
                    //editando registro na base
                    serieDTO.IdSerie = int.Parse(txtIdSerie.Text);
                    serieBLL.UpdateSerieBLL(serieDTO);
                    Clear.ClearControl(this);
                    txtSearch.Focus();
                    LoadGv2();
                    lblMessage.Text = $"Série {serieDTO.TituloSerie.ToUpper()} editada com sucesso!";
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
            serieDTO.IdSerie = int.Parse(txtIdSerie.Text.Trim());

            //pegando nome do serie
            serieDTO = serieBLL.SearchIDBLL(serieDTO.IdSerie);

            serieBLL.DeleteSerieBLL(serieDTO.IdSerie);
            Clear.ClearControl(this);
            LoadGv2();
            txtSearch.Focus();
            lblMessage.Text = $"Série {serieDTO.TituloSerie.ToUpper()} excluída com sucesso!";
        }

        //clearfilter
        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            Clear.ClearControl(this);
            txtSearch.Text = string.Empty;
            gv2.SelectedRowStyle.Reset();
            txtSearch.Focus();
            LoadGv2();
        }

        //searchtitle
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                if (int.TryParse(txtSearch.Text, out int idSerie))
                {
                    serieDTO = serieBLL.SearchIDBLL(idSerie);
                    if (serieDTO != null)
                    {
                        PreencheCampos();

                        int rowIndex = -1;
                        for (int i = 0; i < gv2.Rows.Count; i++)
                        {
                            if (gv2.Rows[i].Cells[1].Text == serieDTO.IdSerie.ToString())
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

                        gv2.DataSource = serieBLL.GetSerieBLL();
                        gv2.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "Nenhuma série encontrada com o ID informado.";
                        gv2.SelectedIndex = -1;
                        LoadField();
                    }
                }
                else
                {
                    string searchTerm = txtSearch.Text.Trim().ToLower();

                    List<SerieDTO> seriesByTitle = serieBLL.GetSerieBLL()
                        .Where(f => f.TituloSerie.ToLower().Contains(searchTerm))
                        .ToList();

                    List<SerieDTO> seriesByGenero = serieBLL.GetSerieBLL()
                        .Where(f => f.GeneroId.ToLower().Contains(searchTerm))
                        .ToList();

                    List<SerieDTO> resultados = seriesByTitle.Union(seriesByGenero).ToList();

                    if (resultados.Count > 0)
                    {
                        gv2.DataSource = resultados;
                        gv2.DataBind();

                        var serieExato = resultados.FirstOrDefault(f => f.TituloSerie.ToLower() == searchTerm);
                        if (serieExato != null)
                        {
                            PreencheCampos();

                            int rowIndex = -1;
                            for (int i = 0; i < gv2.Rows.Count; i++)
                            {
                                if (gv2.Rows[i].Cells[1].Text == serieExato.IdSerie.ToString())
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
                        lblMessage.Text = "Nenhuma série encontrada com o título ou gênero informado.";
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
            txtIdSerie.Text = string.Empty;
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
            serieDTO = serieBLL.SearchIDBLL(idFIlme);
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