<%@ Page Title="Canciones" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    Datos obtenidos de llamada a servicio REST + JSON
    <asp:GridView ID="gridViewSongRestXml" runat="server" AutoGenerateColumns="true"
        EmptyDataText="No hay canciones disponibles." CssClass="table table-striped table-bordered" />

    <h2>Canciones</h2>
    <p>Datos obtenidos de llamada a servicio SOAP + XML</p>

    <asp:Literal ID="litError" runat="server" />

    <h3>Read()</h3>
    <asp:GridView ID="gridViewSong" runat="server"
        AutoGenerateColumns="true"
        EmptyDataText="No hay canciones registradas."
        CssClass="table table-striped table-bordered" />

    <hr />

    <h3>ReadDataSet()</h3>
    <asp:GridView ID="gridViewSong1" runat="server"
        AutoGenerateColumns="false"
        DataKeyNames="ID_SONG"
        EmptyDataText="No hay canciones registradas."
        CssClass="table table-striped table-bordered">
        <Columns>
            <asp:BoundField DataField="ID_SONG" HeaderText="Id" />
            <asp:BoundField DataField="SONG_NAME" HeaderText="Song Name" />
            <asp:TemplateField HeaderText="Path">
                <ItemTemplate>
                    <audio controls preload="metadata" src="<%# ResolveSongUrl(Eval("SONG_PATH").ToString()) %>"></audio>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="PLAYS" HeaderText="Plays" />
        </Columns>
    </asp:GridView>
</asp:Content>
