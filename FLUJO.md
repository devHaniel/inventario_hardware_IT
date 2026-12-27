# Flujo y modulos del inventario de hardware

Esta API registra el hardware, sus caracteristicas principales y su ubicacion actual. Esta desarrollada con ASP.NET Core, Entity Framework Core y PostgreSQL.

## Punto actual del desarrollo

El backend ya incluye catalogos, equipos, cambio de ubicacion con historial, dashboard, registro masivo de equipos y mantenimientos asociados a uno o varios equipos.

Siguientes pasos:

1. Aplicar las migraciones con `dotnet ef database update` usando la conexion de desarrollo local.
2. Conectar el frontend con el dashboard, modelos por marca, registro masivo y mantenimientos.
3. Probar los flujos completos contra PostgreSQL, incluyendo respuestas parciales del registro masivo.

La configuracion local de conexion a la base de datos no debe subirse al repositorio.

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
7. Programar mantenimientos para uno o varios equipos.

Ejemplo:

```text
Marca: Dell
Modelo: Latitude 5420
Tipo: Laptop
Estado: Disponible
Ubicacion: Piso 2, sala 201, escritorio 4
Equipo: LAP-001
```

El codigo de equipo lo genera el backend con el formato `EQU-{Id}`. No se envia `codigo` al crear un equipo.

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
| `GET` | `/api/Modelo/marca/{marcaId}` | Lista los modelos de una marca |
| `GET` | `/api/Modelo/{id}` | Obtiene un modelo por identificador |
| `POST` | `/api/Modelo` | Crea un modelo asociado a una marca |
| `PUT` | `/api/Modelo/{id}` | Cambia el nombre o la marca |
| `DELETE` | `/api/Modelo/{id}` | Elimina un modelo |

El listado general se ordena por marca descendente y despues por nombre de modelo descendente. El endpoint por marca ordena los modelos de esa marca por nombre descendente.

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

Al iniciar la API se crean los estados `En reparacion` y `Sin asignar` si faltan. Sus codigos siguen el patron `EST-{Id}`; si ya existe `EST-1`, los nuevos estados usan sus propios IDs y no reutilizan ese codigo.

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
| `Activo` | booleano | Indica si el equipo sigue activo en el inventario |

Ejemplo completo:

```json
POST /api/Equipo

{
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
| `POST` | `/api/equipos/bulk` | Registra varios equipos y devuelve resultado por fila |
| `PATCH` | `/api/Equipo/{id}/ubicacion` | Cambia la ubicacion y agrega un evento al historial |
| `PUT` | `/api/Equipo/{id}` | Actualiza un equipo |
| `DELETE` | `/api/Equipo/{id}` | Elimina un equipo |

El endpoint masivo recibe un objeto con una coleccion `equipos`. Valida cada fila y sus referencias; registra los equipos validos y devuelve los errores de los rechazados sin cancelar el resto. El limite predeterminado es 100 registros y se puede configurar con `BulkEquipos:MaxRecordsPerRequest` o la variable `BulkEquipos__MaxRecordsPerRequest`.

Ejemplo:

```json
POST /api/equipos/bulk

