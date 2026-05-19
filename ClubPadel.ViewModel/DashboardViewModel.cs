using ClubPadel.Model;
using ClubPadel.ViewModel.Command;
using System.Linq;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel para el Dashboard principal.
    /// Carga contadores resumen y gestiona los accesos rápidos de navegación.
    /// </summary>
    public class DashboardViewModel : BaseViewModel
    {
        // Contadores
        private int _totalSocios;
        public int TotalSocios
        {
            get => _totalSocios;
            set { _totalSocios = value; OnPropertyChanged(nameof(TotalSocios)); }
        }

        private int _reservasHoy;
        public int ReservasHoy
        {
            get => _reservasHoy;
            set { _reservasHoy = value; OnPropertyChanged(nameof(ReservasHoy)); }
        }

        private int _cuotasPendientes;
        public int CuotasPendientes
        {
            get => _cuotasPendientes;
            set { _cuotasPendientes = value; OnPropertyChanged(nameof(CuotasPendientes)); }
        }

        private int _totalInstalaciones;
        public int TotalInstalaciones
        {
            get => _totalInstalaciones;
            set { _totalInstalaciones = value; OnPropertyChanged(nameof(TotalInstalaciones)); }
        }

        // Comandos de acceso rápido
        public RelayCommand IrReservasCommand { get; }
        public RelayCommand IrSociosCommand { get; }
        public RelayCommand IrCuotasCommand { get; }

        public DashboardViewModel()
        {
            IrReservasCommand = new RelayCommand(() =>
                NavigationService.NavegarA?.Invoke("Reservas"));
            IrSociosCommand = new RelayCommand(() =>
                NavigationService.NavegarA?.Invoke("Socios"));
            IrCuotasCommand = new RelayCommand(() =>
                NavigationService.NavegarA?.Invoke("Cuotas"));

            CargarDatos();
        }

        /// <summary>
        /// Consulta la base de datos y rellena los contadores del Dashboard.
        /// </summary>
        private void CargarDatos()
        {
            using (var db = new ClubPadelEntities())
            {
                var hoy = System.DateTime.Today;

                TotalSocios = db.Socios.Count(s => s.Activo == true);
                ReservasHoy = db.Reservas.Count(r => r.Fecha == hoy);
                CuotasPendientes = db.Cuotas.Count(c => c.Pagado == false);
                TotalInstalaciones = db.Instalaciones.Count(i => i.Activa == true);
            }
        }
    }
}