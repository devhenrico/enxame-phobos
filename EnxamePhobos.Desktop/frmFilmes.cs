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
    public partial class frmFilmes : Form
    {
        FilmeBLL filmeBLL = new FilmeBLL();
        UsuarioDTO userDTO = new UsuarioDTO();

        private List<FilmeDTO> filmes;
        private int usuarioId;

        private ContextMenuStrip contextMenuStrip;
        private ListViewItem itemClicado;

        public frmFilmes(UsuarioDTO usuario)
        {
            InitializeComponent();
            this.userDTO = usuario;
            this.usuarioId = userDTO.IdUsuario;

            CarregarFilmesTodosGeneros();
            lblSearch.Text = "";
            listViewFilmes.ItemSelectionChanged += listViewFilmes_ItemSelectionChanged;

            contextMenuStrip = new ContextMenuStrip();
            var adicionarToolStripMenuItem = new ToolStripMenuItem("Adicionar Favorito");
            adicionarToolStripMenuItem.Click += AdicionarToolStripMenuItem_Click;
            contextMenuStrip.Items.Add(adicionarToolStripMenuItem);

            listViewFilmes.ContextMenuStrip = contextMenuStrip;
            contextMenuStrip.Opening += ContextMenuStrip_Opening;
        }

        private void listViewFilmes_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            e.Item.Selected = false;
        }

        private void CarregarFilmesTodosGeneros()
        {
            List<string> generos = new List<string> { "Ação", "Comédia", "Ficção Científica", "Romance", "Terror" };

            filmes = new List<FilmeDTO>();

            foreach (var genero in generos)
            {
                var filmesPorGenero = filmeBLL.FilterByGeneroBLL(genero);
                filmes.AddRange(filmesPorGenero);
            }
            filmes = filmes.OrderBy(s => s.TituloFilme).ToList();

            AtualizarListView(filmes);
        }

        private void AtualizarListView(List<FilmeDTO> filmes)
        {
            listViewFilmes.Clear();
            listViewFilmes.View = View.LargeIcon;
            listViewFilmes.LargeImageList = new ImageList
            {
                ImageSize = new Size(165, 90),
                ColorDepth = ColorDepth.Depth32Bit
            };

            string caminhoBase = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            foreach (var filme in filmes)
            {
                string caminhoCompleto = Path.Combine(caminhoBase, Path.GetFileName(filme.UrlFilme));

                if (File.Exists(caminhoCompleto))
                {
                    var imagem = Image.FromFile(caminhoCompleto);
                    listViewFilmes.LargeImageList.Images.Add(imagem);
                }

                var item = new ListViewItem
                {
                    Text = filme.TituloFilme,
                    ImageIndex = listViewFilmes.LargeImageList.Images.Count - 1,
                    Tag = filme.IdFilme
                };

                listViewFilmes.Items.Add(item);
            }
        }

        private void ContextMenuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var posicaoCursor = listViewFilmes.PointToClient(Cursor.Position);
            itemClicado = listViewFilmes.GetItemAt(posicaoCursor.X, posicaoCursor.Y);

            if (userDTO.UsuarioTp != "2" && userDTO.UsuarioTp != "Usuário")
            {
                e.Cancel = true;
            }
        }

        private void AdicionarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (itemClicado != null && (userDTO.UsuarioTp == "2" || userDTO.UsuarioTp == "Usuário"))
            {
                int filmeId = Convert.ToInt32(itemClicado.Tag);

                if (IsFavorito(filmeId))
                {
                    MessageBox.Show("Este filme já está na sua lista de favoritos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    filmeBLL.AdicionarFavoritoBLL(usuarioId, filmeId);
                    MessageBox.Show("Filme adicionado aos favoritos!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private bool IsFavorito(int filmeId)
        {
            List<FavoritoFilmeDTO> favoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(usuarioId);
            return favoritos.Any(f => f.FilmeId == filmeId);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            CarregarFilmesTodosGeneros();
            lblSearch.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string titulo = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(titulo))
            {
                var filmesFiltrados = filmes
                    .Where(f => f.TituloFilme.ToLower().Contains(titulo))
                    .ToList();

                if (filmesFiltrados.Count > 0)
                {
                    AtualizarListView(filmesFiltrados);
                    lblSearch.Text = "";
                }
                else
                {
                    listViewFilmes.Clear();
                    lblSearch.Text = "Nenhum filme encontrado com o título pesquisado.";
                }
            }
            else
            {
                lblSearch.Text = "Digite um título para pesquisar.";
            }
        }
    }
}