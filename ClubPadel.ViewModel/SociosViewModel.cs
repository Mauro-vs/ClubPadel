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
    /// ViewModel para la gestión completa de Socios.
    /// Maneja el DataGrid, el formulario y las operaciones CRUD.
    /// </summary>
    public class SociosViewModel : BaseViewModel
    {
        private readonly RepositorioSocios _repo = new RepositorioSocios();

        //Lista de socios
        private ObservableCollection<Socios> _listaSocios;
        public ObservableCollection<Socios> ListaSocios
        {
            get => _listaSocios;
            set { _listaSocios = value; OnPropertyChanged(nameof(ListaSocios)); }
        }

        //Socio seleccionado
        private Socios _socioSeleccionado;
        public Socios SocioSeleccionado
        {
            get => _socioSeleccionado;
            set
            {
                _socioSeleccionado = value;
                OnPropertyChanged(nameof(SocioSeleccionado));
                CargarFormulario(value);
            }
        }

        //Campos del formulario 
        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(nameof(Nombre)); }
        }

        private string _apellidos;
        public string Apellidos
        {
            get => _apellidos;
            set { _apellidos = value; OnPropertyChanged(nameof(Apellidos)); }
        }

        private string _dni;
        public string DNI
        {
            get => _dni;
            set { _dni = value; OnPropertyChanged(nameof(DNI)); }
        }

        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set { _telefono = value; OnPropertyChanged(nameof(Telefono)); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        private bool _activo;
        public bool Activo
        {
            get => _activo;
            set { _activo = value; OnPropertyChanged(nameof(Activo)); }
        }

        // Texto de búsqueda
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

        // Lista completa sin filtrar
        private List<Socios> _listaSociosCompleta = new List<Socios>();

        // Filtro para mostrar socios inactivos
        private bool _mostrarInactivos;
        public bool MostrarInactivos
        {
            get => _mostrarInactivos;
            set
            {
                _mostrarInactivos = value;
                OnPropertyChanged(nameof(MostrarInactivos));
                CargarLista();
            }
        }

        //Editar
        private bool _esEdicion;

        //Comandos
        public RelayCommand NuevoCommand { get; }
        public RelayCommand GuardarCommand { get; }
        public RelayCommand CancelarCommand { get; }
        public RelayCommand DesactivarCommand { get; }

        public SociosViewModel()
        {
            NuevoCommand = new RelayCommand(EjecutarNuevo);
            GuardarCommand = new RelayCommand(EjecutarGuardar, PuedeGuardar);
            CancelarCommand = new RelayCommand(EjecutarCancelar);
            DesactivarCommand = new RelayCommand(EjecutarDesactivar,
                                    () => SocioSeleccionado != null);

            CargarLista();
        }

        //Métodos

        /// <summary>
        /// Carga socios según el filtro activo y guarda la lista completa.
        /// </summary>
        private void CargarLista()
        {
            _listaSociosCompleta = MostrarInactivos
                ? _repo.ObtenerTodosConInactivos()
                : _repo.ObtenerTodos();

            FiltrarLista();
        }

        /// <summary>
        /// Filtra la lista de socios según el texto de búsqueda.
        /// Busca en nombre, apellidos y DNI simultáneamente.
        /// </summary>
        private void FiltrarLista()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                ListaSocios = new ObservableCollection<Socios>(_listaSociosCompleta);
                return;
            }

            var texto = TextoBusqueda.ToLower();
            var filtrados = _listaSociosCompleta.Where(s =>
                (s.Nombre != null && s.Nombre.ToLower().Contains(texto)) ||
                (s.Apellidos != null && s.Apellidos.ToLower().Contains(texto)) ||
                (s.DNI != null && s.DNI.ToLower().Contains(texto)) ||
                (s.Email != null && s.Email.ToLower().Contains(texto)));

            ListaSocios = new ObservableCollection<Socios>(filtrados);
        }

        /// <summary>
        /// Rellena el formulario con los datos del socio seleccionado.
        /// </summary>
        private void CargarFormulario(Socios socio)
        {
            if (socio == null) return;

            Nombre = socio.Nombre;
            Apellidos = socio.Apellidos;
            DNI = socio.DNI;
            Telefono = socio.Telefono;
            Email = socio.Email;
            Activo = socio.Activo ?? true;
            _esEdicion = true;
        }

        /// <summary>
        /// Limpia el formulario para insertar un nuevo socio.
        /// </summary>
        private void EjecutarNuevo()
        {
            SocioSeleccionado = null;
            Nombre = string.Empty;
            Apellidos = string.Empty;
            DNI = string.Empty;
            Telefono = string.Empty;
            Email = string.Empty;
            Activo = true;
            _esEdicion = false;
        }

        /// <summary>
        /// Valida que los campos obligatorios estén rellenos.
        /// </summary>
        private bool PuedeGuardar() =>
            !string.IsNullOrWhiteSpace(Nombre) &&
            !string.IsNullOrWhiteSpace(Apellidos) &&
            !string.IsNullOrWhiteSpace(DNI);

        /// <summary>
        /// Inserta o actualiza el socio según el modo actual.
        /// </summary>
        private void EjecutarGuardar()
        {
            var socio = new Socios
            {
                Nombre = Nombre,
                Apellidos = Apellidos,
                DNI = DNI,
                Telefono = Telefono,
                Email = Email,
                Activo = Activo
            };

            if (_esEdicion && SocioSeleccionado != null)
            {
                socio.IdSocio = SocioSeleccionado.IdSocio;
                socio.FechaAlta = SocioSeleccionado.FechaAlta;
                _repo.Actualizar(socio);
                MessageBox.Show("Socio actualizado correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                _repo.Insertar(socio);
                MessageBox.Show("Socio registrado correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }

            CargarLista();
            EjecutarNuevo();
        }

        /// <summary>
        /// Cancela la edición y limpia el formulario.
        /// </summary>
        private void EjecutarCancelar()
        {
            EjecutarNuevo();
        }

        /// <summary>
        /// Da de baja lógica al socio solo si no tiene reservas futuras.
        /// </summary>
        private void EjecutarDesactivar()
        {
            if (SocioSeleccionado == null) return;

            // Comprobar reservas futuras antes de dar de baja
            if (_repo.TieneReservasFuturas(SocioSeleccionado.IdSocio))
            {
                MessageBox.Show(
                    $"No se puede dar de baja a {SocioSeleccionado.Nombre} " +
                    $"{SocioSeleccionado.Apellidos} porque tiene reservas " +
                    $"futuras pendientes.\n\nCancela primero sus reservas.",
                    "Operación no permitida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Dar de baja a {SocioSeleccionado.Nombre} " +
                $"{SocioSeleccionado.Apellidos}?",
                "Confirmar baja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                _repo.Desactivar(SocioSeleccionado.IdSocio);
                CargarLista();
                EjecutarNuevo();
            }
        }
    }
}
