using ClubPadel.Model;
using ClubPadel.Model.Repositorios;

namespace ClubPadel.Tests
{
    /// <summary>
    /// Test de integración para el flujo completo de creación de una reserva.
    /// Verifica que todos los repositorios interactúan correctamente
    /// y que los datos se persisten en la base de datos.
    /// </summary>
    [TestClass]
    public class IntegracionReservasTests
    {
        private RepositorioReservas? _repoReservas;
        private RepositorioSocios? _repoSocios;
        private RepositorioInstalaciones? _repoInstalaciones;
        private RepositorioEmpleados? _repoEmpleados;

        [TestInitialize]
        public void Inicializar()
        {
            _repoReservas = new RepositorioReservas();
            _repoSocios = new RepositorioSocios();
            _repoInstalaciones = new RepositorioInstalaciones();
            _repoEmpleados = new RepositorioEmpleados();
        }

        /// <summary>
        /// Test de integración completo:
        /// 1. Obtiene un socio, instalación y empleado existentes.
        /// 2. Crea una reserva relacionando los tres.
        /// 3. Verifica que la reserva se guardó correctamente.
        /// 4. Limpia los datos creados al finalizar.
        /// </summary>
        [TestMethod]
        public void CrearReserva_FlujoCompleto_SeGuardaCorrectamente()
        {
            // Arrange
            if (_repoSocios == null || _repoInstalaciones == null || _repoEmpleados == null || _repoReservas == null)
            {
                Assert.Inconclusive("Los repositorios no han sido inicializados correctamente.");
                return;
            }

            var socio = _repoSocios.ObtenerTodos().FirstOrDefault();
            var instalacion = _repoInstalaciones.ObtenerTodas().FirstOrDefault();
            var empleado = _repoEmpleados.ObtenerTodos().FirstOrDefault();

            if (socio == null || instalacion == null || empleado == null)
            {
                Assert.Inconclusive(
                    "Se necesitan datos en Socios, Instalaciones y Empleados para este test.");
                return;
            }

            var fechaTest = DateTime.Today.AddDays(30);

            var reserva = new Reservas
            {
                IdSocio = socio.IdSocio,
                IdInstalacion = instalacion.IdInstalacion,
                IdEmpleado = empleado.IdEmpleado,
                Fecha = fechaTest,
                HoraInicio = new TimeSpan(10, 0, 0),
                HoraFin = new TimeSpan(11, 0, 0),
                Estado = "Confirmada"
            };

            // Act
            _repoReservas.Insertar(reserva);

            // Assert
            var reservasGuardadas = _repoReservas.ObtenerPorFecha(fechaTest);
            var reservaCreada = reservasGuardadas.FirstOrDefault(r =>
                r.IdSocio == socio.IdSocio &&
                r.IdInstalacion == instalacion.IdInstalacion &&
                r.Estado == "Confirmada");

            Assert.IsNotNull(reservaCreada,
                "La reserva debe haberse guardado en la base de datos");
            Assert.AreEqual(new TimeSpan(10, 0, 0), reservaCreada.HoraInicio,
                "La hora de inicio debe coincidir");
            Assert.AreEqual(new TimeSpan(11, 0, 0), reservaCreada.HoraFin,
                "La hora de fin debe coincidir");

            // Cleanup — cancelamos la reserva de prueba
            _repoReservas.Cancelar(reservaCreada.IdReserva);
        }
    }
}