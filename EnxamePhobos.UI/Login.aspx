<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EnxamePhobos.UI.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="./css/style.css" rel="stylesheet" />
    <link rel="shortcut icon" href="/resource/img/logo-pequeno.png" type="image/x-icon" />
    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet' />
    <title>Entrar | StreamPlay</title>
    <style>
        .password-container {
            position: relative;
        }

        .toggle-password {
            position: absolute;
            right: 14px;
            top: 50%;
            transform: translateY(-19px);
            cursor: pointer;
            font-size: 22px;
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
</head>
<body>
    <form id="form1" runat="server" defaultbutton="btnEntrar">
        <ul class="Login">
            <li>
                <img src="resource/img/logo.png" alt="logo" />
                <h1>Entrar na sua Conta</h1>
            </li>
            <li class="input-container">
                <asp:TextBox ID="txtEmail" runat="server" Placeholder=" " MaxLength="150"></asp:TextBox>
                <label for="txtEmail">
                    <i class='bx bxs-envelope'></i>Email
                </label>
            </li>

            <li class="input-container">
                <asp:TextBox ID="txtSenha" runat="server" Placeholder=" " MaxLength="8" TextMode="Password"></asp:TextBox>
                <label for="txtSenha">
                    <i class='bx bxs-lock-alt'></i>Senha
                </label>
                <i id="togglePassword" class="bx bx-hide toggle-password" onclick="togglePasswordVisibility()"></i>
            </li>

            <li>
                <asp:Button ID="btnNewPassword" runat="server" Text="Esqueceu a senha?" OnClick="btnNewPassword_Click" />
            </li>
            <li>
                <asp:Button ID="btnEntrar" runat="server" Text="Entrar" OnClick="btnEntrar_Click" />
            </li>
            <li>
                <span class="create-account-text">Ainda não tem conta? </span>
                <asp:Button ID="btnCadastrar" runat="server" Text="Cadastre-se" OnClick="btnCadastrar_Click" />
            </li>
            <li>
                <asp:Label ID="lblResult" runat="server"></asp:Label>
            </li>
        </ul>
    </form>
</body>
</html>
