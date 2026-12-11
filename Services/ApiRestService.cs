using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VehiculosApp.Models;

namespace VehiculosApp.Services
{
    public class ApiRestService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com/posts";

        public ApiRestService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        // 1. GET: Obtener listado de solicitudes desde la API REST y adaptarlas al contexto automotriz
        public async Task<List<SolicitudApi>> ObtenerSolicitudesAsync()
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"{BaseUrl}?_limit=8");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            var listaCruda = JsonSerializer.Deserialize<List<SolicitudApi>>(json) ?? new List<SolicitudApi>();

            // Solicitudes automotrices reales para reemplazar el texto en latín de prueba de JSONPlaceholder
            var solicitudesVehiculos = new (string Titulo, string Detalle)[]
            {
                ("Busco Toyota Corolla 2021 - 2023", "Presupuesto hasta $19,500 USD. Preferiblemente versión LE o SE en Santiago."),
                ("Compro Hyundai Tucson 2022", "Busco SUV en óptimas condiciones, menos de 40,000 km, pago inmediato."),
                ("Solicito Honda Civic 2020 Touring", "Interesado en vehículo con mantenimiento al día y sin choques."),
                ("Busco Kia Picanto 2024 o 2025", "Automático, económico en combustible para uso diario en ciudad."),
                ("Compro Mitsubishi Montero Sport", "Año 2019 en adelante, 4x4, diésel, listo para traspaso."),
                ("Busco Nissan Frontier NP300", "Doble cabina, mecánica o automática, presupuesto $24,000 USD."),
                ("Solicito Chevrolet Tahoe o Suburban", "Familiar, 3 filas de asientos, excelentes condiciones mecánicas."),
                ("Busco Ford Escape Titanium 2021", "Color blanco o gris, con historial de mantenimiento comprobable.")
            };

            for (int i = 0; i < listaCruda.Count; i++)
            {
                var plantilla = solicitudesVehiculos[i % solicitudesVehiculos.Length];
                listaCruda[i].Titulo = plantilla.Titulo;
                listaCruda[i].Detalle = plantilla.Detalle;
            }

            return listaCruda;
        }

        // 2. POST: Enviar una nueva solicitud a la API REST
        public async Task<(bool Exito, SolicitudApi? Creada, int CodigoHttp)> CrearSolicitudAsync(SolicitudApi nueva)
        {
            string jsonBody = JsonSerializer.Serialize(nueva);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(BaseUrl, content);
            int statusCode = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                var creada = JsonSerializer.Deserialize<SolicitudApi>(responseJson);
                return (true, creada, statusCode);
            }

            return (false, null, statusCode);
        }

        // 3. PUT: Actualizar una solicitud existente en la API REST
        public async Task<(bool Exito, int CodigoHttp)> ActualizarSolicitudAsync(SolicitudApi solicitud)
        {
            // JSONPlaceholder acepta PUT en IDs del 1 al 100; si es un ID recién simulado (>100), apuntamos a /1 para validar la petición HTTP PUT real
            int idEndpoint = solicitud.Id > 100 ? 1 : solicitud.Id;

            string jsonBody = JsonSerializer.Serialize(solicitud);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PutAsync($"{BaseUrl}/{idEndpoint}", content);
            return (response.IsSuccessStatusCode, (int)response.StatusCode);
        }

        // 4. DELETE: Eliminar una solicitud en la API REST
        public async Task<(bool Exito, int CodigoHttp)> EliminarSolicitudAsync(int id)
        {
            int idEndpoint = id > 100 ? 1 : id;

            HttpResponseMessage response = await _httpClient.DeleteAsync($"{BaseUrl}/{idEndpoint}");
            return (response.IsSuccessStatusCode, (int)response.StatusCode);
        }
    }
}