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
    public partial class frmExcluirSerie : Form
    {
        SerieBLL serieBLL = new SerieBLL();
        SerieDTO serieDTO = new SerieDTO();
        public frmExcluirSerie()
        {
            InitializeComponent();
        }

        private void frmExcluirSerie_Load(object sender, EventArgs e)
        {
            btnExcluir.Enabled = false;
            LoadDgv1();
            gbo1.Enabled = false;
            dgv1.CellContentClick += dgv1_CellContentClick;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Digite um ID!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtId.Focus();
                return;
            }

            int idSerie = int.Parse(txtId.Text.Trim());
            serieDTO = serieBLL.SearchIDBLL(idSerie);
            btnExcluir.Enabled = true;

            if (serieDTO == null)
            {
                MessageBox.Show("Série não encontrada!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearField();
                txtId.Focus();
                return;
            }

            LoadField();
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
                    lblTitulo.Text = serieDTO.TituloSerie;
                    lblProdutora.Text = serieDTO.ProdutoraSerie;
                    lblAno.Text = serieDTO.AnoSerie.ToString();
                    lblDuracao.Text = serieDTO.DuracaoSerie;
                    lblClassificacao.Text = serieDTO.ClassificacaoId;
                    lblGenero.Text = serieDTO.GeneroId;

                    string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";
                    string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(serieDTO.UrlSerie));

                    if (File.Exists(caminhoImagem))
                    {
                        picSerie.Image = Image.FromFile(caminhoImagem);
                    }

                    // Habilita os campos para edição
                    btnCancelar.Enabled = true;
                    btnExcluir.Enabled = true;
                    gbo1.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Série não encontrada!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //carregar dgv1
        public void LoadDgv1()
        {
            dgv1.DataSource = serieBLL.GetSerieBLL();

            if (dgv1.Columns["Selecionar"] == null)
            {
                DataGridViewButtonColumn btnSelect = new DataGridViewButtonColumn();
                btnSelect.HeaderText = "Selecionar";
                btnSelect.Text = "Selecionar";
                btnSelect.UseColumnTextForButtonValue = true;
                btnSelect.Name = "Selecionar";
                dgv1.Columns.Add(btnSelect);
            }

            // Alterando o texto do cabeçalho das colunas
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

        private void ClearField()
        {
            btnExcluir.Enabled = false;
            txtId.Text = string.Empty;
            lblTitulo.Text = "Título";
            lblProdutora.Text = "Produtora";
            lblAno.Text = "Ano";
            lblDuracao.Text = "Duração";
            lblGenero.Text = "Gênero";
            lblClassificacao.Text = "Classificação";
            picSerie.Image = null;
            txtId.Focus();
        }

        //Preencher dados
        private void LoadField()
        {
            txtId.Text = serieDTO.IdSerie.ToString();
            lblTitulo.Text = serieDTO.TituloSerie;
            lblProdutora.Text = serieDTO.ProdutoraSerie;
            lblAno.Text = serieDTO.AnoSerie.ToString(); ;
            lblDuracao.Text = serieDTO.DuracaoSerie;

            string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(serieDTO.UrlSerie));

            // Verifica se o arquivo existe
            if (File.Exists(caminhoImagem))
            {
                picSerie.Image = Image.FromFile(caminhoImagem); // Carrega a imagem no PictureBox
            }

            switch (serieDTO.GeneroId)
            {
                case "1":
                    lblGenero.Text = "Ação";
                    break;
                case "2":
                    lblGenero.Text = "Comédia";
                    break;
                case "3":
                    lblGenero.Text = "Ficção Científica";
                    break;
                case "4":
                    lblGenero.Text = "Romance";
                    break;
                case "5":
                    lblGenero.Text = "Terror";
                    break;
                default:
                    break;
            }

            switch (serieDTO.ClassificacaoId)
            {
                case "1":
                    lblClassificacao.Text = "L";
                    break;
                case "2":
                    lblClassificacao.Text = "12";
                    break;
                case "3":
                    lblClassificacao.Text = "18";
                    break;
                default:
                    break;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ClearField();
            btnExcluir.Enabled = false;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            //pegando o valor excluido no msgbox
            DialogResult msg = MessageBox.Show("Deseja realmente excluir esse série?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (msg == DialogResult.Yes)
            {
                serieDTO.IdSerie = int.Parse(txtId.Text.Trim());
                serieBLL.DeleteSerieBLL(serieDTO.IdSerie);
                ClearField();
                LoadDgv1();
                txtId.Focus();
                MessageBox.Show("Série eliminada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (msg == DialogResult.No)
            {
                ClearField();
                txtId.Focus();
            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }
    }
}
