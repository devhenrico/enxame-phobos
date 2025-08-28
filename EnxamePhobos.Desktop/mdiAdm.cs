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
    public partial class mdiAdm : Form
    {
        UsuarioBLL userBLL = new UsuarioBLL();

        public mdiAdm()
        {
            InitializeComponent();
        }


        private void mdiAdm_Load(object sender, EventArgs e)
        {
            lblSession.Text = $"Olá, {Session.nomeUsuario}! Sua sessão foi iniciada às {DateTime.Now:t}";

            string nomeUser = Session.nomeUsuario;
            UsuarioDTO usuario = userBLL.SearchNameBLL(nomeUser);

            if (usuario != null)
            {
                string pastaImagens = @"C:\Users\henrico.ssantos\source\repos\EnxamePhobos\EnxamePhobos.UI\img";
                string caminhoImagem = Path.Combine(pastaImagens, Path.GetFileName(usuario.FotoPerfil));

                if (File.Exists(caminhoImagem))
                {
                    picUser.Image = Image.FromFile(caminhoImagem);
                }
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            frmGerenciarUser obj = new frmGerenciarUser();
            obj.ShowDialog();
        }

        private void btnFilme_Click(object sender, EventArgs e)
        {
            frmGerenciarFilme obj = new frmGerenciarFilme();
            obj.ShowDialog();
        }

        private void btnSerie_Click(object sender, EventArgs e)
        {
            frmGerenciarSerie obj = new frmGerenciarSerie();
            obj.ShowDialog();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLogin obj = new frmLogin();
            obj.Show();
        }
    }
}
