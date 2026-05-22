# 🚗 SISTEMA DE GESSTIÓN VEHÍCULAR (.NET MAUI + SQLite + Dapper)

Este proyecto es una aplicación móvil multiplataforma diseñada para la administración eficiente de **Clientes** y sus **Vehículos** asociados. Utiliza una arquitectura orientada a repositorios locales empleando **SQLite** como motor de base de datos y **Dapper** como micro-ORM para agilizar las consultas lógicas y optimizar el rendimiento.

El sistema cuenta con un control de integridad referencial estructurado (Foreign Keys) para asegurar una consistencia total de los datos en escenarios relacionales complejos.

---

## FUNCIONAMIENTO

### 1. Vistas Iniciales de la Aplicación

#### Formulario Inicial (Menú Principal)
Al arrancar la aplicación, se presenta el módulo principal con accesos directos y limpios hacia la gestión de cada interfaz.

<p align="center">
  <img width="280" alt="Formulario Inicial" src="https://github.com/user-attachments/assets/0a323e8a-f713-417a-a0e3-99ec9ee69df2" />
</p>

#### Formulario al Ingresar al Módulo de Clientes
Vista despejada que recopila los campos obligatorios del cliente y organiza el bloque operativo de botones CRUD en la sección inferior.

<p align="center">
  <img width="280" alt="Formulario de Clientes Vacio" src="https://github.com/user-attachments/assets/879d10b2-eaea-4b97-a0a2-4cae7be629ff" />
</p>

---

### 👥  CRUD DE CLIENTES

#### ➕ A. Operación: Crear Cliente
Ingreso estructurado de datos utilizando teclados adaptados según el tipo de campo (Numérico para IDs y Cédulas, Alfabético para nombres).

<p align="center">
  <img width="280" alt="Crear Cliente" src="https://github.com/user-attachments/assets/b0f0fe2f-5d3f-44ff-8f48-70d93b0bb0b4" />
</p>

#### Mensaje de Éxito al Crear el Cliente
Confirmación asíncrona mediante un cuadro de diálogo nativo tras persistir con éxito el registro en SQLite.

<p align="center">
  <img width="280" alt="Éxito al Crear Cliente" src="https://github.com/user-attachments/assets/5bc80c3b-e459-48b3-b950-096232b82c27" />
</p>

#### Validación: Control de Clientes con ID Ya Existente
El repositorio evalúa las llaves primarias antes de la inserción. Si el ID ya se encuentra ocupado, la app interrumpe la consulta previniendo errores de colisión.

<p align="center">
  <img width="280" alt="Error de ID Duplicado" src="https://github.com/user-attachments/assets/93a1b6a5-0077-46e4-8c2f-4afc406e7f23" />
</p>

#### Validación: Campos Obligatorios Vacíos
Control de cadenas nulas o con espacios en blanco para asegurar que campos clave como el ID y el Nombre no se guarden vacíos.

<p align="center">
  <img width="280" alt="Validación de Campos Vacíos" src="https://github.com/user-attachments/assets/b1149262-ceee-49cb-be9d-d84c6bf9cdd1" />
</p>

---

#### 🔍 B. Operación: Buscar por ID

#### Parámetro de Búsqueda
Entrada del ID único del cliente para disparar la consulta selectiva mediante Dapper.

<p align="center">
  <img width="280" alt="Búsqueda por ID" src="https://github.com/user-attachments/assets/95845f83-10af-409f-beea-e454a9ae4b03" />
</p>

#### Mensaje de Usuario Encontrado
Alerta nativa que valida la correcta coincidencia del registro consultado en las tablas locales.

<p align="center">
  <img width="280" alt="Usuario Encontrado Alerta" src="https://github.com/user-attachments/assets/faec8a10-8561-4d92-8eec-d5ccfe2775a3" />
</p>

#### Despliegue de Datos Recuperados
Los campos de texto del formulario se rellenan automáticamente con los estados recuperados de la base de datos.

<p align="center">
  <img width="280" alt="Pantalla de Datos Encontrados" src="https://github.com/user-attachments/assets/66bbccac-40c4-4304-afc4-ed4acf8703e9" />
</p>

#### Validación: Cliente No Encontrado
Control de nulos seguro. Si Dapper retorna vacío, la app notifica de manera amigable en vez de provocar un cierre inesperado por `NullReferenceException`.

