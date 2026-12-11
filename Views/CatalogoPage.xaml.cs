using VehiculosApp.Models;
using VehiculosApp.ViewModels;

namespace VehiculosApp.Views
{
    public partial class CatalogoPage : ContentPage
    {
        private readonly CatalogoViewModel _viewModel;

        public CatalogoPage()
        {
            InitializeComponent();
            _viewModel = new CatalogoViewModel();
            BindingContext = _viewModel;
        }

        private async void OnVehiculoSeleccionado(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Vehiculo vehiculoSeleccionado)
            {
                // Navegar a la pantalla de detalle pasando el vehículo seleccionado
                await Navigation.PushAsync(new DetalleVehiculoPage(vehiculoSeleccionado));

                // Deseleccionar el ítem para que no quede marcado al regresar
                ((CollectionView)sender).SelectedItem = null;
            }
        }



        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Vuelve a consultar la base de datos cada vez que la pantalla aparece
            if (_viewModel != null)
            {
                await _viewModel.CargarDesdeBaseDeDatos();
            }

        }


    }
}
