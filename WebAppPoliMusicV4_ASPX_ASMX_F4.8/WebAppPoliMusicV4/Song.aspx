<%@ Page Title="Song" Language="C#" MasterPageFile="~/Site.Master" Async="true" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>
<asp:Content ID="SongContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Song</h1>
    <p>Datos obtenidos de llamada a servicio REST + XML</p>
    <p id="restXmlError" runat="server" role="alert" visible="false">No se pudo consultar el servicio REST + XML.</p>
    <div class="table-container">
        <asp:GridView ID="gridViewSongRestXml" runat="server" CssClass="songs" EmptyDataText="No hay canciones." />
    </div>
    <hr />
    <p>Datos obtenidos de llamada a servicio SOAP + XML</p>
    <div class="table-container">
        <asp:GridView ID="gridViewSong" runat="server" CssClass="songs" EmptyDataText="No hay canciones." />
    </div>
    <hr />
    <div class="table-container">
        <asp:GridView ID="gridViewSong1" runat="server" CssClass="songs"
            AutoGenerateColumns="False" DataKeyNames="ID_SONG" EmptyDataText="No hay canciones.">
            <Columns>
                <asp:BoundField HeaderText="Id" DataField="ID_SONG" />
                <asp:BoundField HeaderText="Song Name" DataField="SONG_NAME" />
                <asp:TemplateField HeaderText="Song File">
                    <ItemTemplate>
                        <audio controls preload="metadata" src='<%#: ResolveUrl((string)Eval("SONG_PATH")) %>'>
                            Tu navegador no admite audio HTML5.
                        </audio>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
