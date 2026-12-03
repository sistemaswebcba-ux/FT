<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmCargarPromedio.aspx.cs" Inherits="AdminLte.FrmCargarPromedio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeaderContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
  <asp:GridView ID="Grilla" runat="server" AutoGenerateColumns="False">
    <columns>
      <asp:BoundField DataField="IdEquipo" />
      <asp:BoundField DataField="Equipo" HeaderText="Equipo" />
      <asp:TemplateField HeaderText="Temp 2">
        <itemtemplate>
          <asp:TextBox ID="txtTemp2" runat="server"></asp:TextBox>
        </itemtemplate>
      </asp:TemplateField>
      <asp:TemplateField HeaderText="Temp 3">
        <itemtemplate>
          <asp:TextBox ID="txtTemp3" runat="server"></asp:TextBox>
        </itemtemplate>
      </asp:TemplateField>
      <asp:TemplateField HeaderText="Pj">
        <itemtemplate>
          <asp:TextBox ID="txtPj" runat="server"></asp:TextBox>
        </itemtemplate>
      </asp:TemplateField>
    </columns>
  </asp:GridView>
  <asp:Button runat="server" Text="Grabar" ID="btnGrabar" OnClick="btnGrabar_Click" />
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="BottomScripts" runat="server">
</asp:Content>
