using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.Views;


public partial class LoginPage : ContentPage
{
	private readonly DatabaseService _dbService;
    public LoginPage()
	{
		InitializeComponent();
		_dbService = new DatabaseService();
    }

    
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = TxtEmail.Text?.Trim() ?? "";
        string password = TxtPassword.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Atención", "Por favor ingresa tu correo y contraseña.", "OK");
            return;
        }

        try
        {
            var usuario = await _dbService.LoginAsync(email, password);
            if (usuario != null)
            {
                // Guardar sesión del usuario en Preferences
                Preferences.Set("UsuarioId", usuario.Id);
                Preferences.Set("UsuarioNombre", usuario.Nombre);
                Preferences.Set("UsuarioTelefono", usuario.Telefono);

                await DisplayAlert("¡Bienvenido!", $"Hola {usuario.Nombre}", "OK");

                // Redirección limpia a AppShell en .NET MAUI
                if (Application.Current != null)
                {
                    Application.Current.MainPage = new AppShell();
                }
            }
            else
            {
                await DisplayAlert("Error", "Correo o contraseña incorrectos.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Conexión", ex.Message, "OK");
        }
    }

    private async void OnRegistrarseClicked(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new RegistroPage());
    }

}