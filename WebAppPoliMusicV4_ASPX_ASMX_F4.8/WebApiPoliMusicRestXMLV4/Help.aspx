<%@ Page Title="Documentación de la API" Language="C#" MasterPageFile="~/Site.Master" CodeBehind="Help.aspx.cs" Inherits="WebApiPoliMusicRestXMLV4.ApiHelp" %>
<asp:Content ID="HelpContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Documentación de la API</h1>
    <h2>Song</h2>
    <table>
        <thead>
            <tr><th scope="col">Método</th><th scope="col">Ruta</th><th scope="col">Descripción</th></tr>
        </thead>
        <tbody>
            <% foreach (var endpoint in Endpoints) { %>
                <tr>
                    <td><%: MethodName(endpoint) %></td>
                    <td><code>/<%: endpoint.RelativePath %></code></td>
                    <td><%: Describe(endpoint) %></td>
                </tr>
            <% } %>
        </tbody>
    </table>
    <p>Envía <code>Accept: application/xml</code> para recibir XML. Para POST y PUT con XML, usa también
        <code>Content-Type: application/xml</code>.</p>
</asp:Content>
