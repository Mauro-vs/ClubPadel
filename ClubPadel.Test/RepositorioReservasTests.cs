using ClubPadel.Model.Repositorios;

namespace ClubPadel.Tests
{
    /// <summary>
    /// Tests unitarios para el repositorio de Reservas.
    /// </summary>
    [TestClass]
    public class RepositorioReservasTests
    {
        private RepositorioReservas? _repo;

        [TestInitialize]
        public void Inicializar()
        {
            _repo = new RepositorioReservas();
        }

        /// <summary>
        /// Verifica que ObtenerTodas no devuelve null.
        /// </summary>
        [TestMethod]
        public void ObtenerTodas_NoDevuelveNull()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            var reservas = _repo!.ObtenerTodas();

            Assert.IsNotNull(reservas, "La lista de reservas no debe ser null");
        }

        /// <summary>
        /// Verifica que el filtro por fecha devuelve solo
        /// reservas dentro del rango indicado.
        /// </summary>
        [TestMethod]
        public void ObtenerPorRangoFechas_DevuelveReservasDentroDelRango()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            var desde = new DateTime(2020, 1, 1);
            var hasta = DateTime.Today;

            var reservas = _repo!.ObtenerPorRangoFechas(desde, hasta);

            Assert.IsNotNull(reservas, "La lista no debe ser null");
            Assert.IsTrue(reservas.All(r => r.Fecha >= desde && r.Fecha <= hasta),
                "Todas las reservas deben estar dentro del rango de fechas");
        }

        /// <summary>
        /// Verifica que un rango de fechas inválido devuelve lista vacía.
        /// </summary>
        [TestMethod]
        public void ObtenerPorRangoFechas_RangoInvalidoDevuelveVacio()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            // Desde mayor que hasta → no debe devolver nada
            var desde = DateTime.Today;
            var hasta = DateTime.Today.AddDays(-30);

            var reservas = _repo.ObtenerPorRangoFechas(desde, hasta);

            Assert.AreEqual(0, reservas.Count,
                "Un rango inválido debe devolver lista vacía");
        }
    }
}