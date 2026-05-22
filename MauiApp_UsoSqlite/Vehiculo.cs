using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp_UsoSqlite
{
    public class Vehiculo
    {
        public int IdVehiculo { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public string Placa { get; set; }

        public int Anio { get; set; }

        public int IdCliente { get; set; }
    }
}
