using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalculadoraIMCApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string peso;   

        [ObservableProperty]
        private string altura; 

        [ObservableProperty]
        private double resultado;

        [ObservableProperty]
        private string clasificacion;

        [RelayCommand]
        private void CalcularIMC()
        {
            // Intentamos convertir a número
            if (!double.TryParse(Peso, out double pesoVal) ||
                !double.TryParse(Altura, out double alturaVal) ||
                pesoVal <= 0 || alturaVal <= 0)
            {
                Clasificacion = "Ingrese valores válidos";
                Resultado = 0;
                return;
            }

            var imc = pesoVal / (alturaVal * alturaVal);
            Resultado = Math.Round(imc, 2);

            if (imc < 18.5)
                Clasificacion = "Bajo peso";
            else if (imc < 24.9)
                Clasificacion = "Normal";
            else if (imc < 29.9)
                Clasificacion = "Sobrepeso";
            else
                Clasificacion = "Obesidad";
        }
    }
}
