<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmPromedio.aspx.cs" Inherits="AdminLte.FrmPromedio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeaderContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container-fluid mt-3">
    <div class="card card-primary">
      <div class="card-header">
        <h3 class="card-title">Tabla de Posiciones</h3>
      </div>
      <div class="card-body p-0">
        <div class="table-responsive">
          <asp:GridView ID="Grilla" runat="server"
            CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones prueba-grid"
            GridLines="None"
            OnRowDataBound="Grilla_RowDataBound" AutoGenerateColumns="False">
            <Columns>
              <asp:BoundField DataField="POS" HeaderText="Pos" />
              <asp:BoundField DataField="IDEQUIPO" />
              <asp:TemplateField HeaderStyle-CssClass="col-foto" ItemStyle-CssClass="col-foto">
                <ItemTemplate>
                  <asp:Image ID="ImgFoto" runat="server" Width="24px" Height="24px" />
                </ItemTemplate>
              </asp:TemplateField>
              <asp:BoundField DataField="EQUIPO" HeaderText="Equipo">
                <HeaderStyle HorizontalAlign="Left" CssClass="text-start" />
                <ItemStyle HorizontalAlign="Left" CssClass="text-start" />
              </asp:BoundField>
              <asp:BoundField DataField="Prom" HeaderText="Prom" />
              <asp:BoundField DataField="PTS" HeaderText="Pts" />
              <asp:BoundField DataField="PJ" HeaderText="Pj" />
              <asp:BoundField DataField="t1" HeaderText="t1" />
              <asp:BoundField DataField="t2" HeaderText="t2" />
              <asp:BoundField DataField="t3" HeaderText="t3" />


            </Columns>
          </asp:GridView>
        </div>
      </div>
    </div>
  </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="BottomScripts" runat="server">
</asp:Content>
