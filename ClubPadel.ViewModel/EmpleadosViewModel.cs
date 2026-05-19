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
    /// ViewModel para la gestión completa de Empleados.
    /// Incluye CRUD y búsqueda en tiempo real.
    /// </summary>
    public class EmpleadosViewModel : BaseViewModel
    {
        private readonly RepositorioEmpleados _repo = new RepositorioEmpleados();

        // Lista enlazada al DataGrid
        private ObservableCollection<Empleados> _listaEmpleados;
        public ObservableCollection<Empleados> ListaEmpleados
        {
            get => _listaEmpleados;
            set { _listaEmpleados = value; OnPropertyChanged(nameof(ListaEmpleados)); }
        }

        // Lista completa sin filtrar
        private List<Empleados> _listaCompleta = new List<Empleados>();

        // Empleado seleccionado
        private Empleados _empleadoSeleccionado;
        public Empleados EmpleadoSeleccionado
        {
            get => _empleadoSeleccionado;
            set
            {
                _empleadoSeleccionado = value;
                OnPropertyChanged(nameof(EmpleadoSeleccionado));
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

        // Lista de roles
        public ObservableCollection<string> ListaRoles { get; } =
            new ObservableCollection<string> { "Administrador", "Recepcionista", "Monitor" };

        // Campos del formulario 
        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(nameof(Nombre)); }
        }

        private string _usuario;
        public string Usuario
        {
            get => _usuario;
            set { _usuario = value; OnPropertyChanged(nameof(Usuario)); }
        }

        private string _rol;
        public string Rol
        {
            get => _rol;
            set { _rol = value; OnPropertyChanged(nameof(Rol)); }
        }

        private bool _activo;
        public bool Activo
        {
            get => _activo;
            set { _activo = value; OnPropertyChanged(nameof(Activo)); }
        }

        private bool _esEdicion;

        // Comandos
        public RelayCommand NuevoCommand { get; }
        public RelayCommand GuardarCommand { get; }
        public RelayCommand CancelarCommand { get; }
        public RelayCommand DesactivarCommand { get; }

        public EmpleadosViewModel()
        {
            NuevoCommand = new RelayCommand(EjecutarNuevo);
            GuardarCommand = new RelayCommand(EjecutarGuardar, PuedeGuardar);
            CancelarCommand = new RelayCommand(EjecutarCancelar);
            DesactivarCommand = new RelayCommand(EjecutarDesactivar,
                                    () => EmpleadoSeleccionado != null);
            CargarLista();
        }

        /// <summary>
        /// Carga todos los empleados activos.
        /// </summary>
        private void CargarLista()
        {
            _listaCompleta = _repo.ObtenerTodos();
            FiltrarLista();
        }

        /// <summary>
        /// Filtra empleados por nombre, usuario o rol.
        /// </summary>
        private void FiltrarLista()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                ListaEmpleados = new ObservableCollection<Empleados>(_listaCompleta);
                return;
            }

            var texto = TextoBusqueda.ToLower();
            var filtrados = _listaCompleta.Where(e =>
                (e.Nombre != null && e.Nombre.ToLower().Contains(texto)) ||
                (e.Usuario != null && e.Usuario.ToLower().Contains(texto)) ||
                (e.Rol != null && e.Rol.ToLower().Contains(texto)));

            ListaEmpleados = new ObservableCollection<Empleados>(filtrados);
        }

        /// <summary>
        /// Rellena el formulario con el empleado seleccionado.
        /// </summary>
        /// <param name="empleado">Empleado cuyos datos se cargan</param>
        private void CargarFormulario(Empleados empleado)
        {
            if (empleado == null) return;

            Nombre = empleado.Nombre;
            Usuario = empleado.Usuario;
            Rol = empleado.Rol;
            Activo = empleado.Activo ?? true;
            _esEdicion = true;
        }

        /// <summary>
        /// Limpia el formulario para un nuevo empleado.
        /// </summary>
        private void EjecutarNuevo()
        {
            EmpleadoSeleccionado = null;
            Nombre = string.Empty;
            Usuario = string.Empty;
            Rol = string.Empty;
            Activo = true;
            _esEdicion = false;
        }

        /// <summary>
        /// Valida los campos obligatorios.
        /// </summary>
        /// <returns>True si el formulario es válido</returns>
        private bool PuedeGuardar() =>
            !string.IsNullOrWhiteSpace(Nombre) &&
            !string.IsNullOrWhiteSpace(Usuario) &&
            !string.IsNullOrWhiteSpace(Rol);

        /// <summary>
        /// Inserta o actualiza el empleado.
        /// </summary>
        private void EjecutarGuardar()
        {
            var empleado = new Empleados
            {
                Nombre = Nombre,
                Usuario = Usuario,
                Rol = Rol,
                Activo = Activo
            };

            if (_esEdicion && EmpleadoSeleccionado != null)
            {
                empleado.IdEmpleado = EmpleadoSeleccionado.IdEmpleado;
                _repo.Actualizar(empleado);
                MessageBox.Show("Empleado actualizado correctamente.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                _repo.Insertar(empleado);
                MessageBox.Show("Empleado registrado correctamente.",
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
        /// Da de baja lógica al empleado seleccionado.
        /// </summary>
        private void EjecutarDesactivar()
        {
            if (EmpleadoSeleccionado == null) return;

            var resultado = MessageBox.Show(
                $"¿Dar de baja al empleado '{EmpleadoSeleccionado.Nombre}'?",
                "Confirmar baja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                _repo.Desactivar(EmpleadoSeleccionado.IdEmpleado);
                CargarLista();
                EjecutarNuevo();
            }
        }
    }
}