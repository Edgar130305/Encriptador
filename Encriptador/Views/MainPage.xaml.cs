using Encriptador.ViewModel;

namespace Encriptador
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
        }


    }
}
