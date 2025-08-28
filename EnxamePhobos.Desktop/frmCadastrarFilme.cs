using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmCadastrarFilme : Form
    {
        FilmeBLL filmeBLL = new FilmeBLL();
        FilmeDTO filmeDTO = new FilmeDTO();

        string msg = "O campo precisa ser preenchido corretamente!";
        string imgPath = string.Empty;

        public frmCadastrarFilme()
        {
            InitializeComponent();
        }

        public void LoadCbo1()
        {
            cbo1.Items.Clear();
            cbo1.DisplayMember = "DescricaoClassificacao";
            cbo1.ValueMember = "IdClassificacao";
            cbo1.DataSource = filmeBLL.LoadDDLClassificacaoBLL();
        }

        public void LoadCbo2()
        {
            cbo2.Items.Clear();
            cbo2.DisplayMember = "DescricaoGenero";
            cbo2.ValueMember = "IdGenero";
            cbo2.DataSource = filmeBLL.LoadDDLGeneroBLL();
        }

        private void ClearField()
        {
            txtTitulo.Text = txtProdutora.Text = txtAno.Text = txtDuracao.Text = txtDescricao.Text = txtLink.Text = string.Empty;
            lblTitulo.Text = lblProdutora.Text = lblAno.Text = lblDuracao.Text = lblDescricao.Text = lblLink.Text = string.Empty;
            cbo1.SelectedIndex = -1;
            cbo2.SelectedIndex = -1;
            picFilme.Image = null;
            imgPath = string.Empty;
            txtTitulo.Focus();
        }

        public bool ValidaForm()
        {
            if (string.IsNullOrEmpty(txtTitulo.Text))
            {
                lblTitulo.Text = msg;
                txtTitulo.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtProdutora.Text))
            {
                lblProdutora.Text = msg;
                txtProdutora.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtAno.Text) || !int.TryParse(txtAno.Text, out _))
            {
                lblAno.Text = msg;
                txtAno.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtDuracao.Text))
            {
                lblDuracao.Text = msg;
                txtDuracao.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtDescricao.Text))
            {
                lblDescricao.Text = msg;
                txtDescricao.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtLink.Text))
            {
                lblLink.Text = msg;
                txtLink.Focus();
                return false;
            }
            if (cbo1.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione uma classificação!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbo1.Focus();
                return false;
            }
            if (cbo2.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um gênero!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbo2.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(imgPath))
            {
                MessageBox.Show("Selecione uma imagem!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidaForm())
            {
                string nomeImagem = $"filme-{filmeDTO.IdFilme}.png";

                string caminhoServidor = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", nomeImagem);

                File.Copy(imgPath, caminhoServidor, true);

                filmeDTO.UrlFilme = $"~/img/{nomeImagem}";

                filmeDTO.TituloFilme = txtTitulo.Text.Trim();
                filmeDTO.ProdutoraFilme = txtProdutora.Text.Trim();
                filmeDTO.AnoFilme = int.Parse(txtAno.Text.Trim());
                filmeDTO.DuracaoFilme = txtDuracao.Text.Trim();
                filmeDTO.DescricaoFilme = txtDescricao.Text.Trim();
                filmeDTO.LinkFilme = txtLink.Text.Trim();
                filmeDTO.GeneroId = cbo1.SelectedValue.ToString();
                filmeDTO.ClassificacaoId = cbo2.SelectedValue.ToString();

                filmeBLL.CreateFilmeBLL(filmeDTO);
                ClearField();

                MessageBox.Show($"Filme {filmeDTO.TituloFilme.ToUpper()} cadastrado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            ClearField();
        }

        private void frmCadastrarFilme_Load(object sender, EventArgs e)
        {
            LoadCbo1();
            LoadCbo2();
        }

        private void btnAbrirArquivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    imgPath = ofd.FileName;
                    picFilme.Image = Image.FromFile(imgPath);
                }
            }
        }
    }
}
