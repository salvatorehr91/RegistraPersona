# 📘 API de registro de personas y alumnos (ASP.NET Core 11)

## 🔹 Descripción general

Esta API REST, desarrollada en **ASP.NET Core 11** (`net8.0`), expone dos controladores CRUD:

- **`/Persona`** — registro de personas en memoria (`PersonaService`, lista estática con datos de ejemplo; no persiste en base de datos).
- **`/Alumnos`** — registro de alumnos en **SQL Server** con Entity Framework Core, incluyendo un endpoint que inserta mediante el procedimiento almacenado `SPINS_ESTUDIANTE`.

## 🔹 Endpoints disponibles

### Persona (en memoria)

| Método | Endpoint | Descripción | Ejemplo de uso |
| --- | --- | --- | --- |
| **GET** | `/Persona` | Obtiene la lista completa de personas | `GET /Persona` |
| **GET** | `/Persona/{id}` | Obtiene una persona específica por su ID | `GET /Persona/1` |
| **POST** | `/Persona` | Registra una nueva persona | `POST /Persona` |
| **PUT** | `/Persona/{id}` | Actualiza los datos de una persona existente | `PUT /Persona/1` |
| **DELETE** | `/Persona/{id}` | Elimina una persona por su ID | `DELETE /Persona/1` |

### Alumnos (SQL Server)

| Método | Endpoint | Descripción | Ejemplo de uso |
| --- | --- | --- | --- |
| **GET** | `/Alumnos` | Obtiene la lista completa de alumnos | `GET /Alumnos` |
| **GET** | `/Alumnos/{matricula}` | Obtiene un alumno por su matrícula | `GET /Alumnos/1001` |
| **POST** | `/Alumnos` | Registra un alumno con Entity Framework Core | `POST /Alumnos` |
| **POST** | `/Alumnos/sp` | Registra un alumno con el procedimiento almacenado `SPINS_ESTUDIANTE` y devuelve la matrícula generada | `POST /Alumnos/sp` |
| **PUT** | `/Alumnos/{matricula}` | Actualiza los datos de un alumno existente | `PUT /Alumnos/1001` |
| **DELETE** | `/Alumnos/{matricula}` | Elimina un alumno por su matrícula | `DELETE /Alumnos/1001` |

---

## 🔹 Modelos de datos

Persona (`DtoPersona/Models/Persona.cs`):

```csharp
public class Persona
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string APaterno { get; set; }
    public required string AMaterno { get; set; }
    public required string Estatus { get; set; }
}
```

Alumno (`Models/DTOESTUDIANTE.cs`, tabla `DTOESTUDIANTE`):

```csharp
public class DTOESTUDIANTE
{
    public int IDALUMNO { get; set; }
    public required string VNOMBRE { get; set; }
    public required string VAPATERNO { get; set; }
    public required string VAMATERNO { get; set; }
    public DateTime DNACIMIENTO { get; set; }
    public required string VSTATUS { get; set; }

    [Key]
    public int VMATRICULA { get; set; } // matrícula generada en la base de datos
}
```

---

## 🔹 Ejemplos de peticiones

### ➡️ Crear persona (POST)

```http
POST /Persona
Content-Type: application/json

{
  "nombre": "Juan",
  "aPaterno": "Pérez",
  "aMaterno": "López",
  "estatus": "A"
}
```

### ➡️ Obtener persona (GET)

```http
GET /Persona/1
```

### ➡️ Actualizar persona (PUT)

```http
PUT /Persona/1
Content-Type: application/json

{
  "id": 1,
  "nombre": "Juan",
  "aPaterno": "Pérez",
  "aMaterno": "López",
  "estatus": "A"
}
```

### ➡️ Eliminar persona (DELETE)

```http
DELETE /Persona/1
```

### ➡️ Crear alumno vía procedimiento almacenado (POST)

```http
POST /Alumnos/sp
Content-Type: application/json

{
  "vnombre": "Juan",
  "vapaterno": "Pérez",
  "vamaterno": "López",
  "dnacimiento": "2000-01-15T00:00:00",
  "vstatus": "A"
}
```

---

## 🔹 Respuestas de la API

- 200 OK → Operación exitosa.
- 201 Created → Registro creado correctamente.
- 204 No Content → Alumno eliminado correctamente.
- 400 Bad Request → Datos inválidos.
- 404 Not Found → Registro no encontrado.
- 500 Internal Server Error → Error en el servidor.

---

## 🔹 Notas técnicas

- `PersonaController` trabaja sobre una lista en memoria (`PersonaService`); los datos se pierden al reiniciar la API.
- `AlumnosController` hereda de `ControllerBase` y utiliza Entity Framework Core (`ConexionSqlServer`) para interactuar con SQL Server; el endpoint `POST /Alumnos/sp` ejecuta el procedimiento almacenado `SPINS_ESTUDIANTE` con `FromSqlInterpolated`.
- La base de datos **no** se crea con migraciones de Entity Framework: se crea con el script `BaseSQL/Base&Sp.sql`, que define la tabla `DTOESTUDIANTE` y el procedimiento almacenado.
- La API incluye Swagger/OpenAPI (Swashbuckle), activo solo en el entorno de desarrollo.
- La cadena de conexión se lee de `ConnectionStrings:SqlConnection` en `appsettings.json`.

---

## 🔹 Prerrequisitos

- SDK de .NET 11.
- SQL Server (solo para los endpoints de `/Alumnos`; `/Persona` funciona sin base de datos).

## 🔹 Configuración y ejecución

1. Clonar el repositorio:

```bash
git clone https://github.com/salvatorehr91/RegistraPersona.git
cd RegistraPersona
```

2. Crear la base de datos ejecutando el script `BaseSQL/Base&Sp.sql` en SQL Server (ajusta el nombre de la base en el `USE` del script).

3. Configurar la cadena de conexión en `appsettings.json` (no subas contraseñas reales al repositorio; usa User Secrets o variables de entorno):

```json
"ConnectionStrings": {
  "SqlConnection": "Server=TU_SERVIDOR;Database=TU_BASE;Trusted_Connection=True;TrustServerCertificate=True"
}
```

4. Levantar el proyecto:

```bash
dotnet run
```

## 🔹 Documentación interactiva (Swagger)

En desarrollo, Swagger queda disponible en la ruta `/swagger` del perfil de ejecución. Con el perfil `https` de `Properties/launchSettings.json`:

URL: `https://localhost:7087/swagger`
