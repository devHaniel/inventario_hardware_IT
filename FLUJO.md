# Flujo y modulos del inventario de hardware

Esta API registra el hardware, sus caracteristicas principales y su ubicacion actual. Esta desarrollada con ASP.NET Core, Entity Framework Core y PostgreSQL.

## Relacion general

```text
Marca
  |
  +-- Modelo ----+
                 |
Tipo de equipo --+--> Equipo <-- Ubicacion
                 |
Estado del equipo+
```

Cada equipo requiere:

- Una marca.
- Un modelo asociado a esa marca.
- Un tipo de equipo.
- Un estado actual.
- Una ubicacion fisica.

Un equipo no se puede registrar hasta que existan todos los registros asociados. El codigo del equipo debe ser unico.

## Flujo recomendado para registrar datos

Siga este orden al cargar el sistema por primera vez:

1. Crear marcas.
2. Crear modelos y asignarles una marca.
3. Crear tipos de equipo.
4. Crear estados de equipo.
5. Crear ubicaciones.
6. Crear equipos y relacionarlos con todos los registros anteriores.

Ejemplo:

```text
Marca: Dell
Modelo: Latitude 5420
Tipo: Laptop
Estado: Disponible
Ubicacion: Piso 2, sala 201, escritorio 4
Equipo: LAP-001
```

## Preparacion del entorno

Levante PostgreSQL con Docker Compose:

```powershell
docker compose up -d
```

La base configurada es `monitor_equipos` y el puerto publicado es `5433`.

Configure la base con Entity Framework:

```powershell
dotnet ef database update
dotnet run
```

Cuando se ejecuta en modo Development, la interfaz de Swagger esta disponible en la ruta `/swagger`.

## Modulo Marca

Ruta base: `/api/Marca`

Una marca representa el fabricante o proveedor de los equipos. Por ejemplo: Dell, HP o Lenovo.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Nombre` | texto | Nombre de la marca |

Ejemplo para crear una marca:

```json
POST /api/Marca

{
  "nombre": "Dell"
}
```

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Marca` | Lista todas las marcas |
| `GET` | `/api/Marca/{id}` | Obtiene una marca por identificador |
| `POST` | `/api/Marca` | Crea una marca |
| `PUT` | `/api/Marca/{id}` | Actualiza una marca |
| `DELETE` | `/api/Marca/{id}` | Elimina una marca |

Dependencia: una marca no debe eliminarse si todavia tiene modelos que la utilizan.

## Modulo Modelo

Ruta base: `/api/Modelo`

Un modelo identifica una version o configuracion comercial de una marca. Ejemplo: Dell Latitude 5420 o HP EliteBook 840.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Nombre` | texto | Nombre del modelo |
| `MarcaId` | entero | Identificador de la marca existente |

Ejemplo para crear un modelo:

```json
POST /api/Modelo

{
  "nombre": "Latitude 5420",
  "marcaId": 1
}
```

El API valida que `marcaId` exista antes de crear o actualizar el modelo.

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Modelo` | Lista todos los modelos |
| `GET` | `/api/Modelo/{id}` | Obtiene un modelo por identificador |
| `POST` | `/api/Modelo` | Crea un modelo asociado a una marca |
| `PUT` | `/api/Modelo/{id}` | Cambia el nombre o la marca |
| `DELETE` | `/api/Modelo/{id}` | Elimina un modelo |

## Modulo Tipo de equipo

Ruta base: `/api/TipoEquipo`

Clasifica el uso o la categoria del equipo. Ejemplos: Laptop, escritorio, impresora, monitor, servidor o switch.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Codigo` | texto | Codigo generado, con formato `TIP-{id}` |
| `Nombre` | texto | Nombre del tipo |

Ejemplo:

```json
POST /api/TipoEquipo

{
  "nombre": "Laptop"
}
```

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/TipoEquipo` | Lista todos los tipos |
| `GET` | `/api/TipoEquipo/{codigo}` | Busca un tipo por codigo |
| `POST` | `/api/TipoEquipo` | Crea un tipo y genera su codigo |
| `PUT` | `/api/TipoEquipo/{codigo}` | Actualiza el nombre |
| `DELETE` | `/api/TipoEquipo/{codigo}` | Elimina por codigo |
| `DELETE` | `/api/TipoEquipo/{id}` | Elimina por identificador |

## Modulo Estado de equipo

Ruta base: `/api/EstadoEquipo`

Representa la situacion operacional de un equipo. Ejemplos: Disponible, asignado, mantenimiento, reparacion o baja.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Codigo` | texto | Codigo generado, con formato `EST-{id}` |
| `Nombre` | texto | Nombre del estado |

Ejemplo:

```json
POST /api/EstadoEquipo

