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
    public partial class UserFilterSerieFiccao : System.Web.UI.Page
    {
        SerieBLL serieBLL = new SerieBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.MaintainScrollPositionOnPostBack = true;

            if (!IsPostBack)
            {
                string genero = "Ficção Científica";

                List<SerieDTO> series = serieBLL.FilterByGeneroBLL(genero);
                Session["SeriesCarregadas"] = series;
                CarregarSerie(series);
            }
        }

        public void CarregarSerie(List<SerieDTO> series)
        {
            SeriesRepeater.DataSource = series;
            SeriesRepeater.DataBind();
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
                List<SerieDTO> series = serieBLL.FilterByGeneroBLL("Ficção Científica");
                var seriesFiltrados = series
                    .Where(f => f.TituloSerie.ToLower().Contains(titulo))
                    .ToList();

                if (seriesFiltrados.Count > 0)
                {
                    CarregarSerie(seriesFiltrados);
                    lblSearch.Text = "";
                }
                else
                {
                    CarregarSerie(new List<SerieDTO>());
                    lblSearch.Text = "Nenhuma série encontrada com o título pesquisado";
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
            List<SerieDTO> series = serieBLL.FilterByGeneroBLL("Ficção Científica");
            CarregarSerie(series);
            Clear.ClearControl(this);
            txtSearch.Focus();
        }

        protected void btnFavorito_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int serieId = Convert.ToInt32(btn.CommandArgument);
            int usuarioId = Convert.ToInt32(Session["UserId"]);

            if (IsFavorito(serieId))
            {
                serieBLL.RemoverFavoritoBLL(usuarioId, serieId);
            }
            else
            {
                serieBLL.AdicionarFavoritoBLL(usuarioId, serieId);
            }

            List<SerieDTO> series = serieBLL.FilterByGeneroBLL("Ficção Científica");
            CarregarSerie(series);
        }

        protected bool IsFavorito(int serieId)
        {
            int usuarioId = Convert.ToInt32(Session["UserId"]);
            List<FavoritoSerieDTO> favoritos = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
            return favoritos.Any(f => f.SerieId == serieId);
        }
    }
}