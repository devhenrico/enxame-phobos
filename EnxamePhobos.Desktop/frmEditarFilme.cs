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
    public partial class frmEditarFilme : Form
    {
        FilmeBLL filmeBLL = new FilmeBLL();
        FilmeDTO filmeDTO = new FilmeDTO();
        string msg = "O campo precisa ser preenchido corretamente!";
        string imgPath = string.Empty;
        public frmEditarFilme()
        {
            InitializeComponent();
        }

        private void frmEditarFilme_Load(object sender, EventArgs e)
        {
            LoadDgv1();
            LoadCbo1();
            LoadCbo2();
            btnEditar.Enabled = btnSalvar.Enabled = false;
            gbo1.Enabled = false;
            dgv1.CellContentClick += dgv1_CellContentClick;
        }

        //carregar dgv1
        public void LoadDgv1()
        {
            dgv1.DataSource = filmeBLL.GetFilmeBLL();
            // Adiciona a coluna de botões "Selecionar"
            if (!dgv1.Columns.Contains("Selecionar"))
            {
                DataGridViewButtonColumn btnSelect = new DataGridViewButtonColumn();
                btnSelect.Name = "Selecionar"; // Defina o nome corretamente
                btnSelect.HeaderText = "Selecionar";
                btnSelect.Text = "Selecionar";
                btnSelect.UseColumnTextForButtonValue = true;
                btnSelect.Width = 100;  // Defina o tamanho conforme necessário
                dgv1.Columns.Add(btnSelect);
            }

            dgv1.Columns["Selecionar"].DisplayIndex = 0;
            dgv1.Columns["DescricaoFilme"].Visible = false;
            dgv1.Columns["UrlFilme"].Visible = false;
            dgv1.Columns["LinkFilme"].Visible = false;

            // Alterando o texto do cabeçalho das colunas
            dgv1.Columns["IdFilme"].HeaderText = "ID";
            dgv1.Columns["TituloFilme"].HeaderText = "Título";
            dgv1.Columns["ProdutoraFilme"].HeaderText = "Produtura";
            dgv1.Columns["AnoFilme"].HeaderText = "Ano";
            dgv1.Columns["DuracaoFilme"].HeaderText = "Duração";
            dgv1.Columns["ClassificacaoId"].HeaderText = "Classificação";
            dgv1.Columns["GeneroId"].HeaderText = "Gênero";


            // Ajusta a largura das colunas de acordo com o grid
            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Formatação das células
            dgv1.DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgv1.DefaultCellStyle.ForeColor = Color.White;                               // Cor do texto
            dgv1.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#141414");      // Cor de fundo das células
            dgv1.DefaultCellStyle.SelectionBackColor = Color.Gray; // Cor de fundo ao selecionar
            dgv1.DefaultCellStyle.SelectionForeColor = Color.White;                     // Cor do texto ao selecionar
            dgv1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Bloqueia o acesso ao gridview - somente leitura
            dgv1.ReadOnly = true;

            // Configuração do cabeçalho
            dgv1.EnableHeadersVisualStyles = false;                                     // Permite personalização do cabeçalho
            dgv1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgv1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#141414"); // Fundo do cabeçalho
            dgv1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;                // Texto branco no cabeçalho
            dgv1.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#141414"); // Seleção do cabeçalho
            dgv1.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            // 🔥 Remove o efeito 3D do cabeçalho
            dgv1.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;

            // Configuração das linhas e bordas
            dgv1.GridColor = Color.Gray;                                               // Cor das linhas da grade
            dgv1.RowHeadersVisible = false;                                            // Oculta o cabeçalho da linha
            dgv1.BorderStyle = BorderStyle.FixedSingle;                                // Mantém a borda externa simples

            // Configura o modo de seleção para a linha inteira
            dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv1.MultiSelect = false;
        }

        private void dgv1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgv1.Columns["Selecionar"].Index)
            {
                // Obtém o ID da série clicada
                int idFilme = Convert.ToInt32(dgv1.Rows[e.RowIndex].Cells["IdFilme"].Value);

                // Busca a série pelo ID
                filmeDTO = filmeBLL.SearchIDBLL(idFilme);

                if (filmeDTO != null)
                {
                    // Preenche os TextBox com as informações da série
                    txtId.Text = filmeDTO.IdFilme.ToString();
                    txtTitulo.Text = filmeDTO.TituloFilme;
                    txtProdutora.Text = filmeDTO.ProdutoraFilme;
                    txtAno.Text = filmeDTO.AnoFilme.ToString();
                    txtDuracao.Text = filmeDTO.DuracaoFilme;
                    txtDescricao.Text = filmeDTO.DescricaoFilme;
                    txtLink.Text = filmeDTO.LinkFilme;
                    cbo1.SelectedValue = int.Parse(filmeDTO.ClassificacaoId);
                    cbo2.SelectedValue = int.Parse(filmeDTO.GeneroId);

                    // Define a imagem no PictureBox
                    string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";
                    string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(filmeDTO.UrlFilme));

                    if (File.Exists(caminhoImagem))
                    {
                        picFilme.Image = Image.FromFile(caminhoImagem);
                    }

                    // Habilita os campos para edição
                    btnEditar.Enabled = true;
                    btnSalvar.Enabled = true;
                    gbo1.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Filme não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //carregar cbo1
        public void LoadCbo1()
        {
            cbo1.Items.Clear();
            cbo1.DisplayMember = "DescricaoClassificacao";
            cbo1.ValueMember = "IdClassificacao";
            cbo1.DataSource = filmeBLL.LoadDDLClassificacaoBLL();
        }

        //carregar cbo2
        public void LoadCbo2()
        {
            cbo2.Items.Clear();
            cbo2.DisplayMember = "DescricaoGenero";
            cbo2.ValueMember = "IdGenero";
            cbo2.DataSource = filmeBLL.LoadDDLGeneroBLL();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            ClearField();
            btnSalvar.Enabled = false;
        }

        private void ClearField()
        {
            txtId.Text = txtTitulo.Text = txtProdutora.Text = txtAno.Text = txtDuracao.Text = txtDescricao.Text = txtLink.Text = string.Empty;
            lblTitulo.Text = lblProdutora.Text = lblAno.Text = lblDuracao.Text = lblSinopse.Text = lblLink.Text = string.Empty;
            txtId.Enabled = btnPesquisar.Enabled = true;
            gbo1.Enabled = false;
            imgPath = string.Empty;
            picFilme.Image = null;
            cbo1.SelectedIndex = -1;
            cbo2.SelectedIndex = -1;
            txtTitulo.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            btnSalvar.Enabled = gbo1.Enabled = true;
            txtTitulo.Focus();
            txtId.Enabled = btnPesquisar.Enabled = btnEditar.Enabled = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidaForm())
            {
                // Se imgPath estiver vazio, não tentamos copiar uma nova imagem, mantemos a existente
                if (string.IsNullOrEmpty(imgPath))
                {
                    // Se não houver uma imagem nova, mantemos a URL da imagem existente
                    imgPath = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", Path.GetFileName(filmeDTO.UrlFilme));
                }
                else
                {
                    // Caso tenha uma nova imagem selecionada, copiamos ela para o servidor
                    string nomeImagem = Guid.NewGuid().ToString() + Path.GetExtension(imgPath);
                    string caminhoServidor = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", nomeImagem);
                    File.Copy(imgPath, caminhoServidor, true);
                    filmeDTO.UrlFilme = $"~/img/{nomeImagem}";
                }

                // Preenche os outros campos do filme
                LoadObject();
                filmeBLL.UpdateFilmeBLL(filmeDTO);
                ClearField();
                txtId.Focus();
                LoadDgv1();
                MessageBox.Show($"Filme {filmeDTO.TituloFilme.ToUpper()} editado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnEditar.Enabled = btnSalvar.Enabled = false;
            }
        }



        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Digite um ID!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtId.Focus();
                return;
            }
            btnEditar.Enabled = true;
            int idFilme = int.Parse(txtId.Text.Trim());
            filmeDTO = filmeBLL.SearchIDBLL(idFilme);

            if (filmeDTO == null)
            {
                MessageBox.Show("Filme não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearField();
                txtId.Focus();
                return;
            }

            LoadField();
        }

        //Preencher dados
        private void LoadField()
        {
            txtId.Text = filmeDTO.IdFilme.ToString();
            txtTitulo.Text = filmeDTO.TituloFilme;
            txtProdutora.Text = filmeDTO.ProdutoraFilme;
            txtAno.Text = filmeDTO.AnoFilme.ToString();
            txtDuracao.Text = filmeDTO.DuracaoFilme;
            txtDescricao.Text = filmeDTO.DescricaoFilme;
            txtLink.Text = filmeDTO.LinkFilme;
            cbo1.SelectedValue = int.Parse(filmeDTO.ClassificacaoId);
            cbo2.SelectedValue = int.Parse(filmeDTO.GeneroId);

            // Define o caminho fixo para a pasta de imagens
            string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            // Concatena o caminho da imagem com o nome do arquivo
            string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(filmeDTO.UrlFilme));

            // Verifica se o arquivo existe
            if (File.Exists(caminhoImagem))
            {
                picFilme.Image = Image.FromFile(caminhoImagem); // Carrega a imagem no PictureBox
            }

            switch (filmeDTO.ClassificacaoId)
            {
                case "1":
                    cbo1.SelectedItem = "L";
                    break;
                case "2":
                    cbo1.SelectedItem = "12";
                    break;
                case "3":
                    cbo1.SelectedItem = "18";
                    break;
                default:
                    cbo1.SelectedIndex = -1;
                    break;
            }
            switch (filmeDTO.GeneroId)
            {
                case "1":
                    cbo2.SelectedItem = "Ação";
                    break;
                case "2":
                    cbo2.SelectedItem = "Comédia";
                    break;
                case "3":
                    cbo2.SelectedItem = "Ficção Científica";
                    break;
                case "4":
                    cbo2.SelectedItem = "Romance";
                    break;
                case "5":
                    cbo2.SelectedItem = "Terror";
                    break;
                default:
                    cbo2.SelectedIndex = -1;
                    break;
            }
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
                lblSinopse.Text = msg;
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
            return true;
        }

        //Carregar dados
        private void LoadObject()
        {
            filmeDTO.IdFilme = int.Parse(txtId.Text);
            filmeDTO.TituloFilme = txtTitulo.Text;
            filmeDTO.ProdutoraFilme = txtProdutora.Text;
            filmeDTO.AnoFilme = int.Parse(txtAno.Text);
            filmeDTO.DuracaoFilme = txtDuracao.Text;
            filmeDTO.DescricaoFilme = txtDescricao.Text;
            filmeDTO.LinkFilme = txtLink.Text;
            filmeDTO.ClassificacaoId = cbo1.SelectedValue.ToString();
            filmeDTO.GeneroId = cbo2.SelectedValue.ToString();
            switch (cbo1.Text)
            {
                case "L":
                    filmeDTO.ClassificacaoId = "1";
                    break;
                case "12":
                    filmeDTO.ClassificacaoId = "2";
                    break;
                case "18":
                    filmeDTO.ClassificacaoId = "3";
                    break;
                default:
                    break;
            }

            switch (cbo2.Text)
            {
                case "Ação":
                    filmeDTO.ClassificacaoId = "1";
                    break;
                case "Comédia":
                    filmeDTO.ClassificacaoId = "2";
                    break;
                case "Ficção Científica":
                    filmeDTO.ClassificacaoId = "3";
                    break;
                case "Romance":
                    filmeDTO.ClassificacaoId = "4";
                    break;
                case "Terror":
                    filmeDTO.ClassificacaoId = "5";
                    break;
                default:
                    break;
            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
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
