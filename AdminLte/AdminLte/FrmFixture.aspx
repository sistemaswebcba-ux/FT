<%@ Page Title="" Language="C#" MasterPageFile="~/dist/forms/Master2.master" AutoEventWireup="true" CodeBehind="FrmFixture.aspx.cs" Inherits="AdminLte.FrmFixture" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  <style>
    /* ---------- FrmFixture: encabezado con navegación entre fechas ---------- */
    .fixture-header {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 0.85rem 1rem !important;
    }

    .fixture-header .fixture-titulo {
      flex: 1 1 auto;
      min-width: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 0.65rem;
      text-align: center;
    }

    .fixture-eyebrow {
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
      text-transform: uppercase;
      letter-spacing: 0.16em;
      font-size: 0.72rem;
      font-weight: 700;
      color: #8fa3bf;
      white-space: nowrap;
    }

    .fixture-fecha-num {
      display: inline-block;
      min-width: 3.2rem;
      padding: 0.1rem 0.85rem;
      border-radius: 999px;
      border: 1px solid rgba(255, 255, 255, 0.22);
      background-color: rgba(255, 255, 255, 0.08);
      color: #ffffff;
      font-size: 1.5rem;
      font-weight: 800;
      line-height: 1.3;
    }

    .fixture-nav-btn {
      flex: 0 0 auto;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 44px;
      height: 44px;
      border-radius: 50%;
      border: 1px solid rgba(255, 255, 255, 0.35);
      background-color: rgba(255, 255, 255, 0.08);
      color: #ffffff;
      font-size: 1.35rem;
      line-height: 1;
      text-decoration: none;
      cursor: pointer;
      transition: background-color 0.15s ease-in-out, border-color 0.15s ease-in-out, color 0.15s ease-in-out, transform 0.15s ease-in-out, opacity 0.15s ease-in-out;
    }

    .fixture-nav-btn:hover,
    .fixture-nav-btn:focus-visible {
      background-color: #0d6efd;
      border-color: #0d6efd;
      color: #ffffff;
      transform: scale(1.07);
    }

    .fixture-nav-btn:focus-visible {
      outline: 2px solid #6ea8fe;
      outline-offset: 2px;
    }

    .fixture-nav-btn.disabled,
    .fixture-nav-btn[disabled] {
      opacity: 0.3;
      pointer-events: none;
      transform: none;
    }

    /* ---------- FrmFixture: grilla de partidos ---------- */
    /* Local alineado a la derecha (hacia el marcador) */
    .fixture-grid.grilla-posiciones thead th:nth-child(1),
    .fixture-grid.grilla-posiciones tbody td:nth-child(1) {
      text-align: right !important;
    }

    /* Local y Visitante: sin los fondos de "Posición"/"Puntaje" de .grilla-posiciones */
    .fixture-grid.grilla-posiciones tbody td:nth-child(1),
    .fixture-grid.grilla-posiciones tbody td:nth-child(5) {
      font-weight: 600;
    }

    .fixture-grid.grilla-posiciones tbody td:nth-child(1) {
      background-color: #ffffff !important;
    }

    .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td:nth-child(1) {
      background-color: #f8f9fa !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td:nth-child(1) {
      color: #f8f9fa;
      background-color: #1b1f24 !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td:nth-child(1) {
      background-color: #232830 !important;
    }

    /* Fecha del partido: discreta, con el fondo de su fila */
    .fixture-grid.grilla-posiciones tbody td:nth-child(5) {
      color: #6c757d;
      font-size: 0.82rem;
      font-weight: 400;
      background-color: #ffffff !important;
    }

    .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td:nth-child(5) {
      background-color: #f8f9fa !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td:nth-child(5) {
      color: #adb5bd;
      background-color: #1b1f24 !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td:nth-child(5) {
      background-color: #232830 !important;
    }

    /* Marcador: destacado, agrupado en el centro de la fila */
    .fixture-grid.grilla-posiciones tbody td:nth-child(2),
    .fixture-grid.grilla-posiciones tbody td:nth-child(3) {
      font-size: 1.05rem;
      font-weight: 800;
      background-color: rgba(13, 110, 253, 0.12) !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td:nth-child(2),
    body.master2-dark .fixture-grid.grilla-posiciones tbody td:nth-child(3) {
      color: #ffffff;
      background-color: rgba(110, 168, 254, 0.16) !important;
    }

    .fixture-grid.grilla-posiciones tbody td:nth-child(3) {
      border-right: 2px solid rgba(13, 110, 253, 0.35) !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td:nth-child(3) {
      border-right-color: rgba(110, 168, 254, 0.45) !important;
    }

    @media (max-width: 575.98px) {
      .fixture-nav-btn {
        width: 38px;
        height: 38px;
        font-size: 1.15rem;
      }

      .fixture-fecha-num {
        font-size: 1.25rem;
        min-width: 2.8rem;
      }
    }
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeaderContent" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
<div class="container-fluid mt-3 fixture-page">
<div class="card card-primary">
    <div class="card-header fixture-header">
        <asp:LinkButton ID="btnSiguiente" runat="server" CssClass="fixture-nav-btn" ToolTip="Fecha anterior" OnClick="btnSiguiente_Click"><i class="bi bi-chevron-left" aria-hidden="true"></i><span class="visually-hidden">Fecha anterior</span></asp:LinkButton>
        <div class="fixture-titulo">
          <span class="fixture-eyebrow"><i class="bi bi-calendar3" aria-hidden="true"></i><asp:Label ID="lblNombre" runat="server" Text="Fecha"></asp:Label></span>
          <asp:Label ID="lblFecha" runat="server" Text="Label" CssClass="fixture-fecha-num"></asp:Label>
        </div>
        <asp:LinkButton ID="btnAtraz" runat="server" CssClass="fixture-nav-btn" ToolTip="Fecha siguiente" OnClick="btnAtraz_Click"><i class="bi bi-chevron-right" aria-hidden="true"></i><span class="visually-hidden">Fecha siguiente</span></asp:LinkButton>
    </div>
    <div class="card-body p-0">
        <div class="table-responsive">
            <asp:GridView ID="Grilla" runat="server" AutoGenerateColumns ="false"
                CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones fixture-grid"
                GridLines="None" >
              <Columns>
                 <asp:BoundField DataField="Local" HeaderText="Local" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="text-end" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end" />
                  <asp:BoundField DataField="gl" HeaderText="gl" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="text-center" />
                 <asp:BoundField DataField="gv" HeaderText="gv" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="text-center" />
                 <asp:BoundField DataField="Visitante" HeaderText="Visitante" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="text-start" HeaderStyle-HorizontalAlign="Left" HeaderStyle-CssClass="text-start" />               
              </Columns>
              <EmptyDataTemplate>
                <div class="text-center text-muted py-4 px-3">
                  <i class="bi bi-calendar-x d-block mb-1" style="font-size: 1.6rem;" aria-hidden="true"></i>
                  No hay partidos programados para esta fecha.
                </div>
              </EmptyDataTemplate>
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
