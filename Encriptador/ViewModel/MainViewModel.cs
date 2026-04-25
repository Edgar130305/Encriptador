using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Encriptador.Model;

namespace Encriptador.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly EncriptadorModel _model = new();

        [ObservableProperty]
        private string _input;

        [ObservableProperty]
        private string _resultado;

        [RelayCommand]
        private void Encriptar()
        {
            // Lee del Entry y escribe en el Label de abajo
            Resultado = _model.Encriptar(Input);
        }

        [RelayCommand]
        private void Desencriptar()
        {
            // Lee del Label de abajo (Resultado) y sobreescribe el Label de abajo
            Resultado = _model.Desencriptar(Resultado);
        }

        [RelayCommand]
        private void MostrarMatriz()
        {
            Resultado = _model.ObtenerMatrizTexto();
        }
    }
}
