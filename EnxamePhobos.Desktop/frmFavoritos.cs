using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmFavoritos : Form
    {
        FilmeBLL filmeBLL = new FilmeBLL();
        SerieBLL serieBLL = new SerieBLL();
        int usuarioId;

        private List<FavoritoFilmeDTO> todosFilmesFavoritos;
        private List<FavoritoSerieDTO> todasSeriesFavoritas;

        private ContextMenuStrip contextMenuStrip;
        private ListViewItem itemClicado;

        public frmFavoritos(int idUsuario)
        {
            InitializeComponent();
            usuarioId = idUsuario;

            listViewFavoritos.View = View.LargeIcon;
            listViewFavoritos.LargeImageList = new ImageList
            {
                ImageSize = new Size(165, 90),
                ColorDepth = ColorDepth.Depth32Bit
            };

            contextMenuStrip = new ContextMenuStrip();
            var removerToolStripMenuItem = new ToolStripMenuItem("Remover Faavorito");
            removerToolStripMenuItem.Click += RemoverToolStripMenuItem_Click;
            contextMenuStrip.Items.Add(removerToolStripMenuItem);

            listViewFavoritos.ContextMenuStrip = contextMenuStrip;

            contextMenuStrip.Opening += ContextMenuStrip_Opening;

            CarregarFavoritos();

            listViewFavoritos.ItemSelectionChanged += listViewFavoritos_ItemSelectionChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void listViewFavoritos_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            e.Item.Selected = false;
        }

        private void CarregarFavoritos()
        {
            todosFilmesFavoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
            todasSeriesFavoritas = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId);

            AtualizarListView(todosFilmesFavoritos, todasSeriesFavoritas);
        }

        private void AtualizarListView(List<FavoritoFilmeDTO> filmes, List<FavoritoSerieDTO> series)
        {
            listViewFavoritos.Items.Clear();
            listViewFavoritos.LargeImageList.Images.Clear();

            var todosItens = new List<dynamic>();

            foreach (var filme in filmes)
            {
                todosItens.Add(new
                {
                    Tipo = "filme",
                    Titulo = filme.TituloFilme,
                    Url = filme.UrlFilme,
                    Id = filme.FilmeId
                });
            }

            foreach (var serie in series)
            {
                todosItens.Add(new
                {
                    Tipo = "serie",
                    Titulo = serie.TituloSerie,
                    Url = serie.UrlSerie,
                    Id = serie.SerieId
                });
            }

            var itensOrdenados = todosItens.OrderBy(item => item.Titulo).ToList();

            string caminhoBase = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            foreach (var item in itensOrdenados)
            {
                string caminhoCompleto = Path.Combine(caminhoBase, Path.GetFileName(item.Url));

                if (File.Exists(caminhoCompleto))
                {
                    var imagem = Image.FromFile(caminhoCompleto);
                    listViewFavoritos.LargeImageList.Images.Add(imagem);
                }

                var listViewItem = new ListViewItem
                {
                    Text = item.Titulo,
                    ImageIndex = listViewFavoritos.LargeImageList.Images.Count - 1,
                    Tag = $"{item.Tipo}|{item.Id}"
                };

                listViewFavoritos.Items.Add(listViewItem);
            }

            lblMessage.Visible = listViewFavoritos.Items.Count == 0;
        }

        private void ContextMenuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var posicaoCursor = listViewFavoritos.PointToClient(Cursor.Position);
            itemClicado = listViewFavoritos.GetItemAt(posicaoCursor.X, posicaoCursor.Y);

            if (itemClicado == null)
            {
                e.Cancel = true;
            }
        }

        private void RemoverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (itemClicado != null)
            {
                string tag = itemClicado.Tag.ToString();
                string tipo = tag.Split('|')[0];
                int id = Convert.ToInt32(tag.Split('|')[1]);

                if (tipo == "filme")
                {
                    filmeBLL.RemoverFavoritoBLL(usuarioId, id);
                }
                else if (tipo == "serie")
                {
                    serieBLL.RemoverFavoritoBLL(usuarioId, id);
                }

                listViewFavoritos.Items.Remove(itemClicado);
                itemClicado = null;

                lblMessage.Visible = listViewFavoritos.Items.Count == 0;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string termoPesquisa = txtSearch.Text.Trim().ToLower();

            var filmesFiltrados = todosFilmesFavoritos
                .Where(f => f.TituloFilme.ToLower().Contains(termoPesquisa))
                .ToList();

            var seriesFiltradas = todasSeriesFavoritas
                .Where(s => s.TituloSerie.ToLower().Contains(termoPesquisa))
                .ToList();

            AtualizarListView(filmesFiltrados, seriesFiltradas);
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            CarregarFavoritos();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
