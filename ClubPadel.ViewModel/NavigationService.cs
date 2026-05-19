using System;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// Servicio estático de navegación.
    /// Permite a cualquier ViewModel solicitar un cambio de vista
    /// sin conocer directamente al MainViewModel.
    /// </summary>
    public static class NavigationService
    {
        /// <summary>
        /// Acción de navegación registrada por el MainViewModel.
        /// Recibe el nombre de la sección a la que navegar.
        /// </summary>
        public static Action<string> NavegarA { get; set; }
    }
}