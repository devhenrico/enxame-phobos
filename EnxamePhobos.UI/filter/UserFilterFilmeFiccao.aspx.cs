using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using EnxamePhobos.UI.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.filter
{
    public partial class UserFilterFilmeFiccao : System.Web.UI.Page
    {
        FilmeBLL filmeBLL = new FilmeBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.MaintainScrollPositionOnPostBack = true;

            if (!IsPostBack)
            {
                string genero = "Ficção Científica";

                List<FilmeDTO> filmes = filmeBLL.FilterByGeneroBLL(genero);
                CarregarFilme(filmes);
            }
        }

        public void CarregarFilme(List<FilmeDTO> filmes)
        {
            FilmesRepeater.DataSource = filmes;
            FilmesRepeater.DataBind();
        }

        public string GetClassificacao(object classificacaoId)
        {
            if (classificacaoId != null)
            {
                switch (classificacaoId.ToString())
                {
                    case "L":
                        return "classificacao-l";
                    case "12":
                        return "classificacao-12";
                    case "18":
                        return "classificacao-18";
                    default:
                        return "";
                }
            }
            return "";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string titulo = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(titulo))
            {
                List<FilmeDTO> filmes = filmeBLL.FilterByGeneroBLL("Ficção Científica");
                var filmesFiltrados = filmes
                    .Where(f => f.TituloFilme.ToLower().Contains(titulo))
                    .ToList();

                if (filmesFiltrados.Count > 0)
                {
                    CarregarFilme(filmesFiltrados);
                    lblSearch.Text = "";
                }
                else
                {
                    CarregarFilme(new List<FilmeDTO>());
                    lblSearch.Text = "Nenhum filme encontrado com o título pesquisado";
                }
            }
            else
            {
                lblSearch.Text = "Digite um título para pesquisar.";
            }
        }

        //clearfilter
        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            List<FilmeDTO> filmes = filmeBLL.FilterByGeneroBLL("Ficção Científica");
            CarregarFilme(filmes);
            Clear.ClearControl(this);
            txtSearch.Focus();
        }

        protected void btnFavorito_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int filmeId = Convert.ToInt32(btn.CommandArgument);
            int usuarioId = Convert.ToInt32(Session["UserId"]);

            if (IsFavorito(filmeId))
            {
                filmeBLL.RemoverFavoritoBLL(usuarioId, filmeId);
            }
            else
            {
                filmeBLL.AdicionarFavoritoBLL(usuarioId, filmeId);
            }

            List<FilmeDTO> filmes = filmeBLL.FilterByGeneroBLL("Ficção Científica");
            CarregarFilme(filmes);
        }

        protected bool IsFavorito(int filmeId)
        {
            int usuarioId = Convert.ToInt32(Session["UserId"]);
            List<FavoritoFilmeDTO> favoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
            return favoritos.Any(f => f.FilmeId == filmeId);
        }
    }
}