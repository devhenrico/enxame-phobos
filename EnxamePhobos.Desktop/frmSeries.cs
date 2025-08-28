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
    public partial class frmSeries: Form
    {
        SerieBLL serieBLL = new SerieBLL();
        UsuarioDTO userDTO = new UsuarioDTO();

        private List<SerieDTO> series;
        private int usuarioId;

        private ContextMenuStrip contextMenuStrip;
        private ListViewItem itemClicado;

        public frmSeries(UsuarioDTO usuario)
        {
            InitializeComponent();
            this.userDTO = usuario;
            this.usuarioId = userDTO.IdUsuario;

            CarregarSeriesTodosGeneros();
            lblSearch.Text = "";
            listViewSeries.ItemSelectionChanged += listViewSeries_ItemSelectionChanged;

            contextMenuStrip = new ContextMenuStrip();
            var adicionarToolStripMenuItem = new ToolStripMenuItem("Adicionar Favorito");
            adicionarToolStripMenuItem.Click += AdicionarToolStripMenuItem_Click;
            contextMenuStrip.Items.Add(adicionarToolStripMenuItem);

            listViewSeries.ContextMenuStrip = contextMenuStrip;
            contextMenuStrip.Opening += ContextMenuStrip_Opening;
        }

        private void listViewSeries_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            e.Item.Selected = false;
        }

        private void CarregarSeriesTodosGeneros()
        {
            List<string> generos = new List<string> { "Ação", "Comédia", "Ficção Científica", "Romance", "Terror" };

            series = new List<SerieDTO>();

            foreach (var genero in generos)
            {
                var seriesPorGenero = serieBLL.FilterByGeneroBLL(genero);
                series.AddRange(seriesPorGenero);
            }

            series = series.OrderBy(s => s.TituloSerie).ToList();

            AtualizarListView(series);
        }

        private void AtualizarListView(List<SerieDTO> series)
        {
            listViewSeries.Clear();
            listViewSeries.View = View.LargeIcon;
            listViewSeries.LargeImageList = new ImageList
            {
                ImageSize = new Size(166, 90),
                ColorDepth = ColorDepth.Depth32Bit
            };

            string caminhoBase = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            foreach (var serie in series)
            {
                string caminhoCompleto = Path.Combine(caminhoBase, Path.GetFileName(serie.UrlSerie));

                if (File.Exists(caminhoCompleto))
                {
                    var imagem = Image.FromFile(caminhoCompleto);
                    listViewSeries.LargeImageList.Images.Add(imagem);
                }

                var item = new ListViewItem
                {
                    Text = serie.TituloSerie,
                    ImageIndex = listViewSeries.LargeImageList.Images.Count - 1,
                    Tag = serie.IdSerie
                };

                listViewSeries.Items.Add(item);
            }
        }

        private void ContextMenuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var posicaoCursor = listViewSeries.PointToClient(Cursor.Position);
            itemClicado = listViewSeries.GetItemAt(posicaoCursor.X, posicaoCursor.Y);

            if (userDTO.UsuarioTp != "2" && userDTO.UsuarioTp != "Usuário")
            {
                e.Cancel = true;
            }
        }

        private void AdicionarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (itemClicado != null && (userDTO.UsuarioTp == "2" || userDTO.UsuarioTp == "Usuário"))
            {
                int serieId = Convert.ToInt32(itemClicado.Tag);

                if (IsFavorito(serieId))
                {
                    MessageBox.Show("Esta série já está na sua lista de favoritos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    serieBLL.AdicionarFavoritoBLL(usuarioId, serieId);
                    MessageBox.Show("Série adicionada aos favoritos!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private bool IsFavorito(int serieId)
        {
            List<FavoritoSerieDTO> favoritos = serieBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
            return favoritos.Any(f => f.SerieId == serieId);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string titulo = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(titulo))
            {
                var seriesFiltrados = series
                    .Where(f => f.TituloSerie.ToLower().Contains(titulo))
                    .ToList();

                if (seriesFiltrados.Count > 0)
                {
                    AtualizarListView(seriesFiltrados);
                    lblSearch.Text = "";
                }
                else
                {
                    listViewSeries.Clear();
                    lblSearch.Text = "Nenhuma série encontrada com o título pesquisado.";
                }
            }
            else
            {
                lblSearch.Text = "Digite um título para pesquisar.";
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            CarregarSeriesTodosGeneros();
            lblSearch.Text = "";
        }
    }
}
