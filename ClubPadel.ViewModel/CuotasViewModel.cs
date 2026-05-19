using ClubPadel.Model;
using ClubPadel.Model.Repositorios;
using ClubPadel.ViewModel.Command;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// ViewModel para la gestión de Cuotas mensuales.
    /// Permite ver, crear, marcar como pagadas y generar cuotas automáticamente
    /// basándose en las reservas realizadas y el precio/hora de cada instalación.
    /// </summary>
    public class CuotasViewModel : BaseViewModel
    {
        private readonly RepositorioCuotas _repoCuotas = new RepositorioCuotas();
        private readonly RepositorioSocios _repoSocios = new RepositorioSocios();

        // Lista enlazada al DataGrid 
        private ObservableCollection<Cuotas> _listaCuotas;
        public ObservableCollection<Cuotas> ListaCuotas
        {
            get => _listaCuotas;
            set { _listaCuotas = value; OnPropertyChanged(nameof(ListaCuotas)); }
        }

        // Lista socios para el ComboBox 
        public ObservableCollection<Socios> ListaSocios { get; set; }

        // Lista de meses para ComboBoxes 
        public ObservableCollection<MesItem> ListaMeses { get; } =
            new ObservableCollection<MesItem>
            {
                new MesItem { Numero = 1,  Nombre = "Enero" },
                new MesItem { Numero = 2,  Nombre = "Febrero" },
                new MesItem { Numero = 3,  Nombre = "Marzo" },
                new MesItem { Numero = 4,  Nombre = "Abril" },
                new MesItem { Numero = 5,  Nombre = "Mayo" },
                new MesItem { Numero = 6,  Nombre = "Junio" },
                new MesItem { Numero = 7,  Nombre = "Julio" },
                new MesItem { Numero = 8,  Nombre = "Agosto" },
                new MesItem { Numero = 9,  Nombre = "Septiembre" },
                new MesItem { Numero = 10, Nombre = "Octubre" },
                new MesItem { Numero = 11, Nombre = "Noviembre" },
                new MesItem { Numero = 12, Nombre = "Diciembre" }
            };

        // Cuota seleccionada en el DataGrid 
        private Cuotas _cuotaSeleccionada;
        public Cuotas CuotaSeleccionada
        {
            get => _cuotaSeleccionada;
            set
            {
                _cuotaSeleccionada = value;
                OnPropertyChanged(nameof(CuotaSeleccionada));
                CargarFormulario(value);
            }
        }

        // Filtro pendientes 
        private bool _soloMostrarPendientes;
        public bool SoloMostrarPendientes
        {
            get => _soloMostrarPendientes;
            set
            {
                _soloMostrarPendientes = value;
                OnPropertyChanged(nameof(SoloMostrarPendientes));
                CargarLista();
            }
        }

        // Campos del formulario
        private Socios _socioSeleccionado;
        public Socios SocioSeleccionado
        {
            get => _socioSeleccionado;
            set { _socioSeleccionado = value; OnPropertyChanged(nameof(SocioSeleccionado)); }
        }

        private int _mes;
        public int Mes
        {
            get => _mes;
            set { _mes = value; OnPropertyChanged(nameof(Mes)); }
        }

        private int _anyo = DateTime.Now.Year;
        public int Anyo
        {
            get => _anyo;
            set { _anyo = value; OnPropertyChanged(nameof(Anyo)); }
        }

        private decimal _importe;
        public decimal Importe
        {
            get => _importe;
            set { _importe = value; OnPropertyChanged(nameof(Importe)); }
        }

        // Propiedades para la generación masiva
        private int _mesGenerar = DateTime.Now.Month;
        public int MesGenerar
        {
            get => _mesGenerar;
            set { _mesGenerar = value; OnPropertyChanged(nameof(MesGenerar)); }
        }

        private int _anyoGenerar = DateTime.Now.Year;
        public int AnyoGenerar
        {
            get => _anyoGenerar;
            set { _anyoGenerar = value; OnPropertyChanged(nameof(AnyoGenerar)); }
        }

        // Modo edición
        private bool _esEdicion;

        // Comandos 
        public RelayCommand NuevoCommand { get; }
        public RelayCommand GuardarCommand { get; }
        public RelayCommand CancelarCommand { get; }
        public RelayCommand MarcarPagadaCommand { get; }
        public RelayCommand EliminarCommand { get; }
        public RelayCommand GenerarCuotasCommand { get; }

        public CuotasViewModel()
        {
            NuevoCommand = new RelayCommand(EjecutarNuevo);
            GuardarCommand = new RelayCommand(EjecutarGuardar, PuedeGuardar);
            CancelarCommand = new RelayCommand(EjecutarCancelar);
            MarcarPagadaCommand = new RelayCommand(EjecutarMarcarPagada,
                                      () => CuotaSeleccionada != null &&
                                            CuotaSeleccionada.Pagado == false);
            EliminarCommand = new RelayCommand(EjecutarEliminar,
                                      () => CuotaSeleccionada != null &&
                                            CuotaSeleccionada.Pagado == false);
            GenerarCuotasCommand = new RelayCommand(EjecutarGenerarCuotas,
                                       PuedeGenerarCuotas);

            ListaSocios = new ObservableCollection<Socios>(_repoSocios.ObtenerTodos());
            CargarLista();
        }

        // Métodos privados

        /// <summary>
        /// Carga las cuotas según el filtro activo.
        /// </summary>
        private void CargarLista()
        {
            var lista = SoloMostrarPendientes
                ? _repoCuotas.ObtenerPendientes()
                : _repoCuotas.ObtenerTodas();

            ListaCuotas = new ObservableCollection<Cuotas>(lista);
        }

        /// <summary>
        /// Rellena el formulario con la cuota seleccionada.
        /// </summary>
        /// <param name="cuota">Cuota cuyos datos se cargan en el formulario</param>
        private void CargarFormulario(Cuotas cuota)
        {
            if (cuota == null) return;

            SocioSeleccionado = ListaSocios.FirstOrDefault(s => s.IdSocio == cuota.IdSocio);
            Mes = cuota.Mes ?? 1;
            Anyo = cuota.Año ?? DateTime.Now.Year;
            Importe = cuota.Importe ?? 0;
            _esEdicion = true;
        }

        /// <summary>
        /// Limpia el formulario para una nueva cuota.
        /// </summary>
        private void EjecutarNuevo()
        {
            CuotaSeleccionada = null;
            SocioSeleccionado = null;
            Mes = DateTime.Now.Month;
            Anyo = DateTime.Now.Year;
            Importe = 0;
            _esEdicion = false;
        }

        /// <summary>
        /// Valida los campos obligatorios del formulario de cuota manual.
        /// </summary>
        /// <returns>True si el formulario es válido</returns>
        private bool PuedeGuardar() =>
            SocioSeleccionado != null &&
            Mes >= 1 && Mes <= 12 &&
            Anyo > 2000 &&
            Importe > 0;

        /// <summary>
        /// Inserta una nueva cuota manual.
        /// </summary>
        private void EjecutarGuardar()
        {
            if (_esEdicion)
            {
                MessageBox.Show("Las cuotas ya registradas no se pueden modificar.",
                                "Aviso", MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            var cuota = new Cuotas
            {
                IdSocio = SocioSeleccionado.IdSocio,
                Mes = Mes,
                Año = Anyo,
                Importe = Importe,
                Pagado = false
            };

            _repoCuotas.Insertar(cuota);
            MessageBox.Show("Cuota registrada correctamente.",
                            "Éxito", MessageBoxButton.OK,
                            MessageBoxImage.Information);
            CargarLista();
            EjecutarNuevo();
        }

        /// <summary>
        /// Cancela la edición.
        /// </summary>
        private void EjecutarCancelar() => EjecutarNuevo();

        /// <summary>
        /// Marca la cuota seleccionada como pagada.
        /// </summary>
        private void EjecutarMarcarPagada()
        {
            if (CuotaSeleccionada == null) return;

            var resultado = MessageBox.Show(
                $"¿Marcar como pagada la cuota de " +
                $"{CuotaSeleccionada.Socios?.Nombre} — " +
                $"Mes {CuotaSeleccionada.Mes}/{CuotaSeleccionada.Año}?",
                "Confirmar pago",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _repoCuotas.MarcarComoPagada(CuotaSeleccionada.IdCuota);
                MessageBox.Show("Cuota marcada como pagada.",
                                "Éxito", MessageBoxButton.OK,
                                MessageBoxImage.Information);
                CargarLista();
                EjecutarNuevo();
            }
        }

        /// <summary>
        /// Elimina una cuota pendiente.
        /// </summary>
        private void EjecutarEliminar()
        {
            if (CuotaSeleccionada == null) return;

            var resultado = MessageBox.Show(
                "¿Eliminar esta cuota? Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                _repoCuotas.Eliminar(CuotaSeleccionada.IdCuota);
                CargarLista();
                EjecutarNuevo();
            }
        }

        /// <summary>
        /// Valida que los datos para la generación masiva sean correctos.
        /// </summary>
        /// <returns>True si se puede generar</returns>
        private bool PuedeGenerarCuotas() =>
            MesGenerar >= 1 && MesGenerar <= 12 &&
            AnyoGenerar > 2000;

        /// <summary>
        /// Genera las cuotas del mes calculando el importe de cada socio
        /// según sus reservas y el precio/hora de cada instalación.
        /// </summary>
        private void EjecutarGenerarCuotas()
        {
            var nombreMes = new System.Globalization.CultureInfo("es-ES")
                                .DateTimeFormat.GetMonthName(MesGenerar);

            var confirmacion = MessageBox.Show(
                $"¿Generar cuotas de {nombreMes} {AnyoGenerar}?\n\n" +
                $"El importe de cada socio se calculará automáticamente\n" +
                $"según sus reservas del mes y el precio/hora de cada instalación.\n\n" +
                $"Solo se crearán cuotas para socios con reservas ese mes\n" +
                $"y que no tengan cuota ya generada.",
                "Confirmar generación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion != MessageBoxResult.Yes) return;

            int generadas = _repoCuotas.GenerarCuotasMensuales(MesGenerar, AnyoGenerar);

            MessageBox.Show(
                generadas > 0
                    ? $"Se han generado {generadas} cuota(s) correctamente.\n\n" +
                      $"El importe de cada una refleja el uso real de las instalaciones."
                    : "No se han generado cuotas nuevas.\n\n" +
                      "Posibles motivos:\n" +
                      "• No hay reservas confirmadas ese mes\n" +
                      "• Todos los socios ya tienen cuota generada",
                "Generación completada",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            CargarLista();
        }
    }

    /// <summary>
    /// Clase auxiliar para mostrar nombres de meses en los ComboBoxes.
    /// </summary>
    public class MesItem
    {
        /// <summary>
        /// Número del mes (1-12)
        /// </summary>
        public int Numero { get; set; }

        /// <summary>
        /// Nombre del mes en español
        /// </summary>
        public string Nombre { get; set; }
    }
}