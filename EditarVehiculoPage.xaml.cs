using System;
using Microsoft.Maui.Controls;
using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.Views
{
    public partial class EditarVehiculoPage : ContentPage
    {
        private readonly DatabaseService _dbService;
        private readonly Vehiculo _vehiculo;

        public EditarVehiculoPage(Vehiculo vehiculo)
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _vehiculo = vehiculo;

            // Precargar los valores actuales
            TxtMarca.Text = _vehiculo.marca;
            TxtModelo.Text = _vehiculo.modelo;
            TxtAnio.Text = _vehiculo.año.ToString();
            TxtPrecio.Text = _vehiculo.precio.ToString("0");
            TxtKilometraje.Text = _vehiculo.kilometros.ToString();
            TxtUbicacion.Text = _vehiculo.ubicacion;
            TxtDescripcion.Text = _vehiculo.descripcion;
        }

        private async void OnGuardarCambiosClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMarca.Text) ||
                string.IsNullOrWhiteSpace(TxtModelo.Text) ||
                string.IsNullOrWhiteSpace(TxtPrecio.Text))
            {
                await DisplayAlert("Campos incompletos", "Marca, modelo y precio son obligatorios.", "OK");
                return;
            }

            _vehiculo.marca = TxtMarca.Text.Trim();
            _vehiculo.modelo = TxtModelo.Text.Trim();
            _vehiculo.año = int.TryParse(TxtAnio.Text, out int anio) ? anio : _vehiculo.año;
            _vehiculo.precio = decimal.TryParse(TxtPrecio.Text, out decimal precio) ? precio : _vehiculo.precio;
            _vehiculo.kilometros = int.TryParse(TxtKilometraje.Text, out int km) ? km : _vehiculo.kilometros;
            _vehiculo.ubicacion = TxtUbicacion.Text?.Trim() ?? "";
            _vehiculo.descripcion = TxtDescripcion.Text?.Trim() ?? "";

            try
            {
                bool actualizado = await _dbService.ActualizarVehiculoAsync(_vehiculo);
                if (actualizado)
                {
                    await DisplayAlert("Actualizado", "Los cambios se guardaron correctamente.", "OK");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo actualizar: {ex.Message}", "OK");
            }
        }
    }
}