using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubPadel.ViewModel
{
    /// <summary>
    /// Clase base para todos los ViewModels del proyecto.
    /// Implementa INotifyPropertyChanged para notificar cambios a la vista automáticamente.
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Notifica a la vista que una propiedad ha cambiado su valor.
        /// Se llama desde el setter de cada propiedad enlazada.
        /// </summary>
        /// <param name="propertyName">Nombre de la propiedad que ha cambiado</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
