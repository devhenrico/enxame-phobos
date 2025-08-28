<%@ Page Title="" Language="C#" MasterPageFile="~/adm/DefaultAdm.Master" AutoEventWireup="true" CodeBehind="ManageAdmFilme.aspx.cs" Inherits="EnxamePhobos.UI.adm.ManageAdmFilme" %>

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
            var selectg = document.getElementById('<%= ddlGenero.ClientID %>');
            var selectc = document.getElementById('<%= ddlClassificacao.ClientID %>');
            var idFilme = document.getElementById('<%= txtIdFilme.ClientID %>');

            function updateSelectColor() {
                if (idFilme.value.trim() !== "") {
                    selectg.style.color = "#ffffff";
                    selectc.style.color = "#ffffff";
                } else {
                    selectg.style.color = "#999999";
                    selectc.style.color = "#999999";
                }
            }

            idFilme.addEventListener("input", updateSelectColor);
            updateSelectColor();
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
                <asp:Image ID="imgUsuarioLogado" runat="server" Width="100" Height="100" Style="border: 3px solid #333333; border-radius: 50%; transform: translateY(-62px);" />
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
            <asp:TextBox ID="txtIdFilme" runat="server" placeholder="ID"></asp:TextBox>
        </li>
        <li class="input-container">
            <i class='bx bxs-movie'></i>
            <asp:TextBox ID="txtTitulo" runat="server" placeholder="Título" MaxLength="150"></asp:TextBox>
            <asp:Label ID="lblTitulo" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-building'></i>
            <asp:TextBox ID="txtProdutora" runat="server" placeholder="Produtora" MaxLength="150"></asp:TextBox>
            <asp:Label ID="lblProdutora" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-calendar'></i>
            <asp:TextBox ID="txtAno" runat="server" placeholder="Ano" MaxLength="4"></asp:TextBox>
            <asp:Label ID="lblAno" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-time'></i>
            <asp:TextBox ID="txtDuracao" runat="server" placeholder="Duração" MaxLength="20"></asp:TextBox>
            <asp:Label ID="lblDuracao" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bxs-file'></i>
            <asp:TextBox ID="txtDescricao" runat="server" placeholder="Sinopse" TextMode="MultiLine" Rows="3"></asp:TextBox>
            <asp:Label ID="lblDescricao" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bx-link'></i>
            <asp:TextBox ID="txtLink" runat="server" placeholder="Link" MaxLength="500"></asp:TextBox>
            <asp:Label ID="lblLink" runat="server" Text=""></asp:Label>
        </li>
        <li class="input-container">
            <i class='bx bx-loader-circle'></i>
            <asp:DropDownList
                ID="ddlClassificacao"
                Height="45px"
                AutoPostBack="false"
                DataValueField="IdClassificacao"
                DataTextField="DescricaoClassificacao"
                runat="server">
            </asp:DropDownList>
        </li>
        <li class="input-container">
            <i class='bx bxs-category'></i>
            <asp:DropDownList
                ID="ddlGenero"
                Height="47px"
                AutoPostBack="false"
                DataValueField="IdGenero"
                DataTextField="DescricaoGenero"
                runat="server">
            </asp:DropDownList>
        </li>
        <li>
            <asp:Image ID="img2" runat="server" Width="400" ClientIDMode="Static" />
            <asp:Label ID="lblImg" runat="server" Text=""></asp:Label>
        </li>
        <li>
            <asp:FileUpload ID="Fup" runat="server" Style="display: none" OnChange="previewImage(this)" />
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
                    <asp:TextBox ID="txtSearch" runat="server" placeholder="Pesquisar por ID, Título ou Gênero" MaxLength="150"></asp:TextBox>
                </div>
                <asp:Button ID="btnSearch" runat="server" Text="Pesquisar" OnClick="btnSearch_Click" />
                <asp:Button ID="btnClearFilter" runat="server" Text="Limpar Filtro" OnClick="btnClearFilter_Click" />
            </div>

            <asp:Label ID="lblSearch" runat="server" Text=""></asp:Label>
        </li>
    </div>
    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
    <asp:Label ID="lblFilter" runat="server" Text=""></asp:Label>

    <%--gridView--%>
    <asp:GridView ID="gv2" AutoGenerateColumns="false" runat="server" OnSelectedIndexChanged="gv2_SelectedIndexChanged" OnRowDataBound="gv2_RowDataBound">
        <Columns>
            <asp:CommandField ShowSelectButton="true" ButtonType="Button" HeaderText="Opções" />
            <asp:BoundField DataField="IdFilme" HeaderText="ID" />
            <asp:ImageField DataImageUrlField="UrlFilme" HeaderText="Imagem" ControlStyle-Width="200" />
            <asp:BoundField DataField="TituloFilme" HeaderText="Título" />
            <asp:BoundField DataField="ProdutoraFilme" HeaderText="Produtora" />
            <asp:BoundField DataField="AnoFilme" HeaderText="Ano" />
            <asp:BoundField DataField="DuracaoFilme" HeaderText="Duração" />
            <asp:BoundField DataField="ClassificacaoId" HeaderText="Classificação" />
            <asp:BoundField DataField="GeneroId" HeaderText="Gênero" />
        </Columns>

        <SelectedRowStyle BackColor="#444444"
            ForeColor="#ffffff"
            Font-Bold="true" />

    </asp:GridView>

</asp:Content>
