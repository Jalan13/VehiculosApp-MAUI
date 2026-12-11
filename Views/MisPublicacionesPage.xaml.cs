using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.Views
{
    public partial class MisPublicacionesPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public MisPublicacionesPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarMisVehiculos();
        }

        private async Task CargarMisVehiculos()
        {
            try
            {
                int usuarioId = Preferences.Get("UsuarioId", 0);
                var misAutos = await _dbService.ObtenerVehiculosPorUsuarioAsync(usuarioId);
                ListaMisVehiculos.ItemsSource = misAutos;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar tus publicaciones: {ex.Message}", "OK");
            }
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Vehiculo vehiculo)
            {
                await Navigation.PushAsync(new EditarVehiculoPage(vehiculo));
            }
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Vehiculo vehiculo)
            {
                bool confirmar = await DisplayAlert(
                    "Eliminar Publicación",
                    $"¿Estás seguro de eliminar tu {vehiculo.TituloCompleto}?",
                    "Sí, eliminar",
                    "Cancelar");

                if (confirmar)
                {
                    try
                    {
                        bool eliminado = await _dbService.EliminarVehiculoAsync(vehiculo.id);
                        if (eliminado)
                        {
                            await DisplayAlert("Eliminado", "La publicación fue eliminada.", "OK");
                            await CargarMisVehiculos();
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"No se pudo eliminar: {ex.Message}", "OK");
                    }
                }
            }
        }
    }
}