<p align="center">
  <img width="280" alt="Usuario No Encontrado" src="https://github.com/user-attachments/assets/91e5f987-cac0-42b2-82d8-29eda72261ec" />
</p>

---

#### 📝 C. Operación: Actualizar Cliente

#### Edición en el Formulario
El usuario modifica cadenas o valores específicos del cliente recuperado de forma visual directa.

<p align="center">
  <img width="280" alt="Modificando Campos" src="https://github.com/user-attachments/assets/161561ce-f3b9-4035-9576-76a2c2b62909" />
</p>

#### Mensaje de Éxito al Actualizar
Notificación confirmando la correcta ejecución de la sentencia `UPDATE` de SQL en el repositorio local.

<p align="center">
  <img width="280" alt="Éxito de Actualización" src="https://github.com/user-attachments/assets/f735e3ec-4baf-4fcb-8195-d5d969199084" />
</p>

#### Comprobación de la Actualización (Nueva Búsqueda)
Se efectúa una nueva búsqueda con el mismo ID para comprobar que los cambios hayan persistido efectivamente.

<p align="center">
  <img width="280" alt="Buscando Datos Modificados" src="https://github.com/user-attachments/assets/9dfbe515-0736-4070-9061-a4cc55602dfc" />
</p>

#### Confirmación en Interfaz
Se visualizan reflejados los nuevos valores modificados de manera íntegra.

<p align="center">
  <img width="280" alt="Datos Actualizados Visibles" src="https://github.com/user-attachments/assets/9838a9de-2c15-490e-bf3f-b51fa3435ba2" />
</p>

---

#### 📋 D. Operación: Lista de Todos los Clientes

#### Invocación de Lista Completa
Acción del botón morado exclusivo diseñado para mapear de forma global la tabla.

<p align="center">
  <img width="280" alt="Botón Ver Todos" src="https://github.com/user-attachments/assets/f4be3816-8bb9-4f5c-8d09-3b85294314bc" />
</p>

#### Despliegue de Ventana Emergente Nativa (`DisplayActionSheet`)
Para evitar sobrecargar la pantalla con listas embebidas fijas, se despliega una hoja flotante que expone de forma concatenada todos los datos en un formato legible.

<p align="center">
  <img width="280" alt="Pantalla Emergente Ver Todos" src="https://github.com/user-attachments/assets/60697a72-40d5-4d55-81b1-4f075a4d6363" />
</p>

---

#### 🗑️ E. Operación: Eliminar Cliente

#### Selección del Registro a Eliminar
Ingreso del ID objetivo que se planea retirar físicamente del sistema.

<p align="center">
  <img width="280" alt="Eliminar Registro" src="https://github.com/user-attachments/assets/a1d92e36-f365-44b9-92c2-7c3958d5f7bb" />
</p>

#### Cuadro de Diálogo de Confirmación
Flujo de seguridad asíncrono que solicita al usuario corroborar la acción antes de ejecutar la directiva destructiva `DELETE`.

<p align="center">
  <img width="280" alt="Confirmación de Eliminación" src="https://github.com/user-attachments/assets/04303e67-5d7c-4553-9620-95ebc0ec7f5d" />
</p>

#### Mensaje de Éxito de Eliminación
Notificación emergente que verifica la remoción limpia del cliente en la base de datos.

<p align="center">
  <img width="280" alt="Éxito de Eliminación" src="https://github.com/user-attachments/assets/9d99b42d-a84a-447f-8702-94752faf139c" />
</p>

#### Auditoría Visual en Lista General
Se ejecuta nuevamente la vista general en donde se corrobora de forma efectiva la ausencia permanente del cliente previamente eliminado.

<p align="center">
  <img width="280" alt="Lista Actualizada sin Registro" src="https://github.com/user-attachments/assets/1c32df10-45c9-4f03-87ba-548908cdf31c" />
</p>

---

###  CRUD DE VEHÍCULOS

#### Formulario Inicial del Módulo de Vehículos
Vista de control técnico que recopila propiedades como Marca, Modelo, Placa, Año y el ID del cliente propietario para asentar el vínculo relacional.

<p align="center">
  <img width="276" height="655" alt="Pantalla Inicial Vehículos" src="https://github.com/user-attachments/assets/2196aefd-23d3-4fb2-8ec0-774bdaa5c674" />
</p>

---

#### ➕ A. Operación: Crear Vehículo
Llenado completo de las entradas con los datos técnicos de la unidad y su respectiva asociación a un ID de cliente válido.

