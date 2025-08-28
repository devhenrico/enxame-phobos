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
    public partial class frmCadastrarUser : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        string msg = "O campo precisa ser preenchido corretamente!";
        string imgPath = string.Empty;

        public frmCadastrarUser()
        {
            InitializeComponent();
        }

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
        }
        private void ClearField()
        {
            txtNome.Text = txtEmail.Text = txtSenha.Text = txtNumero.Text = txtDataNascimento.Text = string.Empty;
            lblNome.Text = lblEmail.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;
            picUser.Image = null;
            imgPath = string.Empty;
            cbo1.SelectedIndex = -1;
            txtNome.Focus();
        }

        private void frmCadastrarUser_Load(object sender, EventArgs e)
        {
            LoadCbo1();
        }

        //validapage
        public bool ValidaForm()
        {
            bool valid;

            if (string.IsNullOrEmpty(txtNome.Text))
            {
                lblNome.Text = msg;
                lblEmail.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;
                txtNome.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtEmail.Text))
            {
                lblEmail.Text = msg;
                lblNome.Text = lblSenha.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;
                txtEmail.Focus();
                valid = false;
            }

            else if (string.IsNullOrEmpty(txtSenha.Text))
            {
                lblSenha.Text = msg;
                lblNome.Text = lblEmail.Text = lblNumero.Text = lblDataNascimento.Text = string.Empty;
                txtSenha.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtNumero.Text))
            {
                lblNumero.Text = msg;
                lblNome.Text = lblEmail.Text = lblSenha.Text = lblDataNascimento.Text = string.Empty;
                txtNumero.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                lblDataNascimento.Text = msg;
                lblNome.Text = lblEmail.Text = lblSenha.Text = lblNumero.Text = string.Empty;
                txtNumero.Focus();
                valid = false;
            }
            else if (string.IsNullOrEmpty(imgPath))
            {
                MessageBox.Show("Selecione uma imagem!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                valid = true;
            }

            return valid;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidaForm())
            {
                string nomeImagem = $"perfil-{userDTO.IdUsuario}.png";

                string caminhoServidor = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", nomeImagem);

                Bitmap imagemCircular = RedimensionarImagemCircular(imgPath, 512);
                imagemCircular.Save(caminhoServidor, ImageFormat.Png);

                userDTO.FotoPerfil = $"~/img/{nomeImagem}";

                userDTO.NomeUsuario = txtNome.Text.Trim();
                userDTO.EmailUsuario = txtEmail.Text.Trim();
                userDTO.SenhaUsuario = txtSenha.Text.Trim();
                userDTO.NumeroUsuario = txtNumero.Text.Trim();
                userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text.Trim());
                userDTO.UsuarioTp = cbo1.SelectedValue.ToString();

                userBLL.CreateUserBLL(userDTO);
                ClearField();
                MessageBox.Show($"Usuário {userDTO.NomeUsuario.ToUpper()} cadastrado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
