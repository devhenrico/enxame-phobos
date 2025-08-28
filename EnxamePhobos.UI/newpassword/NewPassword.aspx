<%@ Page Title="" Language="C#" MasterPageFile="~/newpassword/DefaultNewPassword.Master" AutoEventWireup="true" CodeBehind="NewPassword.aspx.cs" Inherits="EnxamePhobos.UI.newpassword.NewPassword" %>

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
        function togglePasswordVisibility(fieldId, iconId) {
            var passwordField = document.getElementById(fieldId);
            var toggleIcon = document.getElementById(iconId);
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
    <%--formulario--%>
    <ul>
        <li>
            <img src="../resource/img/logo.png" alt="logo" />
            <h1>Redefinir Senha</h1>
        </li>
        <li class="input-container">
            <i class='bx bxs-user'></i>
            <asp:TextBox ID="txtNome" runat="server" Placeholder="Nome:" MaxLength="150"></asp:TextBox>
        </li>
        <li class="input-container">
            <i class='bx bxs-envelope'></i>
            <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email:" MaxLength="150"></asp:TextBox>
        </li>
        <li class="input-container">
            <i class='bx bxs-lock-alt'></i>
            <asp:TextBox ID="txtSenhaNova" runat="server" Placeholder="8 caracteres" MaxLength="8" TextMode="Password"></asp:TextBox>
            <i id="togglePassword" class="bx bx-hide toggle-password" onclick="togglePasswordVisibility('<%= txtSenhaNova.ClientID %>', 'togglePassword')"></i>
        </li>
        <li class="input-container">
            <i class='bx bxs-lock-alt'></i>
            <asp:TextBox ID="txtConfirmaSenha" runat="server" Placeholder="Confirmar Senha:" MaxLength="8" TextMode="Password"></asp:TextBox>
            <i id="toggleConfirmPassword" class="bx bx-hide toggle-password" onclick="togglePasswordVisibility('<%= txtConfirmaSenha.ClientID %>', 'toggleConfirmPassword')"></i>
        </li>
        <li>
            <br />
            <asp:Button ID="btnAtualizar" runat="server" Text="Atualizar Senha" OnClick="btnAtualizar_Click" />
        </li>
        <li>
            <asp:Button ID="btnVoltar" runat="server" Text="Voltar" OnClick="btnVoltar_Click" />
        </li>
        <li>
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </li>
    </ul>
</asp:Content>
