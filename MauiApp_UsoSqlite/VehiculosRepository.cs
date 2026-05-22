using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Dapper;

namespace MauiApp_UsoSqlite
{
    public class VehiculosRepository
    {
        private readonly ConexionDB db;

        public VehiculosRepository()
        {
            db = new ConexionDB();
        }

        // 1. CREAR
        public void Create(Vehiculo vehiculo)
        {
            db.GetConnection().Execute(
                @"INSERT INTO Vehiculos (IdVehiculo, Marca, Modelo, Placa, Anio, IdCliente)
                VALUES (@IdVehiculo, @Marca, @Modelo, @Placa, @Anio, @IdCliente)",
                vehiculo
            );
        }

        // 2. LEER POR ID
        public Vehiculo ReadById(int id)
        {
            return db.GetConnection().QueryFirstOrDefault<Vehiculo>(
                "SELECT * FROM Vehiculos WHERE IdVehiculo = @Id",
                new { Id = id }
            );
        }

        // 3. ACTUALIZAR (Usando el objeto estructurado)
        public void Update(Vehiculo vehiculo)
        {
            db.GetConnection().Execute(
                @"UPDATE Vehiculos 
                  SET Marca = @Marca, 
                      Modelo = @Modelo, 
                      Placa = @Placa, 
                      Anio = @Anio, 
                      IdCliente = @IdCliente 
                  WHERE IdVehiculo = @IdVehiculo",
                vehiculo
            );
        }

        // 4. ELIMINAR
        public void Delete(int id)
        {
            db.GetConnection().Execute(
                "DELETE FROM Vehiculos WHERE IdVehiculo = @Id",
                new { Id = id }
            );
        }

        // 5. LEER TODOS
        public List<Vehiculo> ReadAll()
        {
            return db.GetConnection().Query<Vehiculo>("SELECT * FROM Vehiculos").ToList();
        }

        // =======================================================
        // METODO ADICIONAL: MAESTRO DETALLE (Cruza con Cliente)
        // =======================================================
        public Cliente ObtenerPropietario(int idCliente)
        {
            // Busca directamente en la tabla externa de Clientes usando Dapper
            return db.GetConnection().QueryFirstOrDefault<Cliente>(
                "SELECT * FROM Clientes WHERE IdCliente = @Id",
                new { Id = idCliente }
            );
        }
    }
}