using EnxamePhobos.BLL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnxamePhobos.Desktop
{
    public partial class frmEditarUser : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        string msg = "O campo precisa ser preenchido corretamente!";
        string imgPath = string.Empty;
        public frmEditarUser()
        {
            InitializeComponent();
        }

        private void frmEditarUser_Load(object sender, EventArgs e)
        {
            LoadDgv1();
            LoadCbo1();
            btnEditar.Enabled = btnSalvar.Enabled = false;
            gbo1.Enabled = false;
        }

        //carregar dgv1
        public void LoadDgv1()
        {
            dgv1.DataSource = userBLL.GetUserBLL();
            dgv1.Columns["SenhaUsuario"].Visible = false;
            dgv1.Columns["FotoPerfil"].Visible = false;

            if (dgv1.Columns["Selecionar"] == null)
            {
                DataGridViewButtonColumn btnSelect = new DataGridViewButtonColumn();
                btnSelect.HeaderText = "Selecionar";
                btnSelect.Text = "Selecionar";
                btnSelect.UseColumnTextForButtonValue = true;
                btnSelect.Name = "Selecionar";
                dgv1.Columns.Add(btnSelect);
            }

            dgv1.Columns["Selecionar"].DisplayIndex = 0;
            dgv1.Columns["IdUsuario"].HeaderText = "ID";
            dgv1.Columns["NomeUsuario"].HeaderText = "Nome";
            dgv1.Columns["EmailUsuario"].HeaderText = "Email";
            dgv1.Columns["NumeroUsuario"].HeaderText = "Número de Celular";
            dgv1.Columns["DataNascimento"].HeaderText = "Data de Nascimento";
            dgv1.Columns["UsuarioTp"].HeaderText = "Permissão";

            dgv1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv1.DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgv1.DefaultCellStyle.ForeColor = Color.White;
            dgv1.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#141414");
            dgv1.DefaultCellStyle.SelectionBackColor = Color.Gray;
            dgv1.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv1.ReadOnly = true;

            dgv1.EnableHeadersVisualStyles = false;
            dgv1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgv1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv1.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#141414");
            dgv1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv1.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#141414");
            dgv1.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            dgv1.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;

            dgv1.GridColor = Color.Gray;
            dgv1.RowHeadersVisible = false;
            dgv1.BorderStyle = BorderStyle.FixedSingle;
            dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv1.MultiSelect = false;

            dgv1.CellClick += dgv1_CellClick;
        }

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv1.Columns[e.ColumnIndex].Name == "Selecionar")
            {
                DataGridViewRow row = dgv1.Rows[e.RowIndex];

                txtId.Text = row.Cells["IdUsuario"].Value.ToString();
                txtNome.Text = row.Cells["NomeUsuario"].Value.ToString();
                txtEmail.Text = row.Cells["EmailUsuario"].Value.ToString();
                txtSenha.Text = row.Cells["SenhaUsuario"].Value.ToString();
                txtNumero.Text = row.Cells["NumeroUsuario"].Value.ToString();
                txtDataNascimento.Text = row.Cells["DataNascimento"].Value.ToString();
                string caminhoImagem = row.Cells["FotoPerfil"].Value.ToString();

                if (!string.IsNullOrEmpty(caminhoImagem))
                {
                    string caminhoCompleto = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", Path.GetFileName(caminhoImagem));

                    if (File.Exists(caminhoCompleto))
                    {
                        picUser.Image = Image.FromFile(caminhoCompleto);
                    }
                }
                cbo1.Text = row.Cells["UsuarioTp"].Value.ToString() == "1" ? "Administrador" : "Usuário";

                btnEditar.Enabled = true;
                gbo1.Enabled = true;
            }
        }

        //carregar cbo1
        public void LoadCbo1()
        {
            cbo1.Items.Clear();
            cbo1.DisplayMember = "DescricaoTipoUsuario";
            cbo1.ValueMember = "IdTipoUsuario";
            cbo1.DataSource = userBLL.GetTypeUserBLL();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            ClearField();
            btnSalvar.Enabled = false;
        }
        private void ClearField()
        {
            txtId.Text = txtNome.Text = txtEmail.Text = txtSenha.Text = txtNumero.Text = txtDataNascimento.Text = string.Empty;
            lblNome.Text = lblEmail.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;
            txtId.Enabled = btnPesquisar.Enabled = true;
            gbo1.Enabled = false;
            imgPath = string.Empty;
            picUser.Image = null;
            cbo1.SelectedIndex = -1;
            txtNome.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            btnSalvar.Enabled = gbo1.Enabled = true;
            txtNome.Focus();
            txtId.Enabled = btnPesquisar.Enabled = btnEditar.Enabled = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidaForm())
            {
                if (string.IsNullOrEmpty(imgPath))
                {
                    imgPath = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", Path.GetFileName(userDTO.FotoPerfil));
                }
                else
                {
                    string nomeImagem = $"perfil-{userDTO.IdUsuario}.png";
                    string caminhoServidor = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", nomeImagem);
                    Bitmap imagemCircular = RedimensionarImagemCircular(imgPath, 512);
                    imagemCircular.Save(caminhoServidor, ImageFormat.Png);
                    userDTO.FotoPerfil = $"~/img/{nomeImagem}";
                }

                LoadObject();
                userBLL.UpdateUserBLL(userDTO);
                ClearField();
                txtId.Focus();
                LoadDgv1();
                MessageBox.Show($"Usuário {userDTO.NomeUsuario.ToUpper()} editado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnEditar.Enabled = btnSalvar.Enabled = false;
            }
        }

        private Bitmap RedimensionarImagemCircular(string caminhoImagem, int tamanho)
        {
            using (var originalImage = Image.FromFile(caminhoImagem))
            {
                Bitmap circularImage = new Bitmap(tamanho, tamanho);

                using (Graphics g = Graphics.FromImage(circularImage))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);

                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(0, 0, tamanho, tamanho);
                        g.SetClip(path);
                    }

                    float scale = Math.Max((float)tamanho / originalImage.Width, (float)tamanho / originalImage.Height);
                    int newWidth = (int)(originalImage.Width * scale);
                    int newHeight = (int)(originalImage.Height * scale);
                    int posX = (tamanho - newWidth) / 2;
                    int posY = (tamanho - newHeight) / 2;

                    g.DrawImage(originalImage, posX, posY, newWidth, newHeight);
                }
                return circularImage;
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
            int idUser = int.Parse(txtId.Text.Trim());
            userDTO = userBLL.SearchIDBLL(idUser);

            if (userDTO == null)
            {
                MessageBox.Show("Usuário não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearField();
                txtId.Focus();
                return;
            }

            LoadField();
        }

        //Preencher dados
        private void LoadField()
        {
            txtId.Text = userDTO.IdUsuario.ToString();
            txtNome.Text = userDTO.NomeUsuario;
            txtSenha.Text = userDTO.SenhaUsuario;
            txtEmail.Text = userDTO.EmailUsuario;
            txtNumero.Text = userDTO.NumeroUsuario;
            txtDataNascimento.Text = userDTO.DataNascimento.ToString("dd/MM/yyyy");

            string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

            string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(userDTO.FotoPerfil));

            if (File.Exists(caminhoImagem))
            {
                picUser.Image = Image.FromFile(caminhoImagem);
            }
            if (userDTO.UsuarioTp == "1")
            {
                cbo1.Text = "Administrador";
            }
            else
            {
                cbo1.Text = "Usuário";
            }
        }

        //validaPage
        public bool ValidaForm()
        {
            bool valid;

            if (string.IsNullOrEmpty(txtNome.Text))
            {
                lblNome.ForeColor = Color.Red;
                lblNome.Text = msg;

                lblEmail.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;

                txtNome.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtEmail.Text))
            {
                lblEmail.ForeColor = Color.Red;
                lblEmail.Text = msg;

                lblNome.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;

                txtEmail.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtSenha.Text))
            {
                lblSenha.ForeColor = Color.Red;
                lblSenha.Text = msg;

                lblNome.Text = lblEmail.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;

                txtSenha.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtNumero.Text))
            {
                lblNumero.ForeColor = Color.Red;
                lblNumero.Text = msg;

                lblNome.Text = lblEmail.Text = lblSenha.Text = lblDataNascimento.Text = string.Empty;

                txtNumero.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                lblDataNascimento.ForeColor = Color.Red;
                lblDataNascimento.Text = msg;

                lblNome.Text = lblEmail.Text = lblSenha.Text = lblNumero.Text = string.Empty;

                txtSenha.Focus();
                valid = false;
            }
            else
            {
                valid = true;
            }

            return valid;
        }

        //Carregar dados
        private void LoadObject()
        {
            userDTO.IdUsuario = int.Parse(txtId.Text);
            userDTO.NomeUsuario = txtNome.Text;
            userDTO.EmailUsuario = txtEmail.Text;
            userDTO.SenhaUsuario = txtSenha.Text;
            userDTO.NumeroUsuario = txtNumero.Text;
            userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text);
            userDTO.UsuarioTp = cbo1.SelectedValue.ToString();
            if (cbo1.Text == "Administrador")
            {
                userDTO.UsuarioTp = "1";
            }
            else
            {
                userDTO.UsuarioTp = "2";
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

                    Bitmap imagemCircular = RedimensionarImagemCircular(imgPath, 512);

                    picUser.Image = imagemCircular;
                }
            }
        }
    }
}
