using System;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace MauiApp_UsoSqlite;

public partial class ClientesPage : ContentPage
{
    private ClientesRepository repo;

    public ClientesPage()
    {
        InitializeComponent();
        repo = new ClientesRepository();
    }

    // ==========================================
    // 1. CREAR CLIENTE
    // ==========================================
    private async void btnCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await DisplayAlert("Atención", "El ID y el Nombre son obligatorios.", "OK");
                return;
            }

            int idCliente = int.Parse(txtId.Text);

            var clienteExistente = repo.ReadById(idCliente);
            if (clienteExistente != null)
            {
                await DisplayAlert("Usuario ya creado",
                    $"El cliente con ID {idCliente} ya está registrado. Por favor, intente con otros datos.",
                    "OK");
                return;
            }

            Cliente cliente = new Cliente
            {
                IdCliente = idCliente,
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Telefono = txtTelefono.Text
            };

            repo.Create(cliente);

            await DisplayAlert("Éxito", "Cliente registrado correctamente", "OK");

            LimpiarCampos();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 2. BUSCAR / LEER CLIENTE POR ID
    // ==========================================
    private async void btnBuscar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlert("Atención", "Por favor, ingrese un ID para buscar.", "OK");
                return;
            }

            var cliente = repo.ReadById(int.Parse(txtId.Text));

            if (cliente != null)
            {
                txtNombre.Text = cliente.Nombre;
                txtCedula.Text = cliente.Cedula;
                txtTelefono.Text = cliente.Telefono;

                await DisplayAlert("Éxito", "Se encontraron los datos en la BDD", "OK");
            }
            else
            {
                await DisplayAlert("No encontrado", "El cliente con el ID especificado no existe in la base de datos.", "OK");
                LimpiarCamposBúsquedaFallida();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 3. ACTUALIZAR CLIENTE
    // ==========================================
    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await DisplayAlert("Atención", "El ID y el Nombre son requeridos para actualizar.", "OK");
                return;
            }

            int idCliente = int.Parse(txtId.Text);

            var clienteExistente = repo.ReadById(idCliente);
            if (clienteExistente == null)
            {
                await DisplayAlert("Error", "No se puede actualizar porque el cliente no existe en la BDD.", "OK");
                return;
            }

            Cliente clienteModificado = new Cliente
            {
                IdCliente = idCliente,
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Telefono = txtTelefono.Text
            };

            repo.Update(clienteModificado);

            await DisplayAlert("Éxito", "Los datos del cliente han sido actualizados.", "OK");

            LimpiarCampos();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 4. ELIMINAR CLIENTE
    // ==========================================
    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlert("Atención", "Por favor, ingrese el ID del cliente que desea eliminar.", "OK");
                return;
            }

            int idCliente = int.Parse(txtId.Text);

            var clienteExistente = repo.ReadById(idCliente);
            if (clienteExistente == null)
            {
                await DisplayAlert("Error", "El cliente que intenta eliminar no existe en la BDD.", "OK");
                return;
            }

            bool confirmar = await DisplayAlert("Confirmación",
                $"¿Está seguro de que desea eliminar permanentemente al cliente '{clienteExistente.Nombre}'?",
                "Sí, eliminar", "No");

            if (confirmar)
            {
                repo.Delete(idCliente);

                await DisplayAlert("Éxito", "Cliente eliminado correctamente.", "OK");

                LimpiarCampos();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // 5. LEER TODOS LOS CLIENTES (VENTANA EMERGENTE)
    // ==========================================
    private async void btnLeerTodos_Clicked(object sender, EventArgs e)
    {
        try
        {
            var clientes = repo.ReadAll();

            if (clientes == null || clientes.Count == 0)
            {
                await DisplayAlert("Información", "No hay clientes registrados en la base de datos.", "OK");
                return;
            }

            // Damos formato a cada cliente para armar las filas de la lista emergente
            List<string> lineasClientes = new List<string>();
            foreach (var c in clientes)
            {
                lineasClientes.Add($"ID: {c.IdCliente} | {c.Nombre} | Céd: {c.Cedula} | Telf: {c.Telefono}");
            }

            // Abre una hoja de acciones nativa en forma de ventana emergente
            await DisplayActionSheet(
                "Clientes Registrados",
                null,
                "Cerrar Ventana",
                lineasClientes.ToArray()
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // ==========================================
    // MÉTODOS AUXILIARES (LIMPIEZA)
    // ==========================================
    private void LimpiarCampos()
    {
        txtId.Text = string.Empty;
        txtNombre.Text = string.Empty;
        txtCedula.Text = string.Empty;
        txtTelefono.Text = string.Empty;
    }

    private void LimpiarCamposBúsquedaFallida()
    {
        txtNombre.Text = string.Empty;
        txtCedula.Text = string.Empty;
        txtTelefono.Text = string.Empty;
    }
}