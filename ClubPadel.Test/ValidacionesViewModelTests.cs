using ClubPadel.ViewModel;

namespace ClubPadel.Tests
{
    /// <summary>
    /// Tests unitarios para validaciones de los ViewModels.
    /// Verifican que la lógica de validación de campos funciona correctamente.
    /// </summary>
    [TestClass]
    public class ValidacionesViewModelTests
    {
        /// <summary>
        /// Verifica que el Dashboard carga sin errores.
        /// </summary>
        [TestMethod]
        public void DashboardViewModel_CargaCorrectamente()
        {
            var vm = new DashboardViewModel();

            Assert.IsTrue(vm.TotalSocios >= 0, "TotalSocios debe ser >= 0");
            Assert.IsTrue(vm.ReservasHoy >= 0, "ReservasHoy debe ser >= 0");
            Assert.IsTrue(vm.CuotasPendientes >= 0, "CuotasPendientes debe ser >= 0");
            Assert.IsTrue(vm.TotalInstalaciones >= 0, "TotalInstalaciones debe ser >= 0");
        }

        /// <summary>
        /// Verifica que el comando Guardar está deshabilitado cuando
        /// los campos obligatorios están vacíos.
        /// </summary>
        [TestMethod]
        public void SociosViewModel_GuardarDeshabilitadoSinDatos()
        {
            var vm = new SociosViewModel();

            // Sin datos el comando no debe poder ejecutarse
            Assert.IsFalse(vm.GuardarCommand.CanExecute(null),
                "Guardar no debe estar disponible si los campos están vacíos");
        }

        /// <summary>
        /// Verifica que el comando Guardar se habilita al rellenar
        /// los campos obligatorios.
        /// </summary>
        [TestMethod]
        public void SociosViewModel_GuardarHabilitadoConDatos()
        {
            var vm = new SociosViewModel();

            vm.Nombre = "Juan";
            vm.Apellidos = "García";
            vm.DNI = "12345678A";

            Assert.IsTrue(vm.GuardarCommand.CanExecute(null),
                "Guardar debe estar disponible con los campos obligatorios rellenos");
        }

        /// <summary>
        /// Verifica que NuevoCommand limpia todos los campos del formulario.
        /// </summary>
        [TestMethod]
        public void SociosViewModel_NuevoLimpiaFormulario()
        {
            var vm = new SociosViewModel();

            // Rellenamos datos
            vm.Nombre = "Juan";
            vm.Apellidos = "García";
            vm.DNI = "12345678A";

            // Ejecutamos Nuevo
            vm.NuevoCommand.Execute(null);

            Assert.AreEqual(string.Empty, vm.Nombre,
                "Nombre debe estar vacío tras Nuevo");
            Assert.AreEqual(string.Empty, vm.Apellidos,
                "Apellidos debe estar vacío tras Nuevo");
            Assert.AreEqual(string.Empty, vm.DNI,
                "DNI debe estar vacío tras Nuevo");
        }
    }
}