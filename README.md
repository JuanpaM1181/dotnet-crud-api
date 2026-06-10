# dotnet-crud-api

API REST minimalista en C# .NET 9 con Entity Framework Core (InMemory) y Swagger.

> **Nota:** Este repositorio contiene únicamente el backend. El frontend en `/docs` es una interfaz demo independiente para visualizar los endpoints.

## Endpoints

| Método | Ruta         | Descripción           |
|--------|--------------|-----------------------|
| GET    | `/games`     | Listar todos los juegos |
| GET    | `/games/{id}`| Obtener un juego       |
| POST   | `/games`     | Crear un juego         |
| PUT    | `/games/{id}`| Actualizar un juego    |
| DELETE | `/games/{id}`| Eliminar un juego      |

## Ejecutar

```bash
dotnet run
```

La API corre en `http://localhost:5000`. Swagger disponible en `/openapi/v1.json`.
