<%@ Page Title="" Language="C#" MasterPageFile="~/user/DefaultUser.Master" AutoEventWireup="true" CodeBehind="ProfileUser.aspx.cs" Inherits="EnxamePhobos.UI.user.ProfileUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script>
        function togglePasswordVisibility() {
            var passwordField = document.getElementById('<%= txtSenha.ClientID %>');
            var toggleIcon = document.getElementById('togglePassword');

            if (passwordField.type === "password") {
                passwordField.type = "text";
                toggleIcon.classList.remove('bx-hide');
                toggleIcon.classList.add('bx-show');
            } else {
                passwordField.type = "password";
                toggleIcon.classList.remove('bx-show');
                toggleIcon.classList.add('bx-hide');
            }
        }

        function openFileUpload() {
            document.getElementById('<%= Fup.ClientID %>').click();
        }

        function previewImage(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var img = document.getElementById('<%= imgUsuarioLogado.ClientID %>');
                    img.src = e.target.result;
                    img.style.borderRadius = '50%';
                    img.style.objectFit = 'cover';
                    img.style.width = '200px';
                    img.style.height = '200px';
                }
                reader.readAsDataURL(input.files[0]);
            }
        }

    </script>
    <style>
        .password-container {
            position: relative;
        }

        .toggle-password {
            position: absolute;
            right: 14px;
            top: 27%;
            cursor: pointer;
            font-size: 22px;
            color: #999999;
        }
    </style>
    <div>
        <ul class="menu">
            <li>
                <a href="/index_user.html">
                    <img src="/resource/img/logo.png" alt="logo" style="width: 300px; transform: translateY(-210px);" />
                </a>
            </li>
            <li>
                <a href="/index_user.html">
                    <h4>Página Inicial</h4>
                </a>
            </li>
            <li>
                <a href="/user/ProfileUser.aspx">
                    <h4>Perfil</h4>
                </a>
            </li>
            <li>
                <a href="/user/UserFavorite.aspx">
                    <h4>Meus Favoritos</h4>
                </a>
            </li>
            <li>
                <asp:Button ID="btnSair" runat="server" Text="Sair" OnClick="btnSair_Click" />
            </li>
        </ul>
        <li>
            <h1>Perfil do Usuário</h1>
        </li>
        <div class="infoAll">
            <div class="imageButton">
                <asp:Image ID="imgUsuarioLogado" runat="server" Width="200" Height="200"
                    Style="border: 3px solid #333333; border-radius: 50%; cursor: pointer; transform: translateY(15px);" onclick="openFileUpload()" />
                <asp:FileUpload ID="Fup" runat="server" onchange="previewImage(this)" Style="display: none;" />

                <asp:Button ID="btnExcluirConta" runat="server" Text="Excluir Conta"
                    OnClientClick="return confirm('Tem certeza de que deseja excluir sua conta?');"
                    OnClick="btnExcluirConta_Click" />
            </div>
            <ul class="infoUser">
                <li>
                    <h2>Nome</h2>
                    <asp:TextBox ID="txtNome" MaxLength="150" runat="server" />
                    <asp:Label ID="lblNomeUsuario" runat="server" Text=""></asp:Label>
                </li>
                <li>
                    <h2>Email</h2>
                    <asp:TextBox ID="txtEmail" MaxLength="150" runat="server" />
                    <asp:Label ID="lblEmailUsuario" runat="server" Text=""></asp:Label>
                </li>
                <li>
                    <h2>Senha</h2>
                    <div class="password-container">
                        <asp:TextBox ID="txtSenha" MaxLength="8" runat="server" TextMode="Password" />
                        <i id="togglePassword" class="bx bx-hide toggle-password" onclick="togglePasswordVisibility()"></i>
                    </div>
                    <asp:Label ID="lblSenhaUsuario" runat="server" Text=""></asp:Label>
                </li>
                <li>
                    <h2>Data de Nascimento</h2>
                    <asp:TextBox ID="txtDataNascimento" onkeypress="$(this).mask('00/00/0000')" runat="server" />
                    <asp:Label ID="lblDataNascimento" runat="server" Text=""></asp:Label>
                </li>
                <li>
                    <h2>Número de Celular</h2>
                    <asp:TextBox ID="txtNumero" MaxLength="15" onkeypress="$(this).mask('(00) 00000-0000')" runat="server" />
                    <asp:Label ID="lblNumeroUsuario" runat="server" Text=""></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnSalvar" runat="server" Text="Salvar Alterações" OnClick="btnSalvar_Click" />
                </li>
                <li>
                    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                </li>
            </ul>
        </div>
    </div>
</asp:Content>
