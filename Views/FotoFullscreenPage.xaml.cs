using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace VehiculosApp.Views
{
    public partial class FotoFullscreenPage : ContentPage
    {
        private readonly List<string> _imagenes;

        public FotoFullscreenPage(List<string> imagenes, int indiceInicial = 0)
        {
            InitializeComponent();
            _imagenes = imagenes ?? new List<string>();
            CarruselFullscreen.ItemsSource = _imagenes;

            if (indiceInicial >= 0 && indiceInicial < _imagenes.Count)
            {
                CarruselFullscreen.Position = indiceInicial;
            }

            ActualizarContador(indiceInicial);
        }

        private void OnPositionChanged(object sender, PositionChangedEventArgs e)
        {
            ActualizarContador(e.CurrentPosition);
        }

        private void ActualizarContador(int posicion)
        {
            if (_imagenes.Count > 0)
                LblContador.Text = $"Foto {posicion + 1} de {_imagenes.Count}";
        }

        private async void OnCerrarClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}