{
  "nombre": "Disponible"
}
```

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/EstadoEquipo` | Lista todos los estados |
| `GET` | `/api/EstadoEquipo/{codigo}` | Busca un estado por codigo |
| `POST` | `/api/EstadoEquipo` | Crea un estado y genera su codigo |
| `PUT` | `/api/EstadoEquipo/{codigo}` | Actualiza el nombre |
| `DELETE` | `/api/EstadoEquipo/{codigo}` | Elimina un estado |

## Modulo Ubicacion

Ruta base: `/api/Ubicacion`

Describe donde se encuentra fisicamente un equipo.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Codigo` | texto | Codigo generado, con formato `UBI-{id}` |
| `Piso` | texto | Piso o nivel |
| `Salon` | texto | Salon, aula, oficina o area |
| `UbicacionFisica` | texto | Lugar exacto dentro del salon |
| `Descripcion` | texto | Informacion adicional |

Ejemplo:

```json
POST /api/Ubicacion

{
  "piso": "2",
  "salon": "201",
  "ubicacionFisica": "Escritorio 4",
  "descripcion": "Laboratorio de sistemas"
}
```

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Ubicacion` | Lista todas las ubicaciones |
| `GET` | `/api/Ubicacion/{codigo}` | Busca una ubicacion por codigo |
| `POST` | `/api/Ubicacion` | Crea una ubicacion y genera su codigo |
| `PUT` | `/api/Ubicacion/{codigo}` | Actualiza los datos de ubicacion |
| `DELETE` | `/api/Ubicacion/{codigo}` | Elimina por codigo |
| `DELETE` | `/api/Ubicacion/{id}` | Elimina por identificador |

## Modulo Equipo

Ruta base: `/api/Equipo`

El equipo es el registro central del inventario. Vincula todos los catalogos y contiene la informacion particular de un activo.

Campos:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Codigo` | texto | Codigo unico del activo |
| `Nombre` | texto | Nombre visible del equipo |
| `Serie` | texto | Numero de serie del fabricante |
| `Descripcion` | texto | Observaciones o especificaciones |
| `ModeloId` | entero | Modelo existente |
| `UbicacionId` | entero | Ubicacion existente |
| `TipoEquipoId` | entero | Tipo de equipo existente |
| `EstadoEquipoId` | entero | Estado actual existente |

Ejemplo completo:

```json
POST /api/Equipo

{
  "codigo": "LAP-001",
  "nombre": "Laptop laboratorio",
  "serie": "SERIE-DE-EJEMPLO",
  "descripcion": "Intel Core i5, 16 GB RAM, 512 GB SSD",
  "modeloId": 1,
  "ubicacionId": 1,
  "tipoEquipoId": 1,
  "estadoEquipoId": 1
}
```

Antes de crear o actualizar el equipo, el API verifica que existan:

- El modelo indicado por `ModeloId`.
- La ubicacion indicada por `UbicacionId`.
- El tipo indicado por `TipoEquipoId`.
- El estado indicado por `EstadoEquipoId`.

Ademas, el codigo no puede repetirse. Si ya existe otra unidad con el mismo codigo, el API responde con conflicto.

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Equipo` | Lista todos los equipos |
| `GET` | `/api/Equipo/{id}` | Busca un equipo por identificador |
| `GET` | `/api/Equipo/codigo/{codigo}` | Busca un equipo por codigo |
| `POST` | `/api/Equipo` | Crea un equipo |
| `PUT` | `/api/Equipo/{id}` | Actualiza un equipo |
| `DELETE` | `/api/Equipo/{id}` | Elimina un equipo |

## Ejemplo de carga completa

Una carga inicial podria realizarse en este orden:

```text
1. POST /api/Marca       { "nombre": "Dell" }
2. POST /api/Modelo      { "nombre": "Latitude 5420", "marcaId": 1 }
3. POST /api/TipoEquipo  { "nombre": "Laptop" }
4. POST /api/EstadoEquipo { "nombre": "Disponible" }
5. POST /api/Ubicacion   { "piso": "2", "salon": "201", "ubicacionFisica": "Escritorio 4", "descripcion": "Laboratorio" }
6. POST /api/Equipo      { "codigo": "LAP-001", "nombre": "Laptop laboratorio", "serie": "SERIE-001", "descripcion": "Equipo asignado al laboratorio", "modeloId": 1, "ubicacionId": 1, "tipoEquipoId": 1, "estadoEquipoId": 1 }
```

Al finalizar, el equipo queda asociado al modelo `Latitude 5420`, a la marca `Dell`, al tipo `Laptop`, al estado `Disponible` y a la ubicacion registrada.

## Respuestas importantes

- `200 OK`: consulta o actualizacion exitosa.
- `201 Created`: registro creado.
- `204 No Content`: actualizacion o eliminacion sin contenido de respuesta.
- `400 Bad Request`: datos invalidos o referencia inexistente.
- `404 Not Found`: registro no encontrado.
- `409 Conflict`: codigo de equipo duplicado.
- `500 Internal Server Error`: error interno durante la operacion.
