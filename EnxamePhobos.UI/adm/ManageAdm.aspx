<%@ Page Title="" Language="C#" MasterPageFile="~/adm/DefaultAdm.Master" AutoEventWireup="true" CodeBehind="ManageAdm.aspx.cs" Inherits="EnxamePhobos.UI.adm.ManageAdm" %>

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
    </style>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            var select = document.getElementById('<%= ddl1.ClientID %>');
            var idUsuario = document.getElementById('<%= txtIdUsuario.ClientID %>');

            function updateSelectColor() {
                if (idUsuario.value.trim() !== "") {
                    select.style.color = "#ffffff";
                } else {
                    select.style.color = "#999999";
                }
            }

            idUsuario.addEventListener("input", updateSelectColor);
            updateSelectColor();

            function openFileUpload() {
                document.getElementById('<%= img.ClientID %>').click();
            }

            function searchUserRealTime() {
                __doPostBack('<%= txtSearch.UniqueID %>', '');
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
        });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%--formulario--%>
    <div>
        <ul class="menu">
            <li>
                <a href="/index_adm.html">
                    <img src="/resource/img/logo.png" alt="logo" style="width: 300px; transform: translateY(-120px);" />
                </a>
            </li>
            <li>
                <asp:Image ID="imgUsuarioLogado" runat="server" Width="100" Height="100" Style="border: 3px solid #333333; border-radius: 50%; transform: translateY(-62px);" onclick="openFileUpload()" />
                <asp:FileUpload ID="img" runat="server" onchange="previewImage(this)" Style="display: none;" />
            </li>
            <li>
                <a href="/index_adm.html">
                    <h4>Página Inicial</h4>
                </a>
            </li>
            <li>
                <a href="ManageAdm.aspx">
                    <h4>Usuários</h4>
                </a>
            </li>
            <li>
                <a href="ManageAdmFilme.aspx">
                    <h4>Filmes</h4>
                </a>
            </li>
            <li>
                <a href="ManageAdmSerie.aspx">
                    <h4>Séries</h4>
                </a>
            </li>
            <li>
                <asp:Button ID="btnSair" runat="server" Text="Sair" OnClick="btnSair_Click" />
            </li>
        </ul>
        <li class="input-container">
            <i class='bx bxs-id-card'></i>
            <asp:TextBox ID="txtIdUsuario" placeholder="ID" runat="server"></asp:TextBox>
        </li>
        <li class="input-container">
            <i class='bx bxs-user'></i>
            <asp:TextBox ID="txtNomeUsuario" MaxLength="150" placeholder="Nome" runat="server"></asp:TextBox>
            <asp:Label ID="lblNomeUsuario" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-envelope'></i>
            <asp:TextBox ID="txtEmailUsuario" MaxLength="150" placeholder="Email" runat="server"></asp:TextBox>
            <asp:Label ID="lblEmailUsuario" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-lock-alt'></i>
            <asp:TextBox ID="txtSenhaUsuario" MaxLength="8" placeholder="Senha" runat="server"></asp:TextBox>
            <asp:Label ID="lblSenhaUsuario" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-mobile'></i>
            <asp:TextBox ID="txtNumeroUsuario" MaxLength="15" placeholder="Número de Celular" onkeypress="$(this).mask('(00) 00000-0000')" runat="server"></asp:TextBox>
            <asp:Label ID="lblNumeroUsuario" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-calendar'></i>
            <asp:TextBox ID="txtDataNascimento" placeholder="Data de Nascimento" onkeypress="$(this).mask('00/00/0000')" runat="server"></asp:TextBox>
            <asp:Label ID="lblDataNascimento" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-user-badge'></i>
            <asp:DropDownList
                ID="ddl1"
                Height="47px"
                AutoPostBack="false"
                DataValueField="IdTipoUsuario"
                DataTextField="DescricaoTipoUsuario"
                runat="server">
            </asp:DropDownList>
        </li>
        <li>
            <asp:Image ID="img1" runat="server" Width="100" ClientIDMode="Static" />
            <asp:Label ID="lblImg" runat="server" Text=""></asp:Label>
        </li>
        <li>
            <asp:FileUpload ID="Fup" runat="server" OnChange="previewImage(this)" ClientIDMode="Static" Style="display: none;" />
            <label for="<%= Fup.ClientID %>" class="file-upload-btn"><i class="bx bx-plus"></i>Escolher Foto</label>
        </li>
        <li>
            <asp:Button ID="btnRecord" runat="server" Text="Salvar" OnClick="btnRecord_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Limpar" OnClick="btnClear_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Deletar" OnClientClick="if(!confirm('Deseja realmente eliminar esse registro ?'))return false" OnClick="btnDelete_Click" />
        </li>
        <li>
            <div class="search">
                <div class="input-container">
                    <i class='bx bx-search'></i>
                    <asp:TextBox ID="txtSearch" placeholder="Pesquisar por ID, Nome ou Tipo de Usuário" runat="server"></asp:TextBox>
                </div>
                <asp:Button ID="btnSearch" runat="server" Text="Pesquisar" OnClick="btnSearch_Click" />
                <asp:Button ID="btnClearFilter" runat="server" Text="Limpar Filtro" OnClick="btnClearFilter_Click" />
            </div>
            <asp:Label ID="lblSearch" runat="server" Text=""></asp:Label>
        </li>
    </div>
    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>

    <%--gridview--%>
    <asp:GridView ID="gv1" runat="server" OnSelectedIndexChanged="gv1_SelectedIndexChanged" AutoGenerateColumns="false" OnRowDataBound="gv1_RowDataBound">
        <Columns>
            <asp:CommandField ShowSelectButton="true" ButtonType="Button" HeaderText="Opções" />
            <asp:BoundField DataField="IdUsuario" HeaderText="ID" />
            <asp:ImageField DataImageUrlField="FotoPerfil" HeaderText="Imagem" ControlStyle-Width="100" />
            <asp:BoundField DataField="NomeUsuario" HeaderText="Usuário" />
            <asp:BoundField DataField="EmailUsuario" HeaderText="Email" />
            <asp:BoundField DataField="NumeroUsuario" HeaderText="Número de Celular" />
            <asp:BoundField DataField="SenhaUsuario" HeaderText="Senha" />
            <asp:BoundField DataField="DataNascimento" HeaderText="Data de Nascimento" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="UsuarioTp" HeaderText="Tipo de Usuário" />
        </Columns>

        <SelectedRowStyle BackColor="#444444"
            ForeColor="#ffffff"
            Font-Bold="true" />
    </asp:GridView>
</asp:Content>
