namespace promedideNotas_Marjory
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            // 1. Validar que ninguna de las 3 notas esté vacía
            if (string.IsNullOrWhiteSpace(entryNota1.Text) ||
                string.IsNullOrWhiteSpace(entryNota2.Text) ||
                string.IsNullOrWhiteSpace(entryNota3.Text))
            {
                await DisplayAlert("Error", "Debes ingresar las 3 notas", "OK");
                return;
            }

            // 2. Convertir las notas a tipo double
            if (double.TryParse(entryNota1.Text, out double nota1) &&
                double.TryParse(entryNota2.Text, out double nota2) &&
                double.TryParse(entryNota3.Text, out double nota3))
            {
                // Calcular el promedio
                double promedio = (nota1 + nota2 + nota3) / 3;

                // 3. Mostrar el promedio con 2 decimales
                entryPromedio.Text = promedio.ToString("F2");

                // 4. Evaluar si está aprobado o reprobado
                if (promedio >= 6.0)
                {
                    labelEstado.Text = "Estado: APROBADO";
                    labelEstado.TextColor = Colors.Green;
                }
                else
                {
                    labelEstado.Text = "Estado: REPROBADO";
                    labelEstado.TextColor = Colors.Red;
                }
            }
            else
            {
                // En caso de ingresar datos numéricos no válidos
                await DisplayAlert("Error", "Ingresa notas válidas en los 3 campos", "OK");
            }
        }
    }
}

