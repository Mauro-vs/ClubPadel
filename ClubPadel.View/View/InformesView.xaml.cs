using ClubPadel.View.Informes;
using ClubPadel.ViewModel;
using System.Windows.Controls;

namespace ClubPadel.View.View
{
    public partial class InformesView : UserControl
    {
        public InformesView()
        {
            InitializeComponent();

            // Suscribirse al evento cuando el DataContext esté listo
            DataContextChanged += (s, e) =>
            {
                if (DataContext is InformesViewModel vm)
                {
                    vm.AbrirVisor += (tipo, desde, hasta) =>
                    {
                        var ventana = new VisorInforme(tipo, desde, hasta);
                        ventana.Show();
                    };
                }
            };
        }
    }
}