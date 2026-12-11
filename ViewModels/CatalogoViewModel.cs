using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using VehiculosApp.Models;
using VehiculosApp.Services;

namespace VehiculosApp.ViewModels
{
    public class CatalogoViewModel : BindableObject
    {
        private readonly DatabaseService _dbService;
        private List<Vehiculo> _todosLosVehiculos = new();

        public ObservableCollection<Vehiculo> VehiculosFiltrados { get; set; } = new();
        public ObservableCollection<string> ListaMarcas { get; set; } = new() { "Todas" };
        public List<string> ListaCondiciones { get; } = new() { "Todas", "Semi-Nuevo", "Usado" };

        private string _marcaSeleccionada = "Todas";
        public string MarcaSeleccionada
        {
            get => _marcaSeleccionada;
            set
            {
                if (_marcaSeleccionada != value)
                {
                    _marcaSeleccionada = value;
                    OnPropertyChanged();
                    AplicarFiltros();
                }
            }
        }

        private string _condicionSeleccionada = "Todas";
        public string CondicionSeleccionada
        {
            get => _condicionSeleccionada;
            set
            {
                if (_condicionSeleccionada != value)
                {
                    _condicionSeleccionada = value;
                    OnPropertyChanged();
                    AplicarFiltros();
                }
            }
        }

        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (_textoBusqueda != value)
                {
                    _textoBusqueda = value;
                    OnPropertyChanged();
                    AplicarFiltros();
                }
            }
        }

        private string _contadorTexto = "Cargando vehículos...";
        public string ContadorTexto
        {
            get => _contadorTexto;
            set
            {
                _contadorTexto = value;
                OnPropertyChanged();
            }
        }

        public ICommand LimpiarFiltrosCommand { get; }

        public CatalogoViewModel()
        {
            _dbService = new DatabaseService();
            LimpiarFiltrosCommand = new Command(LimpiarFiltros);
            _ = CargarDesdeBaseDeDatos();
        }

        public async Task CargarDesdeBaseDeDatos()
        {
            try
            {
                _todosLosVehiculos = await _dbService.ObtenerVehiculosAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Poblar dinámicamente el selector de marcas
                    var marcasUnicas = _todosLosVehiculos
                        .Select(v => v.marca)
                        .Where(m => !string.IsNullOrWhiteSpace(m))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(m => m)
                        .ToList();

                    ListaMarcas.Clear();
                    ListaMarcas.Add("Todas");
                    foreach (var m in marcasUnicas)
                        ListaMarcas.Add(m);

                    if (!ListaMarcas.Contains(MarcaSeleccionada))
                        _marcaSeleccionada = "Todas";

                    AplicarFiltros();
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (Shell.Current != null)
                        await Shell.Current.DisplayAlert("Error SQLite", ex.Message, "OK");
                });
            }
        }

        private void LimpiarFiltros()
        {
            _textoBusqueda = string.Empty;
            _marcaSeleccionada = "Todas";
            _condicionSeleccionada = "Todas";

            OnPropertyChanged(nameof(TextoBusqueda));
            OnPropertyChanged(nameof(MarcaSeleccionada));
            OnPropertyChanged(nameof(CondicionSeleccionada));

            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
            IEnumerable<Vehiculo> consulta = _todosLosVehiculos;

            if (!string.IsNullOrWhiteSpace(MarcaSeleccionada) && MarcaSeleccionada != "Todas")
                consulta = consulta.Where(v => v.marca.Equals(MarcaSeleccionada, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(CondicionSeleccionada) && CondicionSeleccionada != "Todas")
                consulta = consulta.Where(v => v.condicion.Equals(CondicionSeleccionada, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                string q = TextoBusqueda.Trim().ToLower();
                consulta = consulta.Where(v =>
                    v.marca.ToLower().Contains(q) ||
                    v.modelo.ToLower().Contains(q) ||
                    v.año.ToString().Contains(q) ||
                    (v.ubicacion != null && v.ubicacion.ToLower().Contains(q)));
            }

            var resultados = consulta.ToList();

            VehiculosFiltrados.Clear();
            foreach (var item in resultados)
                VehiculosFiltrados.Add(item);

            ContadorTexto = resultados.Count == 1
                ? "1 vehículo disponible"
                : $"{resultados.Count} vehículos disponibles";
        }
    }
}
