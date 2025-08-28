<%@ Page Title="" Language="C#" MasterPageFile="~/filter/UserFilterFilme.Master" AutoEventWireup="true" CodeBehind="UserFilterFilmeComedia.aspx.cs" Inherits="EnxamePhobos.UI.filter.UserFilterFilmeComedia" %>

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
            <asp:Repeater ID="FilmesRepeater" runat="server">
                <ItemTemplate>
                    <div class="container">
                        <div class="filme-card">
                            <img src='<%# ResolveUrl(Eval("UrlFilme").ToString()) %>' alt="<%# Eval("TituloFilme") %>" />
                            <a class="play-button" href='<%# Eval("LinkFilme") %>' target="_blank">
                                <i class="bx bx-play"></i>
                            </a>
                            <div class="info">
                                <div class="buttons">
                                    <h1><%# Eval("TituloFilme") %></h1>
                                    <asp:LinkButton ID="btnFavorito" runat="server" CommandArgument='<%# Eval("IdFilme") %>' OnClick="btnFavorito_Click"><i class='<%# IsFavorito(Convert.ToInt32(Eval("IdFilme"))) ? "bx bxs-star" : "bx bx-star" %>'></i></asp:LinkButton>
                                </div>
                                <h2><%# Eval("ProdutoraFilme") %></h2>
                                <div class="display">
                                    <h3><%# Eval("AnoFilme") %></h3>
                                    <span class="dot"></span>
                                    <h3><%# Eval("DuracaoFilme") %></h3>
                                    <span class="dot"></span>
                                    <h4 class='<%# GetClassificacao(Eval("ClassificacaoId")) %>'>
                                        <%# Eval("ClassificacaoId") %></h4>
                                </div>
                                <p><%# Eval("DescricaoFilme") %></p>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
