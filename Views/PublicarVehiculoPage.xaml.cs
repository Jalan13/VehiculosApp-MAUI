using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;
using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.Views
{
    public partial class PublicarVehiculoPage : ContentPage
    {
        private readonly DatabaseService _dbService;
        private List<string> _rutasFotosSeleccionadas = new();

        public PublicarVehiculoPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        // SENSOR 1: CÁMARA DEL DISPOSITIVO
        private async void OnTomarFotoClicked(object sender, EventArgs e)
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlert("No soportado", "Este dispositivo no admite captura con cámara.", "OK");
                    return;
                }

                FileResult? foto = await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions
                {
                    Title = $"vehiculo_{DateTime.Now:yyyyMMdd_HHmmss}.jpg"
                });

                if (foto != null)
                {
                    // Guardar copia permanente en AppDataDirectory
                    string rutaLocal = Path.Combine(FileSystem.AppDataDirectory, foto.FileName);
                    using Stream sourceStream = await foto.OpenReadAsync();
                    using FileStream localFileStream = File.OpenWrite(rutaLocal);
                    await sourceStream.CopyToAsync(localFileStream);

                    _rutasFotosSeleccionadas.Add(rutaLocal);
                    ActualizarEstadoFotos();
                }
            }
            catch (PermissionException)
            {
                await DisplayAlert("Permiso denegado", "Debes permitir el acceso a la cámara en los ajustes del teléfono.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Cámara", $"No se pudo tomar la foto: {ex.Message}", "OK");
            }
        }

        // GALERÍA DE IMÁGENES
        private async void OnSeleccionarFotosClicked(object sender, EventArgs e)
        {
            try
            {
                var resultados = await FilePicker.Default.PickMultipleAsync(new PickOptions
                {
                    PickerTitle = "Selecciona las fotos del vehículo",
                    FileTypes = FilePickerFileType.Images
                });

                if (resultados != null && resultados.Any())
                {
                    foreach (var foto in resultados)
                    {
                        _rutasFotosSeleccionadas.Add(foto.FullPath);
                    }
                    ActualizarEstadoFotos();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar las fotos: {ex.Message}", "OK");
            }
        }

        private void ActualizarEstadoFotos()
        {
            LblCantidadFotos.Text = $"✓ {_rutasFotosSeleccionadas.Count} foto(s) lista(s) para publicar";
            LblCantidadFotos.TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#16A34A");
        }

        // SENSOR 2: GEOLOCALIZACIÓN (GPS)
        private async void OnObtenerUbicacionClicked(object sender, EventArgs e)
        {
            try
            {
                TxtUbicacion.Placeholder = "Obteniendo coordenadas GPS...";

                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                Location? ubicacion = await Geolocation.Default.GetLocationAsync(request);

                if (ubicacion != null)
                {
                    // Intentar obtener el nombre de la ciudad mediante Geocoding
                    try
                    {
                        var placemarks = await Geocoding.Default.GetPlacemarksAsync(ubicacion.Latitude, ubicacion.Longitude);
                        var lugar = placemarks?.FirstOrDefault();

                        if (lugar != null)
                        {
                            string ciudad = lugar.Locality ?? lugar.SubAdminArea ?? lugar.AdminArea ?? "";
                            string pais = lugar.CountryName ?? "";
                            TxtUbicacion.Text = !string.IsNullOrWhiteSpace(ciudad)
                                ? $"{ciudad}, {pais} ({ubicacion.Latitude:F4}, {ubicacion.Longitude:F4})"
                                : $"Lat: {ubicacion.Latitude:F5}, Lon: {ubicacion.Longitude:F5}";
                        }
                        else
                        {
                            TxtUbicacion.Text = $"Lat: {ubicacion.Latitude:F5}, Lon: {ubicacion.Longitude:F5}";
                        }
                    }
                    catch
                    {
                        // Si no hay internet para traducir coordenadas a ciudad, mostrar lat/lon exactas
                        TxtUbicacion.Text = $"Lat: {ubicacion.Latitude:F5}, Lon: {ubicacion.Longitude:F5}";
                    }
                }
                else
                {
                    await DisplayAlert("GPS", "No se pudo determinar la ubicación actual.", "OK");
                }
            }
            catch (FeatureNotEnabledException)
            {
                await DisplayAlert("GPS Apagado", "Por favor enciende la ubicación (GPS) del dispositivo.", "OK");
            }
            catch (PermissionException)
            {
                await DisplayAlert("Permiso denegado", "Permite el acceso a la ubicación en los ajustes de la app.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error GPS", $"Error al obtener ubicación: {ex.Message}", "OK");
            }
        }

        // GUARDAR PUBLICACIÓN EN SQLITE
        private async void OnGuardarPublicacionClicked(object sender, EventArgs e)
        {
            string nombreUsuario = Preferences.Get("UsuarioNombre", "Usuario Actual");
            string telefonoUsuario = Preferences.Get("UsuarioTelefono", "");
            int usuarioId = Preferences.Get("UsuarioId", 0);

            if (string.IsNullOrWhiteSpace(TxtMarca.Text) ||
                string.IsNullOrWhiteSpace(TxtModelo.Text) ||
                string.IsNullOrWhiteSpace(TxtPrecio.Text))
            {
                await DisplayAlert("Campos incompletos", "Por favor completa la marca, modelo y precio.", "OK");
                return;
            }

            var nuevoVehiculo = new Vehiculo
            {
                usuarioId = usuarioId, // Corregido: vincula el auto al usuario logueado
                marca = TxtMarca.Text.Trim(),
                modelo = TxtModelo.Text.Trim(),
                año = int.TryParse(TxtAnio.Text, out int anio) ? anio : DateTime.Now.Year,
                precio = decimal.TryParse(TxtPrecio.Text, out decimal precio) ? precio : 0,
                kilometros = int.TryParse(TxtKilometraje.Text, out int km) ? km : 0,
                descripcion = TxtDescripcion.Text?.Trim() ?? "",
                ubicacion = string.IsNullOrWhiteSpace(TxtUbicacion.Text) ? "No especificada" : TxtUbicacion.Text.Trim(),
                imagenPrincipal = _rutasFotosSeleccionadas.FirstOrDefault() ?? "carro1.png",
                galeriaImagenes = new List<string>(_rutasFotosSeleccionadas),
                vendedor = nombreUsuario,
                telefonoVendedor = telefonoUsuario
            };

            try
            {
                bool guardado = await _dbService.InsertarVehiculoAsync(nuevoVehiculo);
                if (guardado)
                {
                    await DisplayAlert("Éxito", $"El vehículo {nuevoVehiculo.TituloCompleto} ha sido publicado.", "OK");

                    TxtMarca.Text = string.Empty;
                    TxtModelo.Text = string.Empty;
                    TxtAnio.Text = string.Empty;
                    TxtPrecio.Text = string.Empty;
                    TxtKilometraje.Text = string.Empty;
                    TxtDescripcion.Text = string.Empty;
                    TxtUbicacion.Text = string.Empty;
                    _rutasFotosSeleccionadas.Clear();
                    LblCantidadFotos.Text = "Ninguna foto seleccionada";
                    LblCantidadFotos.TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#DC2626");

                    await Shell.Current.GoToAsync("//CatalogoPage");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo guardar en SQLite: {ex.Message}", "OK");
            }
        }
    }
}