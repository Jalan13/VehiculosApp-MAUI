using VehiculosApp.Services;
using VehiculosApp.Models;


namespace VehiculosApp.Views;

public partial class RegistroPage : ContentPage
{
	private readonly DatabaseService _dbService;
    public RegistroPage()
	{
		InitializeComponent();
		_dbService = new DatabaseService();
    }


    private async void OnRegistrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNombre.Text) ||
            string.IsNullOrWhiteSpace(TxtEmail.Text) ||
            string.IsNullOrWhiteSpace(TxtPassword.Text))
        {
            await DisplayAlert("Campos requeridos", "Por favor completa tu nombre, correo y contraseña.", "OK");
            return;
        }

        var nuevoUsuario = new Usuario
        {
            Nombre = TxtNombre.Text.Trim(),
            Email = TxtEmail.Text.Trim(),
            Telefono = TxtTelefono.Text?.Trim() ?? "",
            Password = TxtPassword.Text
        };

        try
        {
            bool creado = await _dbService.RegistrarUsuarioAsync(nuevoUsuario);
            if (creado)
            {
                await DisplayAlert("¡Cuenta Creada!", "Tu usuario ha sido registrado con éxito.", "OK");
                await Navigation.PopAsync(); // Regresa al Login
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Registro", ex.Message, "OK");
        }
    }


}