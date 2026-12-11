using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SQLite;
using VehiculosApp.Models;

namespace VehiculosApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        // Inicialización asíncrona de SQLite y precarga híbrida
        private async Task InitAsync()
        {
            if (_database != null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "vehiculosapp.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            // Crear tablas si no existen
            await _database.CreateTableAsync<Usuario>();
            await _database.CreateTableAsync<Vehiculo>();

            // Tabla 'usuarios' se deja vacía para que el usuario/profesor deba registrarse al iniciar.
            // Tabla 'vehiculos' se precarga con 4 vehículos de catálogo (usuarioId = 0).
            int totalVehiculos = await _database.Table<Vehiculo>().CountAsync();
            if (totalVehiculos == 0)
            {
                await _database.InsertAllAsync(new List<Vehiculo>
                {

                    // ==================== VEHÍCULO PRECARGADO 1 ====================
                    new Vehiculo
                    {
                        usuarioId = 0,
                        marca = "BYD",
                        modelo = "Tang",
                        año = 2023,
                        precio = 50000,
                        kilometros = 33800,
                        imagenPrincipal = "tang_1.jpeg", 
                        galeriaImagenes = new List<string> { "tang_1.jpeg", "tang_2.jpeg", "tang_3.jpeg", "tang_4.jpeg", "tang_5.jpeg", "tang_6.jpeg" },
                        descripcion = "SUV 100% eléctrico de 3 filas (7 pasajeros), tracción integral AWD con doble motor de 509 HP y 680 Nm (0-100 km/h en 4.4 s). Batería BYD Blade LFP de 86.4 kWh con hasta 505 km de autonomía y carga rápida DC. Equipado con pantalla giratoria de 15.6\", cuero Nappa, techo panorámico, frenos Brembo, cámara 360° y asistencias DiPilot.",
                        vendedor = "Johnny Janfry Pérez",
                        telefonoVendedor = "829-555-0102",
                        ubicacion = "Santiago Rodriguez"
                    },

                    // ==================== VEHÍCULO PRECARGADO 2 ====================
                    new Vehiculo
                    {
                        usuarioId = 0,
                        marca = "Toyota",
                        modelo = "Runner",
                        año = 2020,
                        precio = 40000,
                        kilometros = 124000,
                        imagenPrincipal = "runner_1.jpeg", 
                        galeriaImagenes = new List<string> { "runner_1.jpeg", "runner_2.jpeg", "runner_3.jpeg", "runner_4.jpeg", "runner_5.jpeg", "runner_6.jpeg", "runner_7.jpeg", "runner_8.jpeg", "runner_9.jpeg" },
                        descripcion = "Toyota 4Runner 2020 Limited, único dueño (fue comprada nueva) 124,000KM (76,500 millas) ORIGINALES, alfombra tipo bandeja, todas sus luces led (interior y exterior). RÉCORD COMPLETO en delta comercial de los mantenimientos.",
                        vendedor = "Robin Rodríguez",
                        telefonoVendedor = "849-555-0103",
                        ubicacion = "Santiago Rodríguez"
                    },

                    // ==================== VEHÍCULO PRECARGADO 3 ====================
                    new Vehiculo
                    {
                        usuarioId = 0,
                        marca = "Honda",
                        modelo = "ENS1",
                        año = 2023,
                        precio = 28500,
                        kilometros = 27430,
                        imagenPrincipal = "honda_1.jpeg", 
                        galeriaImagenes = new List<string> { "honda_1.jpeg", "honda_2.jpeg", "honda_3.jpeg", "honda_4.jpeg", "honda_5.jpeg", "honda_6.jpeg", "honda_7.jpeg", "honda_8.jpeg" },
                        descripcion = "SUV 100% eléctrico (2023), batería CATL de 68.8 kWh con hasta 510 km de autonomía (CLTC), motor de 150 kW (201 HP) y 310 Nm de torque. Equipado con pantalla vertical de 15.1\", panel digital de 10.25\", cámara 360°, techo panorámico, paquete Honda SENSING, monitoreo de punto ciego y carga rápida DC. .",
                        vendedor = "Jalan Pérez Giménez",
                        telefonoVendedor = "829-529-7446",
                        ubicacion = "Santiago Rodríguez"
                    }
                });
            }
        }

        // ==================== AUTENTICACIÓN (USUARIOS) ====================

        public async Task<bool> RegistrarUsuarioAsync(Usuario usuario)
        {
            await InitAsync();

            var existente = await _database!.Table<Usuario>()
                .Where(u => u.Email.ToLower() == usuario.Email.ToLower())
                .FirstOrDefaultAsync();

            if (existente != null)
                throw new Exception("Este correo electrónico ya está registrado.");

            int filas = await _database.InsertAsync(usuario);
            return filas > 0;
        }

        public async Task<Usuario?> LoginAsync(string email, string password)
        {
            await InitAsync();

            return await _database!.Table<Usuario>()
                .Where(u => u.Email.ToLower() == email.ToLower() && u.Password == password)
                .FirstOrDefaultAsync();
        }

        // ==================== CRUD DE VEHÍCULOS ====================

        // READ: Obtener todos los vehículos para el Catálogo General
        public async Task<List<Vehiculo>> ObtenerVehiculosAsync()
        {
            await InitAsync();

            var lista = await _database!.Table<Vehiculo>()
                .OrderByDescending(v => v.id)
                .ToListAsync();

            foreach (var v in lista)
            {
                if (string.IsNullOrWhiteSpace(v.imagenPrincipal))
                    v.imagenPrincipal = "carro1.png";

                if (!v.galeriaImagenes.Any())
                    v.galeriaImagenes = new List<string> { v.imagenPrincipal };
            }

            return lista;
        }

        // READ: Obtener solo los vehículos publicados por el usuario logueado (Mis Publicaciones)
        public async Task<List<Vehiculo>> ObtenerVehiculosPorUsuarioAsync(int usuarioId)
        {
            await InitAsync();

            var lista = await _database!.Table<Vehiculo>()
                .Where(v => v.usuarioId == usuarioId)
                .OrderByDescending(v => v.id)
                .ToListAsync();

            foreach (var v in lista)
            {
                if (string.IsNullOrWhiteSpace(v.imagenPrincipal))
                    v.imagenPrincipal = "carro1.png";

                if (!v.galeriaImagenes.Any())
                    v.galeriaImagenes = new List<string> { v.imagenPrincipal };
            }

            return lista;
        }

        // CREATE: Publicar un nuevo vehículo
        public async Task<bool> InsertarVehiculoAsync(Vehiculo vehiculo)
        {
            await InitAsync();

            if (string.IsNullOrWhiteSpace(vehiculo.imagenPrincipal))
                vehiculo.imagenPrincipal = "carro1.png";

            if (!vehiculo.galeriaImagenes.Any())
                vehiculo.galeriaImagenes = new List<string> { vehiculo.imagenPrincipal };

            int filas = await _database!.InsertAsync(vehiculo);
            return filas > 0;
        }

        // UPDATE: Editar datos de un vehículo existente
        public async Task<bool> ActualizarVehiculoAsync(Vehiculo vehiculo)
        {
            await InitAsync();

            if (vehiculo.galeriaImagenes.Any())
                vehiculo.imagenPrincipal = vehiculo.galeriaImagenes.First();

            int filas = await _database!.UpdateAsync(vehiculo);
            return filas > 0;
        }

        // DELETE: Eliminar una publicación por ID
        public async Task<bool> EliminarVehiculoAsync(int vehiculoId)
        {
            await InitAsync();

            int filas = await _database!.DeleteAsync<Vehiculo>(vehiculoId);
            return filas > 0;
        }
    }
}