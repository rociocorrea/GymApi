# GymApi

API REST desarrollada con ASP.NET Core y .NET 10 para la gestión de estudiantes, entrenadores y rutinas de entrenamiento.

## Tecnologías

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Swagger / OpenAPI
- Git

## Objetivo

Desarrollar una API para que un gimnasio pueda gestionar sus estudiantes, entrenadores y rutinas de entrenamiento.

El proyecto se desarrolla desde cero como práctica para profundizar en:

- Desarrollo de APIs REST.
- ASP.NET Core.
- Arquitectura por capas.
- Dependency Injection.
- Entity Framework Core.
- SQL Server.
- DTOs.
- Validaciones.
- Autenticación y autorización.
- Docker.

## Fases del proyecto

### Fase 1 — Modelo y funcionalidad básica

Entidades principales:

- Student
- Trainer
- WorkoutPlan
- Exercise

Objetivos:

- Crear la estructura del dominio.
- Crear Controllers.
- Implementar operaciones CRUD.
- Configurar relaciones entre entidades.
- Incorporar Entity Framework Core.
- Conectar con SQL Server.

### Fase 2 — Authentication y Authorization

Objetivos:

- Incorporar autenticación.
- Incorporar autorización.
- Comprender JWT.
- Trabajar con usuarios, roles y/o claims.
- Integrar Authentication y Authorization al HTTP Request Pipeline.
- Comprender el orden de los middleware relacionados con seguridad.

### Fase 3 — Middleware personalizado

Objetivos:

- Comprender en profundidad cómo funciona un middleware.
- Crear middleware personalizado.
- Implementar funcionalidades complementarias de seguridad o procesamiento de requests.
- Comprender cómo un middleware puede interceptar una request y decidir si continúa su procesamiento.

### Fase 4 — Docker

Objetivos:

- Containerizar la API.
- Comprender Dockerfile.
- Ejecutar la API dentro de un contenedor.
- Conectar la API con SQL Server mediante Docker.
- Comprender conceptos básicos de containerización y deployment.

## Estructura del proyecto

> Esta sección se irá completando a medida que se construya la aplicación.

```text
GymApi/
│
├── Controllers/
├── Services/
├── DTOs/
├── Models/
├── Data/
├── Interfaces/
├── Migrations/
│
├── Program.cs
├── appsettings.json
└── GymApi.csproj
```

## Conceptos aprendidos

### .NET CLI

.NET CLI (Command-Line Interface) es la interfaz de línea de comandos que permite interactuar con el SDK de .NET para crear, ejecutar, compilar, probar y administrar proyectos.

Algunos comandos utilizados:

```bash
dotnet new webapi -n GymApi
dotnet run
dotnet build
dotnet test
```

### ASP.NET Core Web API

ASP.NET Core es el framework de Microsoft para desarrollar aplicaciones web sobre .NET.

Una Web API desarrollada con ASP.NET Core permite exponer endpoints HTTP para que clientes puedan comunicarse con la aplicación, generalmente intercambiando datos en formato JSON.

### Program.cs

`Program.cs` es el punto de entrada de la aplicación y contiene la configuración inicial de la aplicación ASP.NET Core.

Entre otras responsabilidades, permite:

- Crear y configurar la aplicación.
- Registrar servicios en Dependency Injection.
- Configurar middleware.
- Configurar endpoints.
- Iniciar la aplicación.

### HTTP Request Pipeline

El HTTP Request Pipeline es la secuencia de componentes que procesa una solicitud HTTP desde que ingresa a una aplicación ASP.NET Core hasta que se genera la respuesta.

Los componentes que forman esta cadena se denominan middleware.

Conceptualmente:

```text
HTTP Request
     ↓
  Middleware
     ↓
  Middleware
     ↓
  Middleware
     ↓
   Endpoint
     ↓
HTTP Response
```

El orden de los componentes dentro del pipeline es importante porque cada middleware puede procesar la solicitud antes de pasarla al siguiente componente, modificar la respuesta o incluso detener el procesamiento.

### Middleware

Un middleware es un componente de software que participa en el procesamiento de las solicitudes y respuestas HTTP dentro del pipeline de ASP.NET Core.

Un middleware puede:

- Ejecutar lógica antes de que la solicitud continúe.
- Pasar la solicitud al siguiente componente del pipeline.
- Ejecutar lógica después de que el siguiente componente termine.
- Modificar la solicitud o la respuesta.
- Interrumpir el pipeline y generar una respuesta.

Ejemplo:

```csharp
app.UseHttpsRedirection();
```

`UseHttpsRedirection()` agrega/configura middleware en el HTTP Request Pipeline para redirigir solicitudes HTTP a HTTPS cuando corresponde.

### Minimal API

Minimal APIs es un modelo de ASP.NET Core para definir endpoints HTTP con una estructura mínima, sin necesidad de utilizar Controllers.

Ejemplo:

```csharp
app.MapGet("/api/students", () =>
{
    return "Student list";
});
```

`Program.cs` puede contener la configuración de la aplicación, middleware y endpoints de Minimal API. Por lo tanto, `Program.cs` no es en sí mismo una Minimal API.

### Controllers

