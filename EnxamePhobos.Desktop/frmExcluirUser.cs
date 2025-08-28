using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmExcluirUser : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        public frmExcluirUser()
        {
            InitializeComponent();
        }

        private void frmExcluirUser_Load(object sender, EventArgs e)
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
                MessageBox.Show("Digite um Id!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtId.Focus();
                return;
            }

            int idUser = int.Parse(txtId.Text.Trim());
            userDTO = userBLL.SearchIDBLL(idUser);
            btnExcluir.Enabled = true;

            if (userDTO == null)
            {
                MessageBox.Show("Usuário não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearField();
                txtId.Focus();
                return;
            }

            LoadField();
        }

        //carregar dgv1
        public void LoadDgv1()
        {
            dgv1.DataSource = userBLL.GetUserBLL();
            dgv1.Columns["SenhaUsuario"].Visible = false;
            dgv1.Columns["FotoPerfil"].Visible = false;

            if (dgv1.Columns["Selecionar"] == null)
            {
                DataGridViewButtonColumn btnSelecionar = new DataGridViewButtonColumn();
                btnSelecionar.Name = "Selecionar";
                btnSelecionar.HeaderText = "Selecionar";
                btnSelecionar.Text = "Selecionar";
                btnSelecionar.UseColumnTextForButtonValue = true;
                dgv1.Columns.Add(btnSelecionar);
            }

            // Alterando o texto do cabeçalho das colunas
            dgv1.Columns["Selecionar"].DisplayIndex = 0;
            dgv1.Columns["IdUsuario"].HeaderText = "ID";
            dgv1.Columns["NomeUsuario"].HeaderText = "Nome";
            dgv1.Columns["EmailUsuario"].HeaderText = "Email";
            dgv1.Columns["NumeroUsuario"].HeaderText = "Número de Celular";
            dgv1.Columns["DataNascimento"].HeaderText = "Data de Nascimento";
            dgv1.Columns["UsuarioTp"].HeaderText = "Permissão";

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
            // Verifica se a célula clicada está na coluna do botão "Selecionar"
            if (e.ColumnIndex == dgv1.Columns["Selecionar"].Index)
            {
                // Obtém o ID do usuário da linha selecionada
                int idUser = (int)dgv1.Rows[e.RowIndex].Cells["IdUsuario"].Value;

                // Preenche os campos com os dados do usuário selecionado
                userDTO = userBLL.SearchIDBLL(idUser);
                if (userDTO != null)
                {
                    txtId.Text = userDTO.IdUsuario.ToString();
                    lblNome.Text = userDTO.NomeUsuario;
                    lblEmail.Text = userDTO.EmailUsuario;
                    lblSenha.Text = userDTO.SenhaUsuario;
                    lblNumero.Text = userDTO.NumeroUsuario;
                    lblDataNascimento.Text = userDTO.DataNascimento.ToString("dd/MM/yyyy");
                    lblTipoUsuario.Text = userDTO.UsuarioTp == "1" ? "Administrador" : "Usuário";
                }
            }
        }

        private void ClearField()
        {
            btnExcluir.Enabled = false;
            txtId.Text = string.Empty;
            lblNome.Text = "Nome";
            lblEmail.Text = "Email";
            lblSenha.Text = "Senha";
            lblNumero.Text = "Número de Celular";
            lblDataNascimento.Text = "Data de Nascimento";
            lblTipoUsuario.Text = "Tipo Usuário";
            txtId.Focus();
        }

        //Preencher dados
        private void LoadField()
        {
            txtId.Text = userDTO.IdUsuario.ToString();
            lblNome.Text = userDTO.NomeUsuario;
            lblEmail.Text = userDTO.EmailUsuario;
            lblSenha.Text = userDTO.SenhaUsuario;
            lblNumero.Text = userDTO.NumeroUsuario;
            lblDataNascimento.Text = userDTO.DataNascimento.ToString("dd/MM/yyyy");
            if (userDTO.UsuarioTp == "1")
            {
                lblTipoUsuario.Text = "Administrador";
            }
            else
            {
                lblTipoUsuario.Text = "Usuário";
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
            DialogResult msg = MessageBox.Show("Deseja realmente excluir esse usuário?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (msg == DialogResult.Yes)
            {
                userDTO.IdUsuario = int.Parse(txtId.Text.Trim());
                userBLL.DeleteUserBLL(userDTO.IdUsuario);
                ClearField();
                LoadDgv1();
                txtId.Focus();
                MessageBox.Show("Usuário eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
