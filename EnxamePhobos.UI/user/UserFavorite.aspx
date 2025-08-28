<%@ Page Title="" Language="C#" MasterPageFile="~/user/DefaultUser.Master" AutoEventWireup="true" CodeBehind="UserFavorite.aspx.cs" Inherits="EnxamePhobos.UI.user.UserFavorite" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <ul class="menu">
        <li>
            <a href="/index_user.html">
                <img src="/resource/img/logo.png" alt="logo" style="width: 300px; transform: translateY(-218px);" />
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <li>
                <div class="search">
                    <div class="input-container">
                        <i class='bx bx-search'></i>
                        <asp:TextBox ID="txtSearch" runat="server" placeholder="Pesquisar por Título" MaxLength="150"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnSearch" runat="server" Text="Pesquisar" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClearFilter" runat="server" Text="Limpar Filtro" OnClick="btnClearFilter_Click" />
                </div>
                <asp:Label ID="lblSearch" runat="server" Text=""></asp:Label>
            </li>
            <div class="container-favorite">


                <div class="card-favorite">
                    <asp:Literal ID="MessageFilme" runat="server" Visible="false" Text="<h2>Você ainda não favoritou nenhum filme.</h2>"></asp:Literal>
                    <asp:Repeater ID="FavoritosFilmeRepeater" runat="server">
                        <ItemTemplate>
                            <div class="favorito-card">
                                <img src='<%# ResolveUrl(Eval("UrlFilme").ToString()) %>' alt="<%# Eval("TituloFilme") %>" />
                                <div class="buttons">
                                    <h3><%# Eval("TituloFilme") %></h3>
                                    <asp:LinkButton ID="btnRemoverFilme" runat="server"
                                        CommandArgument='<%# "filme|" + Eval("FilmeId") %>'
                                        OnClick="btnRemover_Click">
                <i class="bx bxs-star"></i>
            </asp:LinkButton>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <div class="cards-favorite">
                    <asp:Literal ID="MessageSerie" runat="server" Visible="false" Text="<h2>Você ainda não favoritou nenhuma série.</h2>"></asp:Literal>
                    <asp:Repeater ID="FavoritosSerieRepeater" runat="server">
                        <ItemTemplate>
                            <div class="favorito-card">
                                <img src='<%# ResolveUrl(Eval("UrlSerie").ToString()) %>' alt="<%# Eval("TituloSerie") %>" />
                                <div class="buttons">
                                    <h3><%# Eval("TituloSerie") %></h3>
                                    <asp:LinkButton ID="btnRemoverSerie" runat="server"
                                        CommandArgument='<%# "serie|" + Eval("SerieId") %>'
                                        OnClick="btnRemover_Click">
                <i class="bx bxs-star"></i>
            </asp:LinkButton>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
