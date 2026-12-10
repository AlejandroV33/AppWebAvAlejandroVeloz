<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" %>
<asp:Content ID="HomeContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>PoliMusic Alejandro.Veloz</h1>
    <p>Servicio REST + XML de canciones.</p>
    <a href="<%: ResolveUrl("~/Help") %>">Consultar la documentación de la API</a>
</asp:Content>
