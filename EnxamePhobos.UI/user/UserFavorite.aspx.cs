using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.user
{
    public partial class UserFavorite : System.Web.UI.Page
    {
        FilmeBLL filmeBLL = new FilmeBLL();
        SerieBLL serieBLL = new SerieBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int usuarioId = Convert.ToInt32(Session["UserId"]);
                FavoritosFilme(usuarioId);
                FavoritosSerie(usuarioId);
            }
        }

        public void FavoritosFilme(int usuarioId)
        {
            List<FavoritoFilmeDTO> favoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId);

            favoritos = favoritos.OrderByDescending(f => f.FilmeId).ToList();

            FavoritosFilmeRepeater.DataSource = favoritos;
            FavoritosFilmeRepeater.DataBind();

            MessageFilme.Visible = favoritos.Count == 0;
        }

        public void FavoritosSerie(int usuarioId)
        {
            List<FavoritoSerieDTO> favoritos = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId);

            favoritos = favoritos.OrderByDescending(s => s.SerieId).ToList();

            FavoritosSerieRepeater.DataSource = favoritos;
            FavoritosSerieRepeater.DataBind();

            MessageSerie.Visible = favoritos.Count == 0;
        }

        protected void btnRemover_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string commandArgument = btn.CommandArgument;

            string[] args = commandArgument.Split('|');
            string tipo = args[0];
            int id = Convert.ToInt32(args[1]);

            int usuarioId = Convert.ToInt32(Session["UserId"]);

            if (tipo == "filme")
            {
                filmeBLL.RemoverFavoritoBLL(usuarioId, id);
                string titulo = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(titulo))
                {
                    List<FavoritoFilmeDTO> filmesFiltrados = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId)
                        .Where(f => f.TituloFilme.ToLower().Contains(titulo))
                        .ToList();
                    FavoritosFilmeRepeater.DataSource = filmesFiltrados;
                    FavoritosFilmeRepeater.DataBind();
                    MessageFilme.Visible = filmesFiltrados.Count == 0;
                }
                else
                {
                    FavoritosFilme(usuarioId);
                }
            }
            else if (tipo == "serie")
            {
                serieBLL.RemoverFavoritoBLL(usuarioId, id);
                string titulo = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(titulo))
                {
                    List<FavoritoSerieDTO> seriesFiltradas = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId)
                        .Where(s => s.TituloSerie.ToLower().Contains(titulo))
                        .ToList();
                    FavoritosSerieRepeater.DataSource = seriesFiltradas;
                    FavoritosSerieRepeater.DataBind();
                    MessageSerie.Visible = seriesFiltradas.Count == 0;
                }
                else
                {
                    FavoritosSerie(usuarioId);
                }
            }
        }

        protected void btnSair_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/index.html");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string titulo = txtSearch.Text.Trim().ToLower();
            int usuarioId = Convert.ToInt32(Session["UserId"]);

            lblSearch.Text = "";

            if (!string.IsNullOrEmpty(titulo))
            {
                bool filmeEncontrado = false;
                bool serieEncontrada = false;

                // Filtra e ordena filmes por ID decrescente
                List<FavoritoFilmeDTO> favoritosFilme = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
                var filmesFiltrados = favoritosFilme
                    .Where(f => f.TituloFilme.ToLower().Contains(titulo))
                    .OrderByDescending(f => f.FilmeId)
                    .ToList();

                if (filmesFiltrados.Count > 0)
                {
                    FavoritosFilmeRepeater.DataSource = filmesFiltrados;
                    FavoritosFilmeRepeater.DataBind();
                    MessageFilme.Visible = false;
                    filmeEncontrado = true;
                }
                else
                {
                    FavoritosFilmeRepeater.DataSource = null;
                    FavoritosFilmeRepeater.DataBind();
                    MessageFilme.Visible = true;
                }

                List<FavoritoSerieDTO> favoritosSerie = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
                var seriesFiltradas = favoritosSerie
                    .Where(s => s.TituloSerie.ToLower().Contains(titulo))
                    .OrderByDescending(s => s.SerieId)
                    .ToList();

                if (seriesFiltradas.Count > 0)
                {
                    FavoritosSerieRepeater.DataSource = seriesFiltradas;
                    FavoritosSerieRepeater.DataBind();
                    MessageSerie.Visible = false;
                    serieEncontrada = true;
                }
                else
                {
                    FavoritosSerieRepeater.DataSource = null;
                    FavoritosSerieRepeater.DataBind();
                    MessageSerie.Visible = true;
                }

                if (!filmeEncontrado && !serieEncontrada)
                {
                    lblSearch.Text = "Nenhum filme ou série encontrado com o título pesquisado.";
                }
            }
            else
            {
                lblSearch.Text = "Digite um título para pesquisar.";
            }
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            int usuarioId = Convert.ToInt32(Session["UserId"]);
            FavoritosFilme(usuarioId);
            FavoritosSerie(usuarioId);
            txtSearch.Text = "";
            lblSearch.Text = "";
            txtSearch.Focus();
        }
    }
}