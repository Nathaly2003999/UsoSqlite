using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Dapper;

namespace MauiApp_UsoSqlite
{
    public class ClientesRepository
    {
        private readonly ConexionDB db;

        public ClientesRepository()
        {
            db = new ConexionDB();
        }

        // 1. CREAR
        public void Create(Cliente cliente)
        {
            db.GetConnection().Execute(
                @"INSERT INTO Clientes (IdCliente, Nombre, Cedula, Telefono)
                VALUES(@IdCliente, @Nombre, @Cedula, @Telefono)",
                cliente
            );
        }

        // 2. LEER POR ID
        public Cliente ReadById(int id)
        {
            return db.GetConnection().QueryFirstOrDefault<Cliente>(
                "SELECT * FROM Clientes WHERE IdCliente = @Id",
                new { Id = id }
            );
        }

        // 3. ACTUALIZAR (Modifica los campos basados en el IdCliente)
        public void Update(Cliente cliente)
        {
            db.GetConnection().Execute(
                @"UPDATE Clientes 
                  SET Nombre = @Nombre, 
                      Cedula = @Cedula, 
                      Telefono = @Telefono 
                  WHERE IdCliente = @IdCliente",
                cliente
            );
        }

        // 4. ELIMINAR (Borra el registro usando su Id)
        public void Delete(int id)
        {
            db.GetConnection().Execute(
                "DELETE FROM Clientes WHERE IdCliente = @Id",
                new { Id = id }
            );
        }

        // Obtiene todos los clientes de la tabla en una lista enumerable
        public List<Cliente> ReadAll()
        {
            return db.GetConnection().Query<Cliente>("SELECT * FROM Clientes").ToList();
        }
    }
}