using ClubPadel.ViewModel.Command;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel principal de la aplicación.
    /// Gestiona la navegación entre las diferentes vistas del menú lateral.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        //Vista actualmente mostrada en el ContentControl
        private BaseViewModel _vistaActual;

        public BaseViewModel VistaActual
        {
            get => _vistaActual;
            set { _vistaActual = value; OnPropertyChanged(nameof(VistaActual)); }
        }

        //Propiedad para resaltar el botón activo del menú 
        private string _seccionActual;

        public string SeccionActual
        {
            get => _seccionActual;
            set { _seccionActual = value; OnPropertyChanged(nameof(SeccionActual)); }
        }

        //Comandos de navegación 
        public RelayCommand IrDashboardCommand { get; }
        public RelayCommand IrSociosCommand { get; }
        public RelayCommand IrInstalacionesCommand { get; }
        public RelayCommand IrReservasCommand { get; }
        public RelayCommand IrCuotasCommand { get; }
        public RelayCommand IrEmpleadosCommand { get; }
        public RelayCommand IrInformesCommand { get; }

        public MainViewModel()
        {
            IrDashboardCommand = new RelayCommand(() => NavegarA(new DashboardViewModel(), "Dashboard"));
            IrSociosCommand = new RelayCommand(() => NavegarA(new SociosViewModel(), "Socios"));
            IrInstalacionesCommand = new RelayCommand(() => NavegarA(new InstalacionesViewModel(), "Instalaciones"));
            IrReservasCommand = new RelayCommand(() => NavegarA(new ReservasViewModel(), "Reservas"));
            IrCuotasCommand = new RelayCommand(() => NavegarA(new CuotasViewModel(), "Cuotas"));
            IrEmpleadosCommand = new RelayCommand(() => NavegarA(new EmpleadosViewModel(), "Empleados"));
            IrInformesCommand = new RelayCommand(() => NavegarA(new InformesViewModel(), "Informes"));

            // Registrar el servicio de navegación para que otros ViewModels puedan usarlo
            NavigationService.NavegarA = (seccion) =>
            {
                switch (seccion)
                {
                    case "Socios": NavegarA(new SociosViewModel(), "Socios"); break;
                    case "Reservas": NavegarA(new ReservasViewModel(), "Reservas"); break;
                    case "Cuotas": NavegarA(new CuotasViewModel(), "Cuotas"); break;
                    case "Instalaciones": NavegarA(new InstalacionesViewModel(), "Instalaciones"); break;
                    case "Empleados": NavegarA(new EmpleadosViewModel(), "Empleados"); break;
                    case "Informes": NavegarA(new InformesViewModel(), "Informes"); break;
                }
            };

            NavegarA(new DashboardViewModel(), "Dashboard");
        }

        /// <summary>
        /// Cambia la vista activa y actualiza la sección del menú resaltada.
        /// </summary>
        private void NavegarA(BaseViewModel vista, string sec)
        {
            VistaActual = vista;
            SeccionActual = sec;
        }
    }
}
