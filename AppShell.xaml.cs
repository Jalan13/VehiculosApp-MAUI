namespace VehiculosApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }


        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert("Cerrar Sesión", "¿Estás seguro de que deseas salir?", "Sí", "Cancelar");
            if (confirmar)
            {
                // Aquí limpiaremos la sesión más adelante
                await DisplayAlert("Sesión", "Has cerrado sesión correctamente.", "OK");
            }
        }

    }
}