{
  "equipos": [
    {
      "nombre": "Laptop laboratorio",
      "serie": "SERIE-001",
      "descripcion": "Equipo para laboratorio",
      "modeloId": 1,
      "ubicacionId": 1,
      "tipoEquipoId": 1,
      "estadoEquipoId": 1,
      "activo": true
    }
  ]
}
```

La respuesta contiene `totalProcesados`, `totalExitosos`, `totalRechazados` y `resultados`. Cada fila informa `numeroFila`, `codigoEquipo`, `estadoRegistro` y `mensajeError`. El codigo se genera como `EQU-{Id}` usando los IDs reservados por PostgreSQL. Las solicitudes vacias o sobre el limite responden `400 Bad Request`; un lote con filas validas e invalidas devuelve `200 OK` con el resultado de cada fila.

El cambio de ubicacion tambien se puede hacer por separado con `PATCH /api/Equipo/{id}/ubicacion` y un cuerpo `{ "ubicacionId": 2 }`. El cambio y el evento `Cambio de ubicacion` se guardan con los IDs de ubicacion anterior y nueva. Si la ubicacion no cambia, no se agrega otro evento.

## Modulo Dashboard

Ruta base: `/api/Dashboard`

`GET /api/Dashboard` devuelve el total de equipos, los conteos de activos e inactivos, la cantidad de equipos por cada estado y los cinco eventos mas recientes del historial. Cada evento incluye el codigo y nombre del equipo.

## Modulo Mantenimiento

Ruta base: `/api/Mantenimiento`

Un mantenimiento puede incluir varios equipos. La fecha programada, inicio, fin, estado, prioridad, costo, observaciones y tipo son compartidos por todos los equipos asociados. `Tipo` acepta `Preventivo` o `Correctivo`.

Campos principales:

| Campo | Tipo | Descripcion |
|---|---|---|
| `EquipoIds` | lista de enteros | Equipos incluidos en el mantenimiento |
| `Descripcion` | texto | Trabajo programado |
| `FechaProgramada` | fecha con zona horaria | Fecha obligatoria del mantenimiento |
| `FechaInicio`, `FechaFin` | fechas opcionales | Periodo real del trabajo |
| `Estado` | texto | Estado del mantenimiento |
| `Prioridad` | texto | Prioridad |
| `Costo` | decimal | Costo compartido |
| `Observaciones` | texto | Notas adicionales |
| `Tipo` | texto | `Preventivo` o `Correctivo` |

Ejemplo:

```json
POST /api/Mantenimiento

{
  "equipoIds": [1, 2, 3],
  "descripcion": "Mantenimiento preventivo del laboratorio",
  "fechaProgramada": "2027-01-15T09:00:00Z",
  "fechaInicio": null,
  "fechaFin": null,
  "estado": "Programado",
  "prioridad": "Media",
  "costo": 0,
  "observaciones": "",
  "tipo": "Preventivo"
}
```

En `PUT`, `equipoIds` representa la lista completa de equipos que deben quedar asociados; los IDs omitidos se desvinculan. `equipoId` individual se sigue aceptando para solicitudes antiguas.

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Mantenimiento` | Lista los mantenimientos |
| `GET` | `/api/Mantenimiento/{id}` | Obtiene un mantenimiento |
| `GET` | `/api/Mantenimiento/equipo/{equipoId}` | Lista mantenimientos asociados a un equipo |
| `POST` | `/api/Mantenimiento` | Crea un mantenimiento para uno o varios equipos |
| `PUT` | `/api/Mantenimiento/{id}` | Actualiza los datos y la lista completa de equipos |
| `DELETE` | `/api/Mantenimiento/{id}` | Elimina el mantenimiento |

La relacion entre equipos y mantenimientos usa una tabla intermedia. Las migraciones copian las asociaciones existentes antes de reemplazar la relacion de un solo equipo.

## Ejemplo de carga completa

Una carga inicial podria realizarse en este orden:

```text
1. POST /api/Marca       { "nombre": "Dell" }
2. POST /api/Modelo      { "nombre": "Latitude 5420", "marcaId": 1 }
3. POST /api/TipoEquipo  { "nombre": "Laptop" }
4. POST /api/EstadoEquipo { "nombre": "Disponible" }
5. POST /api/Ubicacion   { "piso": "2", "salon": "201", "ubicacionFisica": "Escritorio 4", "descripcion": "Laboratorio" }
6. POST /api/Equipo      { "nombre": "Laptop laboratorio", "serie": "SERIE-001", "descripcion": "Equipo asignado al laboratorio", "modeloId": 1, "ubicacionId": 1, "tipoEquipoId": 1, "estadoEquipoId": 1 }
```

Al finalizar, el equipo queda asociado al modelo `Latitude 5420`, a la marca `Dell`, al tipo `Laptop`, al estado `Disponible` y a la ubicacion registrada.

