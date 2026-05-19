using System;
using System.Windows.Input;

namespace ClubPadel.ViewModel.Command
{
    /// <summary>
    /// Implementación de ICommand para usar en los ViewModels.
    /// Permite enlazar botones de la vista con métodos del ViewModel
    /// sin usar eventos en el code-behind (patrón MVVM).
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        /// <summary>
        /// Constructor del comando.
        /// </summary>
        /// <param name="execute">Acción que se ejecuta al invocar el comando</param>
        /// <param name="canExecute">Función opcional que indica si el comando está disponible</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Indica si el comando puede ejecutarse.
        /// WPF lo usa para habilitar o deshabilitar el control enlazado.
        /// </summary>
        public bool CanExecute(object parameter) =>
            _canExecute == null || _canExecute();

        /// <summary>Ejecuta la acción del comando.</summary>
        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}