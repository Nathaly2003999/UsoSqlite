using System;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace MauiApp_UsoSqlite;

public partial class VehiculosPage : ContentPage
{
    private VehiculosRepository repo;

    public VehiculosPage()
    {
        InitializeComponent();
        repo = new VehiculosRepository();
    }

    // ==========================================
    // 1. CREAR VEHÍCULO (CON VALIDACIÓN DE CLIENTE)
    // ==========================================
    private async void btnCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text) || string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtIdCliente.Text))
            {
                await DisplayAlert("Atención", "El ID, la Placa y el ID del Cliente son obligatorios.", "OK");
                return;
            }

            int idVehiculo = int.Parse(txtIdVehiculo.Text);
            int idCliente = int.Parse(txtIdCliente.Text);

            // VALIDACIÓN DE INTEGRIDAD: Verificar si el cliente propietario existe en la BDD
            var propietarioExistente = repo.ObtenerPropietario(idCliente);
            if (propietarioExistente == null)
            {
                await DisplayAlert("Cliente No Encontrado",
                    $"No se puede registrar el vehículo. El Cliente con ID {idCliente} no existe en el sistema.",
                    "OK");
                return; // Frena la ejecución antes de que SQLite lance el Error 19
            }

            // Validar si ya existe el vehículo antes de insertar
            var existente = repo.ReadById(idVehiculo);
            if (existente != null)
            {
                await DisplayAlert("Vehículo ya registrado", $"El ID {idVehiculo} ya pertenece a otro auto. Intente con otro.", "OK");
                return;
            }

            Vehiculo vehiculo = new Vehiculo
            {
                IdVehiculo = idVehiculo,
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text,
                Placa = txtPlaca.Text,
                Anio = int.Parse(txtAnio.Text),
                IdCliente = idCliente
            };

            repo.Create(vehiculo);
            await DisplayAlert("Éxito", "Vehículo registrado correctamente.", "OK");
            Limpiar();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 2. BUSCAR VEHÍCULO (MAESTRO-DETALLE PROTEGIDO)
    // ==========================================
    private async void btnBuscar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text))
            {
                await DisplayAlert("Atención", "Por favor, ingrese un ID de vehículo para buscar.", "OK");
                return;
            }

            int id = int.Parse(txtIdVehiculo.Text);
            var vehiculo = repo.ReadById(id);

            // CONTROL DE NULOS: Evita que el programa falle si el ID no existe
            if (vehiculo == null)
            {
                await DisplayAlert("No encontrado", "El vehículo con el ID especificado no existe en la base de datos.", "OK");
                LimpiarCamposBusquedaFallida();
                return;
            }

            // Si pasa el control, rellenamos las cajas de texto de la interfaz
            txtMarca.Text = vehiculo.Marca;
            txtModelo.Text = vehiculo.Modelo;
            txtPlaca.Text = vehiculo.Placa;
            txtAnio.Text = vehiculo.Anio.ToString();
            txtIdCliente.Text = vehiculo.IdCliente.ToString();

            // Lógica Maestro-Detalle: Buscamos los datos del dueño cruzando información
            var propietario = repo.ObtenerPropietario(vehiculo.IdCliente);

            string mensajeDetalle = $"🚗 VEHÍCULO:\nMarca: {vehiculo.Marca}\nModelo: {vehiculo.Modelo}\nPlaca: {vehiculo.Placa}\nAño: {vehiculo.Anio}\n\n";

            if (propietario != null)
            {
                mensajeDetalle += $"👤 PROPIETARIO (Maestro):\nNombre: {propietario.Nombre}\nCédula: {propietario.Cedula}";
            }
            else
            {
                mensajeDetalle += "⚠️ PROPIETARIO:\nEl IdCliente asignado a este vehículo no existe en la tabla de Clientes.";
            }

            await DisplayAlert("Información Completa", mensajeDetalle, "Entendido");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Sistema", ex.Message, "OK");
        }
    }

    // ==========================================
    // 3. ACTUALIZAR VEHÍCULO (CON VALIDACIÓN DE CLIENTE)
    // ==========================================
    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text) || string.IsNullOrWhiteSpace(txtIdCliente.Text))
            {
                await DisplayAlert("Atención", "Se necesita el ID del vehículo y el ID del cliente para actualizar.", "OK");
                return;
            }

            int id = int.Parse(txtIdVehiculo.Text);
            int idCliente = int.Parse(txtIdCliente.Text);

            // Validar si el vehículo existe en la base de datos antes de proceder
            var existente = repo.ReadById(id);
            if (existente == null)
            {
                await DisplayAlert("Error", "No se puede actualizar porque el vehículo no existe en la BDD.", "OK");
                return;
            }

            // VALIDACIÓN DE INTEGRIDAD: Verificar que el nuevo cliente asignado sí exista
            var propietarioExistente = repo.ObtenerPropietario(idCliente);
            if (propietarioExistente == null)
            {
                await DisplayAlert("Cliente No Encontrado",
                    $"No se puede actualizar el vehículo. El Cliente con ID {idCliente} no existe.",
                    "OK");
                return; // Evita el crash en la base de datos
            }

            Vehiculo vehiculoActualizado = new Vehiculo
            {
                IdVehiculo = id,
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text,
                Placa = txtPlaca.Text,
                Anio = int.Parse(txtAnio.Text),
                IdCliente = idCliente
            };

            repo.Update(vehiculoActualizado);
            await DisplayAlert("Éxito", "Vehículo actualizado correctamente.", "OK");
            Limpiar();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 4. ELIMINAR VEHÍCULO
    // ==========================================
    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtIdVehiculo.Text))
            {
                await DisplayAlert("Atención", "Ingrese el ID del vehículo que desea eliminar.", "OK");
                return;
            }

            int id = int.Parse(txtIdVehiculo.Text);
            var existente = repo.ReadById(id);

            if (existente == null)
            {
                await DisplayAlert("Error", "El vehículo que intenta eliminar no existe en la base de datos.", "OK");
                return;
            }

            bool confirmar = await DisplayAlert("Confirmar",
                $"¿Seguro que deseas eliminar el vehículo {existente.Marca} con placas [{existente.Placa}]?",
                "Sí, borrar", "No");

            if (confirmar)
            {
                repo.Delete(id);
                await DisplayAlert("Éxito", "Vehículo eliminado correctamente.", "OK");
                Limpiar();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 5. VER TODOS LOS VEHÍCULOS (EMERGENTE NATIVO)
    // ==========================================
    private async void btnVerTodos_Clicked(object sender, EventArgs e)
    {
        try
        {
            var vehiculos = repo.ReadAll();

            if (vehiculos == null || vehiculos.Count == 0)
            {
                await DisplayAlert("Información", "No hay vehículos registrados en la base de datos.", "OK");
                return;
            }

            List<string> lineasVehiculos = new List<string>();
            foreach (var v in vehiculos)
            {
                lineasVehiculos.Add($"ID: {v.IdVehiculo} | {v.Marca} {v.Modelo} | Placa: {v.Placa} | Dueño ID: {v.IdCliente}");
            }

            await DisplayActionSheet(
                "Vehículos Registrados",
                null,
                "Cerrar Ventana",
                lineasVehiculos.ToArray()
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // MÉTODOS DE LIMPIEZA
    // ==========================================
    private void Limpiar()
    {
        txtIdVehiculo.Text = string.Empty;
        txtMarca.Text = string.Empty;
        txtModelo.Text = string.Empty;
        txtPlaca.Text = string.Empty;
        txtAnio.Text = string.Empty;
        txtIdCliente.Text = string.Empty;
    }

    private void LimpiarCamposBusquedaFallida()
    {
        txtMarca.Text = string.Empty;
        txtModelo.Text = string.Empty;
        txtPlaca.Text = string.Empty;
        txtAnio.Text = string.Empty;
        txtIdCliente.Text = string.Empty;
    }
}