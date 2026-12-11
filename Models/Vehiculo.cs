using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Maui.Controls;
using SQLite;

namespace VehiculosApp.Models
{
    [Table("vehiculos")]
    public class Vehiculo
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }

        // Relación con la tabla usuarios
        [Indexed]
        public int usuarioId { get; set; }

        public string marca { get; set; } = string.Empty;
        public string modelo { get; set; } = string.Empty;
        public int año { get; set; }
        public decimal precio { get; set; }
        public int kilometros { get; set; }
        public string imagenPrincipal { get; set; } = string.Empty;

        // Columna real en SQLite para almacenar las rutas separadas por coma
        public string galeriaImagenesTexto { get; set; } = string.Empty;

        // Propiedad en memoria (ignorada por SQLite) para mantener compatibilidad con tu código actual
        [Ignore]
        public List<string> galeriaImagenes
        {
            get => string.IsNullOrWhiteSpace(galeriaImagenesTexto)
                ? new List<string>()
                : galeriaImagenesTexto.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            set => galeriaImagenesTexto = value != null ? string.Join(",", value) : string.Empty;
        }

        public string descripcion { get; set; } = string.Empty;
        public string vendedor { get; set; } = string.Empty;
        public string telefonoVendedor { get; set; } = string.Empty;
        public string ubicacion { get; set; } = string.Empty;

        [Ignore]
        public string condicion => kilometros <= 20000 ? "Semi-Nuevo" : "Usado";

        [Ignore]
        public string PrecioFormateado => $"${precio:N0}";

        [Ignore]
        public string KilometrajeFormateado => $"{kilometros:N0} km";

        [Ignore]
        public string TituloCompleto => $"{marca} {modelo} {año}";

        [Ignore]
        public ImageSource FotoSource
        {
            get
            {
                if (string.IsNullOrWhiteSpace(imagenPrincipal))
                    return "dotnet_bot.png";

                if (imagenPrincipal.StartsWith("http://") || imagenPrincipal.StartsWith("https://"))
                    return ImageSource.FromUri(new Uri(imagenPrincipal));

                // Funciona tanto para rutas de cámara/galería (/data/...) como para archivos en Resources/Images (ej. "corolla_1.jpeg")
                return ImageSource.FromFile(imagenPrincipal);
            }
        }
    }
}