Los Controllers reciben y procesan las solicitudes HTTP dirigidas a los endpoints de la API.

En ASP.NET Core Web API permiten organizar las operaciones de cada recurso y devolver respuestas HTTP al cliente.

En este proyecto se utilizan Controllers para implementar las operaciones CRUD de Student y Trainer.

### Services

> Pendiente de desarrollar.

### DTOs

Data Transfer Objects (DTOs) son objetos utilizados para transportar datos entre el cliente y la API.

Permiten definir qué información recibe y devuelve cada endpoint, evitando exponer directamente los modelos internos de la aplicación.

En este proyecto se utilizan DTOs para las solicitudes y respuestas de Student y Trainer.

### Entity Framework Core

Entity Framework Core (EF Core) es un ORM (Object-Relational Mapper) para .NET que permite trabajar con bases de datos relacionales utilizando objetos y clases de C#, sin necesidad de escribir manualmente todas las consultas SQL.

Permite mapear modelos de la aplicación a tablas de la base de datos y administrar operaciones CRUD.

En este proyecto se utiliza:

- Entity Framework Core 10.
- SQL Server como proveedor de base de datos.
- Enfoque Code First para definir la estructura de la base de datos a partir de los modelos.
- Migrations para versionar y aplicar cambios en el esquema de la base de datos.

#### Paquetes instalados

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.1

dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.1
```

### Dependency Injection

> Pendiente de desarrollar.

### Migrations

Las migrations de Entity Framework Core permiten mantener sincronizado el esquema de la base de datos con los cambios realizados en los modelos de la aplicación.

Se utiliza la herramienta `dotnet-ef` para crear y aplicar migraciones.

Instalación de la herramienta:

```bash
dotnet tool install --global dotnet-ef --version 10.0.1
```

Verificación de la versión:

```bash
dotnet ef --version
```

> La primera migración y su aplicación a la base de datos están pendientes.

### Seguridad de dependencias

Durante la configuración de Entity Framework Core se detectaron vulnerabilidades en el paquete transitivo `System.Security.Cryptography.Pkcs`.

Se utilizaron comandos de NuGet para identificar las dependencias vulnerables y rastrear qué paquetes incorporaban dicha dependencia:

```bash
dotnet list package --vulnerable --include-transitive

dotnet nuget why GymApi.csproj System.Security.Cryptography.Pkcs
```

El análisis permitió identificar que el paquete era incorporado indirectamente por dependencias de Entity Framework Core Design y SQL Server.

Para resolver las vulnerabilidades se agregó una referencia explícita a una versión corregida:

```bash
dotnet add package System.Security.Cryptography.Pkcs --version 9.0.21
```

Finalmente, se verificó nuevamente el estado de las dependencias:

```bash
dotnet list package --vulnerable --include-transitive
```

**Resultado:** NuGet confirmó que el proyecto no presenta paquetes vulnerables en los orígenes consultados.

### Authentication

> Pendiente de desarrollar.

### Authorization

> Pendiente de desarrollar.

### Docker

> Pendiente de desarrollar.

## Endpoints

Se implementaron operaciones CRUD para los siguientes recursos:

### Students

| Método HTTP | Endpoint | Descripción |
|---|---|---|
| GET | `/api/students` | Obtener todos los estudiantes |
| GET | `/api/students/{id}` | Obtener un estudiante por ID |
| POST | `/api/students` | Crear un estudiante |
| PATCH | `/api/students/{id}` | Modificar un estudiante |
| DELETE | `/api/students/{id}` | Eliminar un estudiante |

### Trainers

| Método HTTP | Endpoint | Descripción |
|---|---|---|
| GET | `/api/trainers` | Obtener todos los entrenadores |
| GET | `/api/trainers/{id}` | Obtener un entrenador por ID |
| POST | `/api/trainers` | Crear un entrenador |
| PATCH | `/api/trainers/{id}` | Modificar un entrenador |
| DELETE | `/api/trainers/{id}` | Eliminar un entrenador |

> Los endpoints fueron implementados y probados utilizando Postman. Actualmente, las operaciones CRUD utilizan almacenamiento en memoria. La integración con SQL Server mediante EF Core está en proceso.

## Base de datos

Se instaló SQL Server Developer Edition y SQL Server Management Studio (SSMS) para trabajar con la base de datos local.

Se creó la base de datos:

`GymDb`

La estructura de las tablas será generada y administrada mediante migraciones de Entity Framework Core.

### Conexión

> Pendiente de configurar la conexión entre ASP.NET Core y SQL Server.

## Cómo ejecutar el proyecto

Desde la terminal, ubicarse en la carpeta del proyecto y ejecutar:

```bash
dotnet restore
dotnet build
dotnet run
```

La API se ejecuta localmente en las direcciones configuradas en el perfil de lanzamiento.

## Próximos pasos

- Crear `GymDbContext`.
- Configurar la conexión con SQL Server.
- Generar y aplicar la primera migration.
- Reemplazar el almacenamiento en memoria por persistencia en SQL Server.
- Implementar la capa Services.
- Completar la configuración de Dependency Injection.
- Incorporar WorkoutPlan y Exercise.
- Implementar Authentication y Authorization.
- Crear middleware personalizado.
- Incorporar Docker.