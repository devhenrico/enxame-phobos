<%@ Page Title="" Language="C#" MasterPageFile="~/newuser/DefaultNewUser.Master" AutoEventWireup="true" CodeBehind="NewUser.aspx.cs" Inherits="EnxamePhobos.UI.newuser.NewUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .input-container {
            position: relative;
            display: flex;
            align-items: center;
        }

            .input-container i {
                top: 14px;
                position: absolute;
                left: 15px;
                font-size: 22px;
                color: #999999;
            }

        .toggle-password {
            position: absolute;
            transform: translate(332px, -1px);
            cursor: pointer;
            font-size: 25px;
            color: #999999;
        }
    </style>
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
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%-- Formulário --%>
    <asp:MultiView ID="MultiViewCadastro" runat="server" ActiveViewIndex="0">
        <asp:View ID="ViewNome" runat="server">
            <ul>
                <li>
                    <img src="../resource/img/logo.png" alt="logo" />
                    <h1>Digite seu Nome</h1>
                </li>
                <li class="input-container">
                    <i class='bx bxs-user'></i>
                    <asp:TextBox ID="txtNome" MaxLength="150" placeholder="Nome:" runat="server"></asp:TextBox>
                    <asp:Label ID="lblNome" runat="server"></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnProximaNome" runat="server" Text="Próximo" OnClick="btnProximaNome_Click" />
                </li>
                <li>
                    <asp:Button ID="btnVoltarNome" runat="server" Text="Voltar" OnClick="btnVoltarNome_Click" />
                </li>
            </ul>
        </asp:View>

        <asp:View ID="ViewEmail" runat="server">
            <ul>
                <li>
                    <img src="../resource/img/logo.png" alt="logo" />
                    <h1>Digite seu Email</h1>
                </li>
                <li class="input-container">
                    <i class='bx bxs-envelope'></i>
                    <asp:TextBox ID="txtEmail" MaxLength="150" placeholder="Email:" runat="server"></asp:TextBox>
                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnProximaEmail" runat="server" Text="Próximo" OnClick="btnProximaEmail_Click" />
                </li>
                <li>
                    <asp:Button ID="btnVoltarEmail" runat="server" Text="Voltar" OnClick="btnVoltarEmail_Click" />
                </li>
            </ul>
        </asp:View>

        <asp:View ID="ViewCelular" runat="server">
            <ul>
                <li>
                    <img src="../resource/img/logo.png" alt="logo" />
                    <h1>Digite seu Número de Celular</h1>
                </li>
                <li class="input-container">
                    <i class='bx bxs-mobile'></i>
                    <asp:TextBox ID="txtCelular" MaxLength="15" placeholder="(XX) XXXXX-XXXX" onkeypress="$(this).mask('(00) 00000-0000')" runat="server"></asp:TextBox>
                    <asp:Label ID="lblCelular" runat="server"></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnProximaCelular" runat="server" Text="Próximo" OnClick="btnProximaCelular_Click" />
                </li>
                <li>
                    <asp:Button ID="btnVoltarCelular" runat="server" Text="Voltar" OnClick="btnVoltarCelular_Click" />
                </li>
            </ul>
        </asp:View>

        <asp:View ID="ViewDataNascimento" runat="server">
            <ul>
                <li>
                    <img src="../resource/img/logo.png" alt="logo" />
                    <h1>Digite sua Data de Nascimento</h1>
                </li>
                <li class="input-container">
                    <i class='bx bxs-calendar'></i>
                    <asp:TextBox ID="txtDataNascimento" placeholder="DD/MM/AAAA" onkeypress="$(this).mask('00/00/0000')" runat="server"></asp:TextBox>
                    <asp:Label ID="lblDataNascimento" runat="server"></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnProximaDataNascimento" runat="server" Text="Próximo" OnClick="btnProximaDataNascimento_Click" />
                </li>
                <li>
                    <asp:Button ID="btnVoltarDataNascimento" runat="server" Text="Voltar" OnClick="btnVoltarDataNascimento_Click" />
                </li>
            </ul>
        </asp:View>

        <asp:View ID="ViewSenha" runat="server">
            <ul>
                <li>
                    <img src="../resource/img/logo.png" alt="logo" />
                    <h1>Digite sua Senha</h1>
                </li>
                <li class="input-container">
                    <i class='bx bxs-lock-alt'></i>
                    <asp:TextBox ID="txtSenha" MaxLength="8" placeholder="8 caracteres" runat="server" TextMode="Password"></asp:TextBox>
                    <i id="togglePassword" class="bx bx-hide toggle-password" onclick="togglePasswordVisibility()"></i>
                    <asp:Label ID="lblSenha" runat="server"></asp:Label>
                </li>
                <li>
                    <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar Cadastro" OnClick="btnFinalizar_Click" />
                </li>
                <li>
                    <asp:Button ID="btnVoltarCadastro" runat="server" Text="Voltar" OnClick="btnVoltarCadastro_Click" />
                </li>
            </ul>
        </asp:View>
    </asp:MultiView>
</asp:Content>
