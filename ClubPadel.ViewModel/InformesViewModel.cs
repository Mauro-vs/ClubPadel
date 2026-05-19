using ClubPadel.ViewModel.Command;
using System;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel para la pantalla de Informes.
    /// Gestiona los comandos para lanzar cada uno de los 4 informes.
    /// </summary>
    public class InformesViewModel : BaseViewModel
    {
        // Comandos
        public RelayCommand InformeSociosCommand { get; }
        public RelayCommand InformeReservasCommand { get; }
        public RelayCommand InformeIngresosCommand { get; }
        public RelayCommand InformeFechasCommand { get; }

        public InformesViewModel()
        {
            InformeSociosCommand = new RelayCommand(AbrirInformeSocios);
            InformeReservasCommand = new RelayCommand(AbrirInformeReservas);
            InformeIngresosCommand = new RelayCommand(AbrirInformeIngresos);
            InformeFechasCommand = new RelayCommand(AbrirInformeReservasFecha);
        }

        // Eventos para que la View abra el visor
        public event Action<TipoInforme, DateTime?, DateTime?> AbrirVisor;

        /// <summary>Solicita abrir el informe de socios activos.</summary>
        private void AbrirInformeSocios() =>
            AbrirVisor?.Invoke(TipoInforme.Socios, null, null);

        /// <summary>Solicita abrir el informe de reservas por instalación.</summary>
        private void AbrirInformeReservas() =>
            AbrirVisor?.Invoke(TipoInforme.ReservasPorInstalacion, null, null);

        /// <summary>Solicita abrir el informe de ingresos mensuales.</summary>
        private void AbrirInformeIngresos() =>
            AbrirVisor?.Invoke(TipoInforme.IngresosMensuales, null, null);

        /// <summary>Solicita abrir el informe de listado completo de reservas.</summary>
        private void AbrirInformeReservasFecha() =>
            AbrirVisor?.Invoke(TipoInforme.ReservasPorFecha, null, null);
    }

    /// <summary>Enumera los tipos de informe disponibles.</summary>
    public enum TipoInforme
    {
        Socios,
        ReservasPorInstalacion,
        IngresosMensuales,
        ReservasPorFecha
    }
}