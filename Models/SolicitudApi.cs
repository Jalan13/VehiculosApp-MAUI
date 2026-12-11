using System.Text.Json.Serialization;

namespace VehiculosApp.Models
{
    public class SolicitudApi
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        [JsonPropertyName("title")]
        public string Titulo { get; set; } = string.Empty;

        [JsonPropertyName("body")]
        public string Detalle { get; set; } = string.Empty;
    }
}