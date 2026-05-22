using System;
using System.Collections.Generic;
using System.IO; // Necesario para Path.Combine
using System.Text;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Storage; // Necesario para FileSystem.AppDataDirectory

namespace MauiApp_UsoSqlite
{
    public class ConexionDB
    {
        private string connectionString;
        private SqliteConnection connection;

        public ConexionDB()
        {
            // Combinamos la ruta de almacenamiento de la app con el nombre de tu base de datos
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "concesionaria.db");
            connectionString = $"Data Source={dbPath}";

            // Inicializamos la conexión con la nueva ruta segura
            connection = new SqliteConnection(connectionString);
            connection.Open();

            // TABLA CLIENTES
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Clientes(
                    IdCliente INTEGER PRIMARY KEY,
                    Nombre TEXT NOT NULL,
                    Cedula TEXT NOT NULL,
                    Telefono TEXT NOT NULL
                );
            ");

            // TABLA VEHICULOS
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Vehiculos(
                    IdVehiculo INTEGER PRIMARY KEY,
                    Marca TEXT NOT NULL,
                    Modelo TEXT NOT NULL,
                    Placa TEXT NOT NULL,
                    Anio INTEGER NOT NULL,
                    IdCliente INTEGER NOT NULL,
                    FOREIGN KEY(IdCliente)
                    REFERENCES Clientes(IdCliente)
                );
            ");
        }

        public SqliteConnection GetConnection()
        {
            return connection;
        }
    }
}