<p align="center">
  <img width="276" height="655" alt="Llenar Datos Vehículo" src="https://github.com/user-attachments/assets/7757b78a-9f56-4ec9-8393-b6d04fe2d97a" />
</p>

#### Mensaje de Éxito al Registrar Vehículo
El repositorio ejecuta la inserción segura en SQLite y arroja el mensaje emergente de confirmación.

<p align="center">
  <img width="273" height="654" alt="Éxito al Crear Vehículo" src="https://github.com/user-attachments/assets/c49a6406-9522-46a2-9e63-e30f4589e05e" />
</p>

---

#### 🔍 B. Operación: Buscar Vehículo por ID

#### Parámetro de Consulta
Ingreso del identificador único de la unidad automotriz en la casilla correspondiente.

<p align="center">
  <img width="277" height="654" alt="Buscar Vehículo por ID" src="https://github.com/user-attachments/assets/5bc41f14-0e45-4b12-965b-91bb0343220b" />
</p>

#### VISTA MAESTRO DETALLE
Al completarse la búsqueda con éxito, el sistema realiza internamente un cruce de datos y presenta una ventana informativa unificada que detalla las características del auto y expone la identidad del Propietario (Nombre y Cédula).

<p align="center">
  <img width="275" height="652" alt="Pantalla Maestro Detalle" src="https://github.com/user-attachments/assets/0ac28085-c664-4c6b-9034-9de52d14faa1" />
</p>

#### Inyección Automática en Campos
Simultáneamente, el formulario de la pantalla principal se rellena de forma íntegra con todos los atributos recuperados de la unidad consultada.

<p align="center">
  <img width="278" height="653" alt="Campos Rellenados de Vehículo" src="https://github.com/user-attachments/assets/2f049e12-2034-4100-bf79-6c48e99f5e2f" />
</p>

---

#### 📝 C. Operación: Actualizar Vehículo

#### Edición de Atributos
El operador modifica campos como la Marca, Modelo, Año o Placa de manera directa sobre la interfaz nativa.

<p align="center">
  <img width="275" height="655" alt="Actualizar Campos" src="https://github.com/user-attachments/assets/b38a6f58-916f-422c-ac3f-006618a83251" />
</p>

#### Mensaje de Éxito al Actualizar
Confirmación asíncrona verificando el correcto guardado de los nuevos valores en la base de datos local.

<p align="center">
  <img width="274" height="654" alt="Éxito Actualizar Vehículo" src="https://github.com/user-attachments/assets/8319377c-e4eb-4324-beaa-d15c66c96d50" />
</p>

---

#### ⚠️ Validación Crítica: Control de Llave Foránea (Foreign Key Failed)
Si se intenta registrar o cambiar un vehículo asignándole un `Id Cliente` que **no existe** o fue eliminado del sistema, la aplicación intercepta el flujo lógicamente y emite un cuadro de diálogo preventivo, evitando errores fatales o cierres inesperados de la aplicación.

<p align="center">
  <img width="276" height="662" alt="Manejo de Error Cliente Inexistente" src="https://github.com/user-attachments/assets/e529c58f-c416-40b0-bc74-f446401e7866" />
</p>

---

#### 🗑️ D. Operación: Eliminar Vehículo

#### Confirmación del Borrado
Al pulsar el control de eliminación, se activa el flujo de diálogo de doble verificación para evitar pérdidas accidentales.

<p align="center">
  <img width="278" height="655" alt="Eliminar Vehículo Confirmación" src="https://github.com/user-attachments/assets/116c4615-8862-47d4-8a2f-18305db28723" />
</p>

#### Mensaje de Éxito de Eliminación
Notificación emergente indicando que el registro de la unidad móvil ha sido removido físicamente de SQLite de manera exitosa.

<p align="center">
  <img width="274" height="647" alt="Éxito de Vehículo Eliminado" src="https://github.com/user-attachments/assets/deb8d867-22ca-477f-8b1b-8383dac17746" />
</p>

---

#### 📋 E. Operación: Listado de Todos los Vehículos
Invocación a través del botón general que procesa la colección entera del repositorio y la proyecta limpiamente sobre una interfaz flotante nativa del sistema operativo (`DisplayActionSheet`), manteniendo optimizada el área principal de trabajo.

<p align="center">
  <img width="271" height="650" alt="Listado General de Vehículos" src="https://github.com/user-attachments/assets/aaa899ee-6090-40f3-aad2-b496394029ae" />
</p>
