using VehiculosApp.Models;

namespace VehiculosApp.Views
{


    public partial class DetalleVehiculoPage : ContentPage
    {
        public DetalleVehiculoPage(Vehiculo vehiculo)
        {
            InitializeComponent();
            CargarDatos(vehiculo);

        }

        private async void OnFotoCarruselTapped(object sender, TappedEventArgs e)
        {
            var listaFotos = CarouselImagenes.ItemsSource?.Cast<string>().ToList();

            if (listaFotos == null || listaFotos.Count == 0)
                return;

            int indiceActual = CarouselImagenes.Position;
            if (indiceActual < 0 || indiceActual >= listaFotos.Count)
                indiceActual = 0;

            await Navigation.PushModalAsync(new FotoFullscreenPage(listaFotos, indiceActual));
        }

        private void CargarDatos(Vehiculo v)
        {
            Title = v.TituloCompleto;
            LblTitulo.Text = v.TituloCompleto;
            LblPrecio.Text = v.PrecioFormateado;
            LblKilometraje.Text = v.KilometrajeFormateado;
            LblCondicion.Text = v.condicion;
            LblCondicionTexto.Text = v.condicion;
            LblDescripcion.Text = v.descripcion;
            LblVendedor.Text = v.vendedor;
            LblTelefono.Text = v.telefonoVendedor;
            CarouselImagenes.IndicatorView = IndicadorFotos;

            // Cargar la galería de imágenes o la foto principal si la galería está vacía
            if (v.galeriaImagenes != null && v.galeriaImagenes.Count > 0)
            {
                CarouselImagenes.ItemsSource = v.galeriaImagenes;
            }
            else
            {
                CarouselImagenes.ItemsSource = new List<string> { v.imagenPrincipal };
            }
        }

        private void OnAnteriorFotoClicked(object sender, EventArgs e)
        {
            if (CarouselImagenes.ItemsSource is System.Collections.IList lista && lista.Count > 0)
            {
                int siguientePosicion = CarouselImagenes.Position - 1;
                if (siguientePosicion < 0)
                    siguientePosicion = lista.Count - 1; // Volver al final

                CarouselImagenes.Position = siguientePosicion;
            }
        }

        private void OnSiguienteFotoClicked(object sender, EventArgs e)
        {
            if (CarouselImagenes.ItemsSource is System.Collections.IList lista && lista.Count > 0)
            {
                int siguientePosicion = CarouselImagenes.Position + 1;
                if (siguientePosicion >= lista.Count)
                    siguientePosicion = 0; // Volver al inicio

                CarouselImagenes.Position = siguientePosicion;
            }
        }


    }
}