using ClubPadel.Model;
using ClubPadel.Model.Repositorios;
using ClubPadel.ViewModel.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel para la gestión completa de Reservas.
    /// Incluye CRUD, búsqueda, validación de cuotas al día
    /// y validación de solapamiento de horarios.
    /// </summary>
    public class ReservasViewModel : BaseViewModel
    {
        private readonly RepositorioReservas _repoReservas = new RepositorioReservas();
        private readonly RepositorioSocios _repoSocios = new RepositorioSocios();
        private readonly RepositorioInstalaciones _repoInstalaciones = new RepositorioInstalaciones();
        private readonly RepositorioEmpleados _repoEmpleados = new RepositorioEmpleados();

        // Lista enlazada al DataGrid
        private ObservableCollection<Reservas> _listaReservas;
        public ObservableCollection<Reservas> ListaReservas
        {
            get => _listaReservas;
            set { _listaReservas = value; OnPropertyChanged(nameof(ListaReservas)); }
        }

        // Lista completa sin filtrar
        private List<Reservas> _listaCompleta = new List<Reservas>();

        // Listas para ComboBoxes
        public ObservableCollection<Socios> ListaSocios { get; set; }
        public ObservableCollection<Instalaciones> ListaInstalaciones { get; set; }
        public ObservableCollection<Empleados> ListaEmpleados { get; set; }
        public ObservableCollection<string> ListaEstados { get; } =
            new ObservableCollection<string> { "Confirmada", "Cancelada", "Pendiente" };

        // Franjas horarias disponibles
        public ObservableCollection<string> FranjasHorarias { get; } =
            new ObservableCollection<string>
            {
                "08:00", "08:30", "09:00", "09:30", "10:00", "10:30",
                "11:00", "11:30", "12:00", "12:30", "13:00", "13:30",
                "14:00", "14:30", "15:00", "15:30", "16:00", "16:30",
                "17:00", "17:30", "18:00", "18:30", "19:00", "19:30",
                "20:00", "20:30", "21:00", "21:30", "22:00"
            };

        // Reserva seleccionada en el DataGrid
        private Reservas _reservaSeleccionada;
        public Reservas ReservaSeleccionada
        {
            get => _reservaSeleccionada;
            set
            {
                _reservaSeleccionada = value;
                OnPropertyChanged(nameof(ReservaSeleccionada));
                CargarFormulario(value);
            }
        }

        // Buscador
        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                _textoBusqueda = value;
                OnPropertyChanged(nameof(TextoBusqueda));
                FiltrarLista();
            }
        }

        // Campos del formulario
        private Socios _socioSeleccionado;
        public Socios SocioSeleccionado
        {
            get => _socioSeleccionado;
            set { _socioSeleccionado = value; OnPropertyChanged(nameof(SocioSeleccionado)); }
        }

        private Instalaciones _instalacionSeleccionada;
        public Instalaciones InstalacionSeleccionada
        {
            get => _instalacionSeleccionada;
            set { _instalacionSeleccionada = value; OnPropertyChanged(nameof(InstalacionSeleccionada)); }
        }

        private Empleados _empleadoSeleccionado;
        public Empleados EmpleadoSeleccionado
        {
            get => _empleadoSeleccionado;
            set { _empleadoSeleccionado = value; OnPropertyChanged(nameof(EmpleadoSeleccionado)); }
        }

        private DateTime _fecha = DateTime.Today;
        public DateTime Fecha
        {
            get => _fecha;
            set { _fecha = value; OnPropertyChanged(nameof(Fecha)); }
        }

        private string _horaInicio;
        public string HoraInicio
        {
            get => _horaInicio;
            set { _horaInicio = value; OnPropertyChanged(nameof(HoraInicio)); }
        }

        private string _horaFin;
        public string HoraFin
        {
            get => _horaFin;
            set { _horaFin = value; OnPropertyChanged(nameof(HoraFin)); }
        }

        private string _estado;
        public string Estado
        {
            get => _estado;
            set { _estado = value; OnPropertyChanged(nameof(Estado)); }
        }

        // Modo edición
        private bool _esEdicion;

        // Comandos
        public RelayCommand NuevoCommand { get; }
        public RelayCommand GuardarCommand { get; }
        public RelayCommand CancelarCommand { get; }
        public RelayCommand AnularCommand { get; }

        public ReservasViewModel()
        {
            NuevoCommand = new RelayCommand(EjecutarNuevo);
            GuardarCommand = new RelayCommand(EjecutarGuardar, PuedeGuardar);
            CancelarCommand = new RelayCommand(EjecutarCancelar);
            AnularCommand = new RelayCommand(EjecutarAnular,
                                () => ReservaSeleccionada != null &&
                                      ReservaSeleccionada.Estado != "Cancelada");
            CargarCombos();
            CargarLista();
        }

        // Métodos privados

        /// <summary>
        /// Carga los datos de los ComboBoxes del formulario.
        /// </summary>
        private void CargarCombos()
        {
            ListaSocios = new ObservableCollection<Socios>(_repoSocios.ObtenerTodos());
            ListaInstalaciones = new ObservableCollection<Instalaciones>(_repoInstalaciones.ObtenerTodas());
            ListaEmpleados = new ObservableCollection<Empleados>(_repoEmpleados.ObtenerTodos());
        }

        /// <summary>
        /// Carga todas las reservas y guarda la lista completa.
        /// </summary>
        private void CargarLista()
        {
            _listaCompleta = _repoReservas.ObtenerTodas();
            FiltrarLista();
        }

        /// <summary>
        /// Filtra reservas por nombre de socio, instalación o estado.
        /// </summary>
        private void FiltrarLista()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                ListaReservas = new ObservableCollection<Reservas>(_listaCompleta);
                return;
            }

            var texto = TextoBusqueda.ToLower();
            var filtrados = _listaCompleta.Where(r =>
                (r.Socios?.Nombre != null && r.Socios.Nombre.ToLower().Contains(texto)) ||
                (r.Socios?.Apellidos != null && r.Socios.Apellidos.ToLower().Contains(texto)) ||
                (r.Instalaciones?.Nombre != null && r.Instalaciones.Nombre.ToLower().Contains(texto)) ||
                (r.Estado != null && r.Estado.ToLower().Contains(texto)));

            ListaReservas = new ObservableCollection<Reservas>(filtrados);
        }

        /// <summary>
        /// Rellena el formulario con la reserva seleccionada.
        /// Formatea las horas al formato HH:mm para que coincidan
        /// con las franjas horarias del ComboBox.
        /// </summary>
        /// <param name="reserva">Reserva cuyos datos se cargan</param>
        private void CargarFormulario(Reservas reserva)
        {
            if (reserva == null) return;

            SocioSeleccionado = ListaSocios.FirstOrDefault(s => s.IdSocio == reserva.IdSocio);
            InstalacionSeleccionada = ListaInstalaciones.FirstOrDefault(i => i.IdInstalacion == reserva.IdInstalacion);
            EmpleadoSeleccionado = ListaEmpleados.FirstOrDefault(e => e.IdEmpleado == reserva.IdEmpleado);
            Fecha = reserva.Fecha ?? DateTime.Today;

            // Formatear horas al formato HH:mm para coincidir con FranjasHorarias
            HoraInicio = reserva.HoraInicio.HasValue
                ? $"{reserva.HoraInicio.Value.Hours:D2}:{reserva.HoraInicio.Value.Minutes:D2}"
                : null;
            HoraFin = reserva.HoraFin.HasValue
                ? $"{reserva.HoraFin.Value.Hours:D2}:{reserva.HoraFin.Value.Minutes:D2}"
                : null;

            Estado = reserva.Estado;
            _esEdicion = true;
        }

        /// <summary>
        /// Limpia el formulario para una nueva reserva.
        /// </summary>
        private void EjecutarNuevo()
        {
            ReservaSeleccionada = null;
            SocioSeleccionado = null;
            InstalacionSeleccionada = null;
            EmpleadoSeleccionado = null;
            Fecha = DateTime.Today;
            HoraInicio = null;
            HoraFin = null;
            Estado = "Confirmada";
            _esEdicion = false;
        }

        /// <summary>
        /// Valida que los campos obligatorios estén rellenos.
        /// </summary>
        /// <returns>True si el formulario es válido</returns>
        private bool PuedeGuardar() =>
            SocioSeleccionado != null &&
            InstalacionSeleccionada != null &&
            EmpleadoSeleccionado != null &&
            !string.IsNullOrWhiteSpace(HoraInicio) &&
            !string.IsNullOrWhiteSpace(HoraFin);

        /// <summary>
        /// Guarda la reserva verificando:
        /// 1. Que el socio tenga las cuotas al día.
        /// 2. Que la hora fin sea posterior a la hora inicio.
        /// 3. Que no exista otra reserva en la misma instalación y horario.
        /// </summary>
        private void EjecutarGuardar()
        {
            // Validación 1 — cuotas al día
            if (!_repoSocios.TieneCuotasAlDia(SocioSeleccionado.IdSocio))
            {
                MessageBox.Show(
                    $"El socio {SocioSeleccionado.Nombre} {SocioSeleccionado.Apellidos} " +
                    $"tiene cuotas pendientes de pago.\nNo se puede realizar la reserva.",
                    "Cuotas pendientes",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Parsear horas seleccionadas en los ComboBoxes
            if (!TimeSpan.TryParse(HoraInicio, out TimeSpan horaInicio) ||
                !TimeSpan.TryParse(HoraFin, out TimeSpan horaFin))
            {
                MessageBox.Show("Selecciona una hora de inicio y de fin válidas.",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Validación 2 — hora fin mayor que hora inicio
            if (horaFin <= horaInicio)
            {
                MessageBox.Show("La hora de fin debe ser posterior a la hora de inicio.",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Validación 3 — solapamiento con otra reserva
            int idExcluir = _esEdicion && ReservaSeleccionada != null
                ? ReservaSeleccionada.IdReserva
                : 0;

            if (_repoReservas.ExisteSolapamiento(
                    InstalacionSeleccionada.IdInstalacion,
                    Fecha, horaInicio, horaFin, idExcluir))
            {
                MessageBox.Show(
                    $"La instalación '{InstalacionSeleccionada.Nombre}' ya tiene " +
                    $"una reserva confirmada el {Fecha:dd/MM/yyyy} " +
                    $"entre las {HoraInicio} y las {HoraFin}.\n\n" +
                    $"Elige otro horario o instalación.",
                    "Horario ocupado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Todo correcto — guardar
            var reserva = new Reservas
            {
                IdSocio = SocioSeleccionado.IdSocio,
                IdInstalacion = InstalacionSeleccionada.IdInstalacion,
                IdEmpleado = EmpleadoSeleccionado.IdEmpleado,
                Fecha = Fecha,
                HoraInicio = horaInicio,
                HoraFin = horaFin,
                Estado = Estado
            };

            if (_esEdicion && ReservaSeleccionada != null)
            {
                reserva.IdReserva = ReservaSeleccionada.IdReserva;
                _repoReservas.Actualizar(reserva);
                MessageBox.Show("Reserva actualizada correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                _repoReservas.Insertar(reserva);
                MessageBox.Show("Reserva registrada correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }

            CargarLista();
            EjecutarNuevo();
        }

        /// <summary>
        /// Cancela la edición y limpia el formulario.
        /// </summary>
        private void EjecutarCancelar() => EjecutarNuevo();

        /// <summary>
        /// Cambia el estado de la reserva a Cancelada.
        /// </summary>
        private void EjecutarAnular()
        {
            if (ReservaSeleccionada == null) return;

            var resultado = MessageBox.Show(
                "¿Anular esta reserva?",
                "Confirmar anulación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                _repoReservas.Cancelar(ReservaSeleccionada.IdReserva);
                CargarLista();
                EjecutarNuevo();
            }
        }
    }
}