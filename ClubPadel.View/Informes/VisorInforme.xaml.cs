using ClubPadel.View.Helper;
using ClubPadel.ViewModel;
using System;
using System.Windows;

namespace ClubPadel.View.Informes
{
    /// <summary>
    /// Ventana reutilizable para mostrar cualquiera de los 4 informes.
    /// Recibe el tipo de informe y lo carga con los datos correspondientes.
    /// </summary>
    public partial class VisorInforme : Window
    {
        private readonly InformeHelper _helper = new InformeHelper();

        public VisorInforme(TipoInforme tipo,
                            DateTime? desde = null,
                            DateTime? hasta = null)
        {
            InitializeComponent();
            CargarInforme(tipo);
        }

        /// <summary>
        /// Selecciona el informe correcto según el tipo recibido,
        /// carga los datos y los asigna al visor.
        /// </summary>
        /// <param name="tipo">Tipo de informe a mostrar</param>
        private void CargarInforme(TipoInforme tipo)
        {
            switch (tipo)
            {
                case TipoInforme.Socios:
                    var rptSocios = new crSociosActivos();
                    rptSocios.SetDataSource(_helper.CargarSociosActivos());
                    reportViewer.ReportSource = rptSocios;
                    Title = "Listado de socios activos";
                    break;

                case TipoInforme.ReservasPorInstalacion:
                    var rptReservas = new crReservasPorInstalacion();
                    rptReservas.SetDataSource(_helper.CargarReservasPorInstalacion());
                    reportViewer.ReportSource = rptReservas;
                    Title = "Reservas por instalación";
                    break;

                case TipoInforme.IngresosMensuales:
                    var rptIngresos = new crIngresosMensuales();
                    rptIngresos.SetDataSource(_helper.CargarIngresosMensuales());
                    reportViewer.ReportSource = rptIngresos;
                    Title = "Ingresos mensuales";
                    break;

                case TipoInforme.ReservasPorFecha:
                    var rptFechas = new crReservasFecha();
                    rptFechas.SetDataSource(_helper.CargarTodasLasReservas());
                    reportViewer.ReportSource = rptFechas;
                    Title = "Listado completo de reservas";
                    break;
            }

            reportViewer.Refresh();
        }
    }
}