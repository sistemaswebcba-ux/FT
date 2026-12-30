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
      .fixture-nav-btn[disabled],
      .fixture-nav-btn.aspNetDisabled {
        opacity: 0.3;
        pointer-events: none;
        cursor: default;
        transform: none;
      }

    /* ---------- FrmFixture: grilla de partidos ----------
       Columnas renderizadas (los dos BoundField de datos fotol/fotov se ocultan desde C#):
       1 escudo local | 2 Local | 3 Marcador | 4 Visitante | 5 escudo visitante.
       Los anchos se cuelgan de clases semanticas (.col-*) para no depender de nth-child. */
    .fixture-grid.grilla-posiciones {
      table-layout: fixed !important;
      width: 100% !important;
      min-width: 0 !important;
    }

    /* Escudos: columna minima, solo para la imagen */
    .fixture-grid.grilla-posiciones th.col-escudo,
    .fixture-grid.grilla-posiciones tbody td.col-escudo {
      width: 44px !important;
      min-width: 44px !important;
      max-width: 44px !important;
      padding-left: 0.3rem !important;
      padding-right: 0.3rem !important;
      text-align: center !important;
      vertical-align: middle !important;
    }

    /* Marcador: columna compacta, centrada y sin salto de linea */
    .fixture-grid.grilla-posiciones th.col-marcador,
    .fixture-grid.grilla-posiciones tbody td.col-marcador {
      width: 84px !important;
      min-width: 84px !important;
      max-width: 84px !important;
      text-align: center !important;
      white-space: nowrap !important;
    }

    /* Local y Visitante: columnas anchas y iguales (se reparten el espacio restante) */
    .fixture-grid.grilla-posiciones th.col-local,
    .fixture-grid.grilla-posiciones tbody td.col-local,
    .fixture-grid.grilla-posiciones th.col-visitante,
    .fixture-grid.grilla-posiciones tbody td.col-visitante {
      width: auto !important;
      min-width: 0 !important;
      max-width: none !important;
      font-weight: 700;
      white-space: normal !important;
      overflow-wrap: break-word;
      word-break: break-word;
      line-height: 1.25;
    }

    .fixture-grid.grilla-posiciones th.col-local,
    .fixture-grid.grilla-posiciones tbody td.col-local {
      text-align: right !important;
      padding-right: 0.65rem !important;
    }

    .fixture-grid.grilla-posiciones th.col-visitante,
    .fixture-grid.grilla-posiciones tbody td.col-visitante {
      text-align: left !important;
      padding-left: 0.65rem !important;
    }

    /* Nombres: color legible en ambos temas (pisa el verde/azul de las reglas posicionales) */
    .fixture-grid.grilla-posiciones tbody td.col-local,
    .fixture-grid.grilla-posiciones tbody td.col-visitante {
      color: #212529 !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td.col-local,
    body.master2-dark .fixture-grid.grilla-posiciones tbody td.col-visitante {
      color: #f8f9fa !important;
    }

    /* Escudos: la celda acompana el fondo de su fila (anula el fondo especial de 1a/ultima columna) */
    .fixture-grid.grilla-posiciones tbody td.col-escudo {
      background-color: #ffffff !important;
    }

    .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td.col-escudo {
      background-color: #f8f9fa !important;
    }

    .fixture-grid.grilla-posiciones tbody tr:hover td.col-escudo {
      background-color: #fff3cd !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td.col-escudo {
      background-color: #1b1f24 !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody tr:nth-child(even) td.col-escudo {
      background-color: #232830 !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody tr:hover td.col-escudo {
      background-color: #2d333d !important;
    }

    /* Marcador destacado: solo la celda del resultado (antes el azul se aplicaba tambien a Local) */
    .fixture-grid.grilla-posiciones tbody td.col-marcador {
      font-size: 1.05rem;
      font-weight: 800;
      color: #0d6efd !important;
      background-color: rgba(13, 110, 253, 0.12) !important;
      border-left: 1px solid rgba(13, 110, 253, 0.22) !important;
      border-right: 1px solid rgba(13, 110, 253, 0.22) !important;
    }

    body.master2-dark .fixture-grid.grilla-posiciones tbody td.col-marcador {
      color: #ffffff !important;
      background-color: rgba(110, 168, 254, 0.16) !important;
      border-left-color: rgba(110, 168, 254, 0.35) !important;
      border-right-color: rgba(110, 168, 254, 0.35) !important;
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

      /* La grilla entra en el ancho del celular: nombres con salto de linea,
         sin scroll horizontal ni textos montados. */
      .fixture-grid.grilla-posiciones {
        table-layout: fixed !important;
        width: 100% !important;
        min-width: 0 !important;
        font-size: 0.78rem;
      }

      .fixture-grid.grilla-posiciones thead th,
      .fixture-grid.grilla-posiciones tbody td {
        padding: 0.3rem 0.2rem !important;
        font-size: 0.76rem;
      }

      .fixture-grid.grilla-posiciones thead th {
        font-size: 0.64rem !important;
        letter-spacing: 0.2px;
      }

      /* Escudos mas chicos en celular */
      .fixture-grid.grilla-posiciones th.col-escudo,
      .fixture-grid.grilla-posiciones tbody td.col-escudo {
        width: 30px !important;
        min-width: 30px !important;
        max-width: 30px !important;
        padding-left: 0.1rem !important;
        padding-right: 0.1rem !important;
      }

      .fixture-grid.grilla-posiciones td.col-escudo img {
        width: 20px !important;
        height: 20px !important;
      }

      /* Marcador compacto */
      .fixture-grid.grilla-posiciones th.col-marcador,
      .fixture-grid.grilla-posiciones tbody td.col-marcador {
        width: 52px !important;
        min-width: 52px !important;
        max-width: 52px !important;
        font-size: 0.88rem;
      }

      /* Nombres: ocupan el ancho restante y se parten en varias lineas */
      .fixture-grid.grilla-posiciones th.col-local,
      .fixture-grid.grilla-posiciones tbody td.col-local,
      .fixture-grid.grilla-posiciones th.col-visitante,
      .fixture-grid.grilla-posiciones tbody td.col-visitante {
        font-size: 0.76rem !important;
        line-height: 1.2;
        white-space: normal !important;
        overflow: visible !important;
        text-overflow: clip !important;
        max-width: none !important;
      }

      .fixture-grid.grilla-posiciones tbody td.col-local {
        padding-right: 0.3rem !important;
      }

      .fixture-grid.grilla-posiciones tbody td.col-visitante {
        padding-left: 0.3rem !important;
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
          <span class="fixture-eyebrow"><i class="bi bi-calendar3" aria-hidden="true"></i>
            <asp:Label ID="lblNombre" runat="server" Text="Fecha"></asp:Label></span>
          <asp:Label ID="lblFecha" runat="server" Text="Label" CssClass="fixture-fecha-num"></asp:Label>
        </div>
        <asp:LinkButton ID="btnAtraz" runat="server" CssClass="fixture-nav-btn" ToolTip="Fecha siguiente" OnClick="btnAtraz_Click"><i class="bi bi-chevron-right" aria-hidden="true"></i><span class="visually-hidden">Fecha siguiente</span></asp:LinkButton>
      </div>
      <div class="card-body p-0">
        <div class="table-responsive">
          <asp:GridView ID="Grilla" runat="server" AutoGenerateColumns="false"
            CssClass="table table-bordered table-hover table-striped mb-0 grilla-posiciones fixture-grid"
            GridLines="None" OnRowDataBound="Grilla_RowDataBound">
            <Columns>
              <asp:BoundField DataField="fotol" HeaderText="" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="text-end" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end" />
              <asp:BoundField DataField="fotov" HeaderText="" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="text-end" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end" />
              <asp:TemplateField HeaderStyle-CssClass="col-foto col-escudo col-escudo-local" ItemStyle-CssClass="col-foto col-escudo col-escudo-local">
                <ItemTemplate>
                  <asp:Image ID="ImgFotoLocal" runat="server" Width="24px" Height="24px" />
                </ItemTemplate>
              </asp:TemplateField>
              <asp:BoundField DataField="Local" HeaderText="Local" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="text-end col-local" HeaderStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-end col-local" />
              <asp:BoundField DataField="Resultado" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="text-center col-marcador" HeaderStyle-CssClass="col-marcador" />
              <asp:BoundField DataField="Visitante" HeaderText="Visitante" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="text-start col-visitante" HeaderStyle-HorizontalAlign="Left" HeaderStyle-CssClass="text-start col-visitante" />
              <asp:TemplateField HeaderStyle-CssClass="col-foto col-escudo col-escudo-visitante" ItemStyle-CssClass="col-foto col-escudo col-escudo-visitante">
                <ItemTemplate>
                  <asp:Image ID="ImgFotoVisitante" runat="server" Width="24px" Height="24px" />
                </ItemTemplate>
              </asp:TemplateField>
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
