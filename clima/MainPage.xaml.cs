using clima;

namespace clima
{
    public partial class MainPage : ContentPage
    {
        
    
        public object TemperaturaInicialSlider { get; private set; }
        public object ClimaImage { get; private set; }

        double temperaturaInicial = 0;

        public MainPage ()
        {
            InitializeComponent();
        }
        private void TemperaturaInicialSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            TemperaturaInicialEntry.Text  = e.NewValue.ToString("F");

        }

       private void ConverteFahrenheitButton_Clicked(object sender, EventArgs e)
        {
            double temperaturaInicial = Convert.ToDouble(TemperaturaInicialEntry.Text);
            double resultado = (temperaturaInicial * 9/5) + 32;
            TemperaturaConvertidaLabel.Text = resultado.ToString("F");
            // se for caliente
            if (resultado > 26)
            {  
                ClimaImage.Source = "sol.png";
            }
            else if (resultado > 18)
            {
                ClimaImage.Source = "frio.png";
            }
            else
            {
                ClimaImage.Source = "nublado.png";
            }
        }

        private void CoverteCelsiusButton_Clicked(object sender, EventArgs e)
        {
            double temperaturaInicial = Convert.ToDouble ( TemperaturaInicialEntry.Text);
            double resultado = (temperaturaInicial - 32) * 5 / 9;
            TemperaturaConvertidaLabel.Text = resultado.ToString("F");
           

         
        }
    }
}
