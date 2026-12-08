<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmCargaGl.aspx.cs" Inherits="AdminLte.FrmCargaGl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeaderContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container-fluid mt-3">
    <div class="card card-primary">
      <div class="card-body p-0">
        <div class="table-responsive">
          <asp:GridView ID="Grilla" runat="server" AutoGenerateColumns="False"
            CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones carga-gl-grid"
            GridLines="None">
            <Columns>
              <asp:BoundField DataField="IdEquipo" HeaderText="IdEquipo" />
              <asp:BoundField DataField="Equipo" HeaderText="Equipo" />
              <asp:TemplateField>
                <ItemTemplate>
                  <asp:DropDownList ID="CmbJugada" runat="server" CssClass="form-select form-select-sm">
                  </asp:DropDownList>
                </ItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField>
                <HeaderTemplate>
                  Tiempo
                </HeaderTemplate>
                <ItemTemplate>
                  <asp:DropDownList ID="CmbTiempo" runat="server" Width="80px" CssClass="form-select form-select-sm">
                  </asp:DropDownList>
                </ItemTemplate>
              </asp:TemplateField>
              <asp:BoundField DataField="IdRival" HeaderText="IdRival" />
              <asp:BoundField DataField="Rival" HeaderText="Rival" />
            </Columns>
          </asp:GridView>
        </div>
      </div>
    </div>
  </div>
  <div>
    <asp:Button ID="btnGrabar" runat="server" Text="Grabar" OnClick="btnGrabar_Click" />
    <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
  </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="BottomScripts" runat="server">
</asp:Content>
