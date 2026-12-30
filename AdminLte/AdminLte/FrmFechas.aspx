<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmFechas.aspx.cs" Inherits="AdminLte.FrmFechas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeaderContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid mt-3">
    <div class="card card-primary">
        <div class="card-header">
            <h3 class="card-title">
              <asp:Label ID="lblTorneo" runat="server" Text="Label"></asp:Label></h3>
        </div>
        <div class="card-body p-0">
            <div class="d-flex align-items-center flex-wrap p-3 border-bottom">
                <div class="d-flex align-items-center mb-2 mb-md-0" style="margin-right: 20px;">
                    <label for="CmbFechaDesde" class="mb-0" style="margin-right: 8px;">Fecha Desde</label>
                    <asp:DropDownList ID="CmbFechaDesde" runat="server" CssClass="form-control" Width="80px"></asp:DropDownList>
                </div>
                <div class="d-flex align-items-center mb-2 mb-md-0" style="margin-right: 20px;">
                    <label for="CmbFechaHasta" class="mb-0" style="margin-right: 8px;">Fecha Hasta</label>
                    <asp:DropDownList ID="CmbFechaHasta" runat="server" CssClass="form-control" Width="80px"></asp:DropDownList>
                </div>
                <div class="mb-2 mb-md-0">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary" OnClick="btnBuscar_Click" />
                </div>
            </div>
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
   <asp:BoundField DataField="EQUIPO" HeaderText="Equipo" >
     <HeaderStyle HorizontalAlign="Left" />
     <ItemStyle HorizontalAlign="Left" />
     </asp:BoundField>
   <asp:BoundField DataField="PTS" HeaderText="Pts" />
   <asp:BoundField DataField="PJ" HeaderText="Pj" />
   <asp:BoundField DataField="G" HeaderText="G" />
   <asp:BoundField DataField="E" HeaderText="E" />
   <asp:BoundField DataField="P" HeaderText="P" />
   <asp:BoundField DataField="GF" HeaderText="GF" />
   <asp:BoundField DataField="GC" HeaderText="GC" />
   <asp:BoundField DataField="DIF" HeaderText="Dif" />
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
