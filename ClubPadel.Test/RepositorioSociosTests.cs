using ClubPadel.Model.Repositorios;

namespace ClubPadel.Tests
{
    /// <summary>
    /// Tests unitarios para el repositorio de Socios.
    /// Verifican que las operaciones de acceso a datos funcionan correctamente.
    /// </summary>
    [TestClass]
    public class RepositorioSociosTests
    {
        private RepositorioSocios? _repo;

        /// <summary>
        /// Se ejecuta antes de cada test. Inicializa el repositorio.
        /// </summary>
        [TestInitialize]
        public void Inicializar()
        {
            _repo = new RepositorioSocios();
        }

        /// <summary>
        /// Verifica que ObtenerTodos devuelve solo socios activos.
        /// </summary>
        [TestMethod]
        public void ObtenerTodos_DevuelveSoloActivos()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            var socios = _repo!.ObtenerTodos();

            Assert.IsNotNull(socios, "La lista no debe ser null");
            Assert.IsTrue(socios.All(s => s.Activo == true),
                "Todos los socios deben estar activos");
        }

        /// <summary>
        /// Verifica que ObtenerTodosConInactivos devuelve más registros que ObtenerTodos.
        /// </summary>
        [TestMethod]
        public void ObtenerTodosConInactivos_DevuelveMasQueActivos()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            var activos = _repo!.ObtenerTodos();
            var todos = _repo.ObtenerTodosConInactivos();

            Assert.IsTrue(todos.Count >= activos.Count,
                "El total con inactivos debe ser mayor o igual que solo activos");
        }

        /// <summary>
        /// Verifica que ObtenerPorId devuelve el socio correcto.
        /// </summary>
        [TestMethod]
        public void ObtenerPorId_DevuelveSocioCorrecto()
        {
            Assert.IsNotNull(_repo, "_repo no debe ser null");
            // Obtenemos el primer socio existente
            var primero = _repo!.ObtenerTodos().FirstOrDefault();

            if (primero == null)
            {
                Assert.Inconclusive("No hay socios en la base de datos para probar.");
                return;
            }

            var resultado = _repo.ObtenerPorId(primero.IdSocio);

            Assert.IsNotNull(resultado, "El socio debe existir");
            Assert.AreEqual(primero.IdSocio, resultado.IdSocio,
                "El ID debe coincidir");
            Assert.AreEqual(primero.Nombre, resultado.Nombre,
                "El nombre debe coincidir");
        }
    }
}