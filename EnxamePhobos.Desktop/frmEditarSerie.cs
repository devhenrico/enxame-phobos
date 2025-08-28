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
    public partial class frmEditarSerie : Form
    {
        SerieBLL serieBLL = new SerieBLL();
        SerieDTO serieDTO = new SerieDTO();
        string msg = "O campo precisa ser preenchido corretamente!";
        string imgPath = string.Empty;
        public frmEditarSerie()
        {
            InitializeComponent();
        }

        private void frmEditarSerie_Load(object sender, EventArgs e)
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
            dgv1.DataSource = serieBLL.GetSerieBLL();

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
            dgv1.Columns["DescricaoSerie"].Visible = false;
            dgv1.Columns["UrlSerie"].Visible = false;
            dgv1.Columns["LinkSerie"].Visible = false;

            // Alterando o texto do cabeçalho das colunas
            dgv1.Columns["IdSerie"].HeaderText = "ID";
            dgv1.Columns["TituloSerie"].HeaderText = "Título";
            dgv1.Columns["ProdutoraSerie"].HeaderText = "Produtura";
            dgv1.Columns["AnoSerie"].HeaderText = "Ano";
            dgv1.Columns["DuracaoSerie"].HeaderText = "Duração";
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
                int idSerie = Convert.ToInt32(dgv1.Rows[e.RowIndex].Cells["IdSerie"].Value);

                // Busca a série pelo ID
                serieDTO = serieBLL.SearchIDBLL(idSerie);

                if (serieDTO != null)
                {
                    // Preenche os TextBox com as informações da série
                    txtId.Text = serieDTO.IdSerie.ToString();
                    txtTitulo.Text = serieDTO.TituloSerie;
                    txtProdutora.Text = serieDTO.ProdutoraSerie;
                    txtAno.Text = serieDTO.AnoSerie.ToString();
                    txtDuracao.Text = serieDTO.DuracaoSerie;
                    txtDescricao.Text = serieDTO.DescricaoSerie;
                    txtLink.Text = serieDTO.LinkSerie;
                    cbo1.SelectedValue = int.Parse(serieDTO.ClassificacaoId);
                    cbo2.SelectedValue = int.Parse(serieDTO.GeneroId);

                    // Define a imagem no PictureBox
                    string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";
                    string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(serieDTO.UrlSerie));

                    if (File.Exists(caminhoImagem))
                    {
                        picSerie.Image = Image.FromFile(caminhoImagem);
                    }

                    // Habilita os campos para edição
                    btnEditar.Enabled = true;
                    btnSalvar.Enabled = true;
                    gbo1.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Série não encontrada!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //carregar cbo1
        public void LoadCbo1()
        {
            cbo1.Items.Clear();
            cbo1.DisplayMember = "DescricaoClassificacao";
            cbo1.ValueMember = "IdClassificacao";
            cbo1.DataSource = serieBLL.LoadDDLClassificacaoBLL();
        }

        //carregar cbo2
        public void LoadCbo2()
        {
            cbo2.Items.Clear();
            cbo2.DisplayMember = "DescricaoGenero";
            cbo2.ValueMember = "IdGenero";
            cbo2.DataSource = serieBLL.LoadDDLGeneroBLL();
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
            picSerie.Image = null;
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
                if (string.IsNullOrEmpty(imgPath))
                {
                    // Se não houver uma imagem nova, mantemos a URL da imagem existente
                    imgPath = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", Path.GetFileName(serieDTO.UrlSerie));
                }
                else
                {
                    string nomeImagem = Guid.NewGuid().ToString() + Path.GetExtension(imgPath);
                    string caminhoServidor = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", nomeImagem);
                    File.Copy(imgPath, caminhoServidor, true);
                    serieDTO.UrlSerie = $"~/img/{nomeImagem}";
                }

                // Preenchendo os outros campos do serie
                LoadObject();
                serieBLL.UpdateSerieBLL(serieDTO);
                ClearField();
                txtId.Focus();
                LoadDgv1();
                MessageBox.Show($"Série {serieDTO.TituloSerie.ToUpper()} editada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            int idSerie = int.Parse(txtId.Text.Trim());
            serieDTO = serieBLL.SearchIDBLL(idSerie);

            if (serieDTO == null)
            {
                MessageBox.Show("Série não encontrada!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearField();
                txtId.Focus();
                return;
            }

            LoadField();
        }

        //Preencher dados
        private void LoadField()
        {
            txtId.Text = serieDTO.IdSerie.ToString();
            txtTitulo.Text = serieDTO.TituloSerie;
            txtProdutora.Text = serieDTO.ProdutoraSerie;
            txtAno.Text = serieDTO.AnoSerie.ToString();
            txtDuracao.Text = serieDTO.DuracaoSerie;
            txtDescricao.Text = serieDTO.DescricaoSerie;
            txtLink.Text = serieDTO.LinkSerie;
            cbo1.SelectedValue = int.Parse(serieDTO.ClassificacaoId);
            cbo2.SelectedValue = int.Parse(serieDTO.GeneroId);

            // Define o caminho fixo para a pasta de imagens
            string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            // Concatena o caminho da imagem com o nome do arquivo
            string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(serieDTO.UrlSerie));

            // Verifica se o arquivo existe
            if (File.Exists(caminhoImagem))
            {
                picSerie.Image = Image.FromFile(caminhoImagem); // Carrega a imagem no PictureBox
            }

            switch (serieDTO.ClassificacaoId)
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
            switch (serieDTO.GeneroId)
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
            serieDTO.IdSerie = int.Parse(txtId.Text);
            serieDTO.TituloSerie = txtTitulo.Text;
            serieDTO.ProdutoraSerie = txtProdutora.Text;
            serieDTO.AnoSerie = int.Parse(txtAno.Text);
            serieDTO.DuracaoSerie = txtDuracao.Text;
            serieDTO.DescricaoSerie = txtDescricao.Text;
            serieDTO.LinkSerie = txtLink.Text;
            serieDTO.ClassificacaoId = cbo1.SelectedValue.ToString();
            serieDTO.GeneroId = cbo2.SelectedValue.ToString();
            switch (cbo1.Text)
            {
                case "L":
                    serieDTO.ClassificacaoId = "1";
                    break;
                case "12":
                    serieDTO.ClassificacaoId = "2";
                    break;
                case "18":
                    serieDTO.ClassificacaoId = "3";
                    break;
                default:
                    break;
            }

            switch (cbo2.Text)
            {
                case "Ação":
                    serieDTO.ClassificacaoId = "1";
                    break;
                case "Comédia":
                    serieDTO.ClassificacaoId = "2";
                    break;
                case "Ficção Científica":
                    serieDTO.ClassificacaoId = "3";
                    break;
                case "Romance":
                    serieDTO.ClassificacaoId = "4";
                    break;
                case "Terror":
                    serieDTO.ClassificacaoId = "5";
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
                    picSerie.Image = Image.FromFile(imgPath);
                }
            }
        }
    }
}