## Respuestas importantes

- `200 OK`: consulta, actualizacion, cambio de ubicacion o resultado del registro masivo.
- `201 Created`: registro individual creado.
- `204 No Content`: eliminacion exitosa.
- `400 Bad Request`: datos invalidos o referencia inexistente.
- `404 Not Found`: registro no encontrado.
- `409 Conflict`: codigo de equipo duplicado.
- `500 Internal Server Error`: error interno durante la operacion.

## Modulo Reparacion

Ruta base: `/api/Reparacion`

Cada equipo puede tener varias reparaciones. Una reparacion puede estar activa mientras el equipo esta pendiente de solucion y puede cerrarse al registrar su fecha de salida.

Campos principales:

| Campo | Tipo | Descripcion |
|---|---|---|
| `Id` | entero | Identificador generado automaticamente |
| `Codigo` | texto | Codigo generado con formato `REP-{id}` |
| `EquipoId` | entero | Equipo que recibe la reparacion |
| `FechaIngreso` | fecha | Entrada a reparacion |
| `FechaSalida` | fecha, opcional | Fecha en que se completa |
| `Motivo` | texto | Problema reportado |
| `Diagnostico` | texto | Diagnostico tecnico |
| `Solucion` | texto | Trabajo realizado |
| `Tecnico` | texto | Responsable |
| `Costo` | decimal | Costo de la reparacion |
| `Activo` | booleano | Indica si la reparacion continua abierta |

Ejemplo:

```json
POST /api/Reparacion

{
  "equipoId": 1,
  "motivo": "No enciende",
  "diagnostico": "Fuente de alimentacion defectuosa",
  "solucion": "Fuente reemplazada",
  "tecnico": "Tecnico de sistemas",
  "costo": 85.50
}
```

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/Reparacion` | Lista todas las reparaciones |
| `GET` | `/api/Reparacion/{id}` | Obtiene una reparacion |
| `GET` | `/api/Reparacion/equipo/{equipoId}` | Lista el historial de reparaciones de un equipo |
| `POST` | `/api/Reparacion` | Registra una reparacion |
| `PUT` | `/api/Reparacion/{id}` | Actualiza o cierra una reparacion |
| `DELETE` | `/api/Reparacion/{id}` | Elimina una reparacion |

Al crear una reparacion se agrega automaticamente un evento al historial del equipo. Al poner `activo` en `false` durante una actualizacion, se establece `FechaSalida`.

## Modulo Historial de equipo

Ruta base: `/api/HistorialEquipo`

El historial conserva eventos cronologicos y no reemplaza el estado actual del equipo.

Eventos automaticos:

- `Creacion`: cuando se registra el equipo.
- `Cambio de ubicacion`: cuando cambia `UbicacionId`.
- `Cambio de estado`: cuando cambia `EstadoEquipoId`.
- `Activacion` o `Baja`: cuando cambia el campo `Activo`.
- `Reparacion`: cuando se crea una reparacion.
- `Reparacion finalizada` o `Reparacion reabierta`: cuando cambia el estado de una reparacion.
- Los cambios de ubicacion incluyen `UbicacionAnteriorId` y `UbicacionNuevaId`.

El dashboard incluye los cinco eventos mas recientes. Se consultan todos los eventos o los de un equipo con las rutas siguientes:

Operaciones:

| Metodo | Ruta | Accion |
|---|---|---|
| `GET` | `/api/HistorialEquipo` | Lista el historial completo |
| `GET` | `/api/HistorialEquipo/equipo/{equipoId}` | Lista el historial de un equipo |

## Activos

El equipo incluye el campo `Activo`:

- `true`: el equipo sigue formando parte del inventario activo.
- `false`: el equipo fue dado de baja o retirado, pero se conserva su historial.

La baja no elimina el equipo ni sus reparaciones. Se registra en el historial mediante `PUT /api/Equipo/{id}`.
