<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmResumen.aspx.cs" Inherits="AdminLte.FrmResumen" %>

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
      <div class="card-body">
        <ul class="nav nav-tabs mb-3" id="resumenTabs" role="tablist">
          <li class="nav-item" role="presentation">
            <button class="nav-link active" id="tab-frecuencia" data-bs-toggle="tab" data-bs-target="#content-frecuencia" type="button" role="tab" aria-controls="content-frecuencia" aria-selected="true">Frecuencia</button>
          </li>
          <li class="nav-item" role="presentation" runat="server" id="TabGoles" ClientIDMode="Static">
            <button class="nav-link" id="tab-goles" data-bs-toggle="tab" data-bs-target="#ContentGoles" type="button" role="tab" aria-controls="ContentGoles" aria-selected="false">Goles</button>
          </li>
        </ul>
        <div class="tab-content" id="resumenTabsContent">
          <div class="tab-pane fade show active" id="content-frecuencia" role="tabpanel" aria-labelledby="tab-frecuencia" tabindex="0">
            <div class="d-flex flex-wrap gap-3">
              <div class="table-responsive flex-grow-1">
                <h5 class="mt-0 mb-2 text-center">General</h5>
                <asp:GridView ID="GrillaGeneral" runat="server" CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones" AutoGenerateColumns="False">
                  <Columns>
                    <asp:BoundField DataField="RESULTADO" HeaderText="RESULTADO" />
                    <asp:BoundField DataField="FRECUENCIA" HeaderText="FRECUENCIA" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="VEP" HeaderText="VEP" />
                    <asp:BoundField DataField="%" HeaderText="%" />
                  </Columns>
                </asp:GridView>
              </div>
              <div class="table-responsive flex-grow-1">
                <h5 class="mt-0 mb-2 text-center">Local</h5>
                <asp:GridView ID="GrillaLocal" runat="server" CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones" AutoGenerateColumns="False">
                  <Columns>
                    <asp:BoundField DataField="RESULTADO" HeaderText="RESULTADO" />
                    <asp:BoundField DataField="FRECUENCIA" HeaderText="FRECUENCIA" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="VEP" HeaderText="VEP" />
                    <asp:BoundField DataField="%" HeaderText="%" />
                  </Columns>
                </asp:GridView>
              </div>
              <div class="table-responsive flex-grow-1">
                <h5 class="mt-0 mb-2 text-center">Visitante</h5>
                <asp:GridView ID="GrillaVisitante" runat="server" CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones" AutoGenerateColumns="False">
                  <Columns>
                    <asp:BoundField DataField="RESULTADO" HeaderText="RESULTADO" />
                    <asp:BoundField DataField="FRECUENCIA" HeaderText="FRECUENCIA" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="VEP" HeaderText="VEP" />
                    <asp:BoundField DataField="%" HeaderText="%" />
                  </Columns>
                </asp:GridView>
              </div>
            </div>
          </div>
          <div class="tab-pane fade" runat="server" id="ContentGoles" ClientIDMode="Static" role="tabpanel" aria-labelledby="tab-goles" tabindex="0">
            <div class="table-responsive">
              <asp:GridView ID="GrillaGoles" runat="server" CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones" AutoGenerateColumns="False" GridLines="None">
                <Columns>
                  <asp:BoundField DataField="Jugada" HeaderText="Jugada" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                  <asp:BoundField DataField="Cantidad" HeaderText="Total">
                    <ItemStyle HorizontalAlign="Center" CssClass="text-center" />
                    <HeaderStyle HorizontalAlign="Center" CssClass="text-center" />
                  </asp:BoundField>
                  <asp:BoundField DataField="Por" HeaderText="%" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" />
                </Columns>
              </asp:GridView>
            </div>
            <div class="d-flex flex-wrap gap-3">
              <div class="flex-grow-1" style="min-width: 300px;">
                <h5 class="mt-3 text-center">Goles por jugada</h5>
                <div class="mt-3" style="position: relative; height: 320px;">
                  <canvas id="graficoGoles" aria-label="Gráfico de barras de goles por jugada"></canvas>
                </div>
              </div>
              <div class="flex-grow-1" style="min-width: 300px;">
                <h5 class="mt-3 text-center">Goles por tiempo</h5>
                <div class="mt-3" style="position: relative; height: 320px;">
                  <canvas id="graficoTiempo" aria-label="Gráfico circular de goles por tiempo"></canvas>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="FooterContent" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="BottomScripts" runat="server">
  <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.7/dist/chart.umd.min.js"></script>
</asp:Content>
