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

    public partial class mdiUser : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();
        UsuarioDTO userDTO = new UsuarioDTO();
        FilmeBLL filmeBLL = new FilmeBLL();
        SerieBLL serieBLL = new SerieBLL();
        public mdiUser()
        {
            InitializeComponent();
        }

        private void frmPerfil_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;

            picOlho.Image = Image.FromFile(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img\hidden.png");
            picOlho.SizeMode = PictureBoxSizeMode.Zoom;

            string nomeUser = Session.nomeUsuario;
            UsuarioDTO usuario = userBLL.SearchNameBLL(nomeUser);

            lblSession.Text = $"Olá, {Session.nomeUsuario}!";

            if (usuario != null)
            {
                userDTO.IdUsuario = usuario.IdUsuario;
                userDTO.NomeUsuario = usuario.NomeUsuario;
                userDTO.EmailUsuario = usuario.EmailUsuario;
                userDTO.SenhaUsuario = usuario.SenhaUsuario;
                userDTO.NumeroUsuario = usuario.NumeroUsuario;
                userDTO.DataNascimento = usuario.DataNascimento;
                userDTO.UsuarioTp = usuario.UsuarioTp;

                txtNome.Text = usuario.NomeUsuario;
                txtEmail.Text = usuario.EmailUsuario;
                txtSenha.Text = usuario.SenhaUsuario;
                txtNumero.Text = usuario.NumeroUsuario;
                txtDataNascimento.Text = usuario.DataNascimento.ToString("dd/MM/yyyy");
                string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

                string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(usuario.FotoPerfil));

                if (File.Exists(caminhoImagem))
                {
                    picUser.Image = Image.FromFile(caminhoImagem);
                }
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLogin obj = new frmLogin();
            obj.Show();
        }

        private void picUser_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Selecione uma imagem de perfil";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    Image imagemSelecionada = Image.FromFile(filePath);
                    Image imagemRedimensionada = RedimensionarECortarImagem(imagemSelecionada, 512, 512);

                    picUser.Image = imagemRedimensionada;
                }
            }
        }

        private Image RedimensionarECortarImagem(Image imagem, int largura, int altura)
        {
            double ratioX = (double)largura / imagem.Width;
            double ratioY = (double)altura / imagem.Height;
            double ratio = Math.Max(ratioX, ratioY);

            int newWidth = (int)(imagem.Width * ratio);
            int newHeight = (int)(imagem.Height * ratio);

            Bitmap newImage = new Bitmap(newWidth, newHeight);

            using (Graphics graphics = Graphics.FromImage(newImage))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(imagem, 0, 0, newWidth, newHeight);
            }

            int x = (newWidth - largura) / 2;
            int y = (newHeight - altura) / 2;

            Bitmap imagemCortada = new Bitmap(largura, altura);

            using (Graphics g = Graphics.FromImage(imagemCortada))
            {
                g.Clear(Color.Transparent);
                using (TextureBrush brush = new TextureBrush(newImage))
                {
                    brush.TranslateTransform(-x, -y);
                    g.FillEllipse(brush, 0, 0, largura, altura);
                }
            }

            return imagemCortada;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            userDTO.NomeUsuario = txtNome.Text;
            userDTO.EmailUsuario = txtEmail.Text;
            userDTO.SenhaUsuario = txtSenha.Text;
            userDTO.NumeroUsuario = txtNumero.Text;
            userDTO.DataNascimento = DateTime.Parse(txtDataNascimento.Text);

            if (picUser.Image != null)
            {
                string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";

                string nomeArquivo = $"perfil-{userDTO.IdUsuario}.png";
                string caminhoImagem = Path.Combine(pastaImagens, nomeArquivo);

                Image imagemRedimensionada = RedimensionarECortarImagem(picUser.Image, 512, 512);

                imagemRedimensionada.Save(caminhoImagem, System.Drawing.Imaging.ImageFormat.Png);

                userDTO.FotoPerfil = nomeArquivo;
            }

            userBLL.UpdateUserBLL(userDTO);

            MessageBox.Show("Alterações salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Session.nomeUsuario = userDTO.NomeUsuario;

            txtNome.Text = userDTO.NomeUsuario;
            txtEmail.Text = userDTO.EmailUsuario;
            txtSenha.Text = userDTO.SenhaUsuario;
            txtNumero.Text = userDTO.NumeroUsuario;
            txtDataNascimento.Text = userDTO.DataNascimento.ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(userDTO.FotoPerfil))
            {
                string caminhoImagem = Path.Combine(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img", userDTO.FotoPerfil);
                if (File.Exists(caminhoImagem))
                {
                    picUser.Image = Image.FromFile(caminhoImagem);
                }
            }
        }

        private void btnFavorito_Click(object sender, EventArgs e)
        {
            frmFavoritos obj = new frmFavoritos(userDTO.IdUsuario);
            obj.Show();
        }

        private void btnFilme_Click(object sender, EventArgs e)
        {
            frmFilmes obj = new frmFilmes(userDTO);
            obj.Show();
        }

        private void btnSerie_Click(object sender, EventArgs e)
        {
            frmSeries obj = new frmSeries(userDTO);
            obj.Show();
        }

        private void picOlho_Click(object sender, EventArgs e)
        {
            // Alterna entre mostrar e ocultar a senha
            txtSenha.UseSystemPasswordChar = !txtSenha.UseSystemPasswordChar;

            // Atualiza a imagem do olho conforme o estado
            if (txtSenha.UseSystemPasswordChar)
            {
                picOlho.Image = Image.FromFile(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img\hidden.png");
            }
            else
            {
                picOlho.Image = Image.FromFile(@"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img\eye.png");
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int userId = userDTO.IdUsuario;

            List<FavoritoFilmeDTO> filmesFavoritos = filmeBLL.ListarFavoritosPorUsuarioBLL(userId);
            foreach (var favorito in filmesFavoritos)
            {
                filmeBLL.RemoverFavoritoBLL(userId, favorito.FilmeId);
            }

            List<FavoritoSerieDTO> seriesFavoritas = serieBLL.ListarFavoritosPorUsuarioBLL(userId);
            foreach (var favorito in seriesFavoritas)
            {
                serieBLL.RemoverFavoritoBLL(userId, favorito.SerieId);
            }

            userBLL.DeleteUserBLL(userId);

            Session.nomeUsuario = null; 

            MessageBox.Show("Conta excluída com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close(); // Fecha o formulário atual
            frmLogin obj = new frmLogin();
            obj.Show();
        }
    }
}
