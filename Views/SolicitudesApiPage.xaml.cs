using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.Views
{
    public partial class SolicitudesApiPage : ContentPage
    {
        private readonly ApiRestService _apiService;
        private ObservableCollection<SolicitudApi> _solicitudes = new();
        private SolicitudApi? _solicitudEnEdicion = null;

        public SolicitudesApiPage()
        {
            InitializeComponent();
            _apiService = new ApiRestService();
            ListaSolicitudesApi.ItemsSource = _solicitudes;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_solicitudes.Count == 0)
            {
                await CargarSolicitudesGetAsync();
            }
        }

        // PETICIÓN GET
        private async void OnRecargarGetClicked(object sender, EventArgs e)
        {
            await CargarSolicitudesGetAsync();
        }

        private async Task CargarSolicitudesGetAsync()
        {
            try
            {
                LoaderApi.IsVisible = true;
                LoaderApi.IsRunning = true;

                var datos = await _apiService.ObtenerSolicitudesAsync();
                _solicitudes.Clear();
                foreach (var item in datos)
                {
                    _solicitudes.Add(item);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Red (GET)", $"No se pudo conectar con la API: {ex.Message}", "OK");
            }
            finally
            {
                LoaderApi.IsRunning = false;
                LoaderApi.IsVisible = false;
            }
        }

        // PETICIÓN POST (Crear) o PUT (Actualizar)
        private async void OnEnviarSolicitudClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTituloSolicitud.Text) ||
                string.IsNullOrWhiteSpace(TxtDetalleSolicitud.Text))
            {
                await DisplayAlert("Validación", "Completa el título y detalle de la solicitud.", "OK");
                return;
            }

            try
            {
                LoaderApi.IsVisible = true;
                LoaderApi.IsRunning = true;

                if (_solicitudEnEdicion == null)
                {
                    // EJECUTAR POST
                    var nueva = new SolicitudApi
                    {
                        UserId = Preferences.Get("UsuarioId", 1),
                        Titulo = TxtTituloSolicitud.Text.Trim(),
                        Detalle = TxtDetalleSolicitud.Text.Trim()
                    };

                    var resultado = await _apiService.CrearSolicitudAsync(nueva);
                    if (resultado.Exito && resultado.Creada != null)
                    {
                        _solicitudes.Insert(0, resultado.Creada);
                        LimpiarFormulario();
                        await DisplayAlert("API REST - POST Exitoso", $"Solicitud creada en el servidor (HTTP {resultado.CodigoHttp}).", "OK");
                    }
                }
                else
                {
                    // EJECUTAR PUT
                    _solicitudEnEdicion.Titulo = TxtTituloSolicitud.Text.Trim();
                    _solicitudEnEdicion.Detalle = TxtDetalleSolicitud.Text.Trim();

                    var resultado = await _apiService.ActualizarSolicitudAsync(_solicitudEnEdicion);
                    if (resultado.Exito)
                    {
                        // Refrescar visualmente el elemento en la lista
                        int index = _solicitudes.IndexOf(_solicitudEnEdicion);
                        if (index >= 0)
                        {
                            _solicitudes[index] = _solicitudEnEdicion;
                        }

                        LimpiarFormulario();
                        await DisplayAlert("API REST - PUT Exitoso", $"Solicitud actualizada en el servidor (HTTP {resultado.CodigoHttp}).", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error API REST", $"Fallo en la petición HTTP: {ex.Message}", "OK");
            }
            finally
            {
                LoaderApi.IsRunning = false;
                LoaderApi.IsVisible = false;
            }
        }

        // PREPARAR MODO EDICIÓN (PUT)
        private void OnEditarPutClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is SolicitudApi item)
            {
                _solicitudEnEdicion = item;
                TxtTituloSolicitud.Text = item.Titulo;
                TxtDetalleSolicitud.Text = item.Detalle;

                LblTituloForm.Text = $"Editando Solicitud #{item.Id}";
                BtnGuardarApi.Text = "Actualizar Solicitud (PUT)";
                BtnGuardarApi.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#2563EB");
                BtnCancelarEdicion.IsVisible = true;
            }
        }

        private void OnCancelarEdicionClicked(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _solicitudEnEdicion = null;
            TxtTituloSolicitud.Text = string.Empty;
            TxtDetalleSolicitud.Text = string.Empty;
            LblTituloForm.Text = "Publicar Solicitud de Vehículo";
            BtnGuardarApi.Text = "Enviar Solicitud (POST)";
            BtnGuardarApi.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#DC2626");
            BtnCancelarEdicion.IsVisible = false;
        }

        // PETICIÓN DELETE
        private async void OnEliminarDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is SolicitudApi item)
            {
                bool confirmar = await DisplayAlert("Eliminar (DELETE)", $"¿Eliminar '{item.Titulo}' mediante la API?", "Sí", "No");
                if (!confirmar) return;

                try
                {
                    LoaderApi.IsVisible = true;
                    LoaderApi.IsRunning = true;

                    var resultado = await _apiService.EliminarSolicitudAsync(item.Id);
                    if (resultado.Exito)
                    {
                        _solicitudes.Remove(item);
                        await DisplayAlert("API REST - DELETE Exitoso", $"Registro eliminado del servidor (HTTP {resultado.CodigoHttp}).", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error DELETE", $"No se pudo eliminar: {ex.Message}", "OK");
                }
                finally
                {
                    LoaderApi.IsRunning = false;
                    LoaderApi.IsVisible = false;
                }
            }
        }
    }
}