using ClubPadel.Model;
using ClubPadel.Model.Repositorios;
using ClubPadel.ViewModel.Command;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel para la gestión completa de Instalaciones.
    /// Incluye CRUD, filtro de inactivas y búsqueda en tiempo real.
    /// </summary>
    public class InstalacionesViewModel : BaseViewModel
    {
        private readonly RepositorioInstalaciones _repo = new RepositorioInstalaciones();

        // Lista enlazada al DataGrid
        private ObservableCollection<Instalaciones> _listaInstalaciones;
        public ObservableCollection<Instalaciones> ListaInstalaciones
        {
            get => _listaInstalaciones;
            set { _listaInstalaciones = value; OnPropertyChanged(nameof(ListaInstalaciones)); }
        }

        // Lista completa sin filtrar
        private List<Instalaciones> _listaCompleta = new List<Instalaciones>();

        //Instalación seleccionada
        private Instalaciones _instalacionSeleccionada;
        public Instalaciones InstalacionSeleccionada
        {
            get => _instalacionSeleccionada;
            set
            {
                _instalacionSeleccionada = value;
                OnPropertyChanged(nameof(InstalacionSeleccionada));
                CargarFormulario(value);
            }
        }

        // Filtro inactivas
        private bool _mostrarInactivas;
        public bool MostrarInactivas
        {
            get => _mostrarInactivas;
            set
            {
                _mostrarInactivas = value;
                OnPropertyChanged(nameof(MostrarInactivas));
                CargarLista();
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
        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(nameof(Nombre)); }
        }

        private string _tipo;
        public string Tipo
        {
            get => _tipo;
            set { _tipo = value; OnPropertyChanged(nameof(Tipo)); }
        }

        private decimal _precioHora;
        public decimal PrecioHora
        {
            get => _precioHora;
            set { _precioHora = value; OnPropertyChanged(nameof(PrecioHora)); }
        }

        private bool _activa;
        public bool Activa
        {
            get => _activa;
            set { _activa = value; OnPropertyChanged(nameof(Activa)); }
        }

        public ObservableCollection<string> TiposInstalacion { get; } =
            new ObservableCollection<string> { "Pádel", "Tenis", "Gimnasio", "Squash", "Otro" };

        private bool _esEdicion;

        // Comandos
        public RelayCommand NuevoCommand { get; }
        public RelayCommand GuardarCommand { get; }
        public RelayCommand CancelarCommand { get; }
        public RelayCommand DesactivarCommand { get; }

        public InstalacionesViewModel()
        {
            NuevoCommand = new RelayCommand(EjecutarNuevo);
            GuardarCommand = new RelayCommand(EjecutarGuardar, PuedeGuardar);
            CancelarCommand = new RelayCommand(EjecutarCancelar);
            DesactivarCommand = new RelayCommand(EjecutarDesactivar,
                                    () => InstalacionSeleccionada != null);
            CargarLista();
        }

        /// <summary>
        /// Carga instalaciones según el filtro activo.
        /// </summary>
        private void CargarLista()
        {
            _listaCompleta = MostrarInactivas
                ? _repo.ObtenerTodasConInactivas()
                : _repo.ObtenerTodas();

            FiltrarLista();
        }

        /// <summary>
        /// Filtra instalaciones por nombre o tipo.
        /// </summary>
        private void FiltrarLista()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                ListaInstalaciones = new ObservableCollection<Instalaciones>(_listaCompleta);
                return;
            }

            var texto = TextoBusqueda.ToLower();
            var filtrados = _listaCompleta.Where(i =>
                (i.Nombre != null && i.Nombre.ToLower().Contains(texto)) ||
                (i.Tipo != null && i.Tipo.ToLower().Contains(texto)));

            ListaInstalaciones = new ObservableCollection<Instalaciones>(filtrados);
        }

        /// <summary>
        /// Rellena el formulario con la instalación seleccionada.
        /// </summary>
        /// <param name="instalacion">Instalación cuyos datos se cargan</param>
        private void CargarFormulario(Instalaciones instalacion)
        {
            if (instalacion == null) return;

            Nombre = instalacion.Nombre;
            Tipo = instalacion.Tipo;
            PrecioHora = instalacion.PrecioHora ?? 0;
            Activa = instalacion.Activa ?? true;
            _esEdicion = true;
        }

        /// <summary>
        /// Limpia el formulario para una nueva instalación.
        /// </summary>
        private void EjecutarNuevo()
        {
            InstalacionSeleccionada = null;
            Nombre = string.Empty;
            Tipo = string.Empty;
            PrecioHora = 0;
            Activa = true;
            _esEdicion = false;
        }

        /// <summary>
        /// Valida los campos obligatorios.
        /// </summary>
        /// <returns>True si el formulario es válido</returns>
        private bool PuedeGuardar() =>
            !string.IsNullOrWhiteSpace(Nombre) &&
            !string.IsNullOrWhiteSpace(Tipo) &&
            PrecioHora > 0;

        /// <summary>
        /// Inserta o actualiza la instalación.
        /// </summary>
        private void EjecutarGuardar()
        {
            var instalacion = new Instalaciones
            {
                Nombre = Nombre,
                Tipo = Tipo,
                PrecioHora = PrecioHora,
                Activa = Activa
            };

            if (_esEdicion && InstalacionSeleccionada != null)
            {
                instalacion.IdInstalacion = InstalacionSeleccionada.IdInstalacion;
                _repo.Actualizar(instalacion);
                MessageBox.Show("Instalación actualizada correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                _repo.Insertar(instalacion);
                MessageBox.Show("Instalación registrada correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }

            CargarLista();
            EjecutarNuevo();
        }

        /// <summary>
        /// Cancela la edición.
        /// </summary>
        private void EjecutarCancelar() => EjecutarNuevo();

        /// <summary>
        /// Desactiva la instalación solo si no tiene reservas futuras.
        /// </summary>
        private void EjecutarDesactivar()
        {
            if (InstalacionSeleccionada == null) return;

            if (_repo.TieneReservasFuturas(InstalacionSeleccionada.IdInstalacion))
            {
                MessageBox.Show(
                    $"No se puede desactivar '{InstalacionSeleccionada.Nombre}' " +
                    $"porque tiene reservas futuras pendientes.\n\n" +
                    $"Cancela primero las reservas asociadas.",
                    "Operación no permitida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Desactivar la instalación '{InstalacionSeleccionada.Nombre}'?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                _repo.Desactivar(InstalacionSeleccionada.IdInstalacion);
                CargarLista();
                EjecutarNuevo();
            }
        }
    }
}