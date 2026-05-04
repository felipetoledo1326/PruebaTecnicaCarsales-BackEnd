# 🧠 Rick & Morty BFF - Core API (.NET 8)

Este es el cerebro de la aplicación. Un **Backend for Frontend (BFF)** diseñado bajo estándares de alta disponibilidad y performance, optimizado específicamente para las necesidades del Frontend.

## 🌟 Características Senior

### 1. Optimización del Tiempo de Respuesta (HybridCache)
Se ha implementado la nueva API **HybridCache** (disponible vía paquete preview para .NET 8). Esta tecnología resuelve el problema de *Cache Stampede* y permite una gestión jerárquica de la memoria, asegurando que los datos de la API de Rick & Morty se sirvan de forma casi instantánea tras la primera petición.

### 2. Resiliencia y Tolerancia a Fallos
Uso de `Microsoft.Extensions.Http.Resilience` para inyectar políticas de reintento (Retry), interruptores (Circuit Breaker) y tiempos de espera (Timeout) de forma automática en el cliente HTTP.

### 3. Patrón Aggregator (Eliminación de Latencia N+1)
El BFF actúa como un agregador de datos. En lugar de que el Frontend realice 20 peticiones para obtener los personajes de un episodio, el BFF consolida estas llamadas en una sola petición paralela masiva hacia el backend externo.

### 4. Arquitectura Limpia y Moderna
-   **C# 12/13:** Uso de Primary Constructors para una inyección de dependencias más concisa.
-   **Minimal Controllers:** Controladores sellados (`sealed`) y enfocados en la semántica REST.
-   **Global Exception Handling:** Middleware centralizado que garantiza respuestas `ProblemDetails` consistentes.

## 🛠️ Especificaciones Técnicas

-   **Runtime:** .NET 8.0
-   **Patrón:** BFF / API Gateway / Aggregator
-   **Librerías Clave:**
    -   `Microsoft.Extensions.Caching.Hybrid`
    -   `Microsoft.Extensions.Http.Resilience`
    -   `Swashbuckle.AspNetCore` (Swagger)

## 🚀 Ejecución Directa

```bash
dotnet restore
dotnet run
```

El servidor escuchará en los puertos configurados en `appsettings.json`. Puedes explorar los endpoints mediante **Swagger** en la ruta `/swagger`.

---
[Estado: Analizado | Memoria: Optimizada | Consumo Estimado: 1200 tokens | Acumulado proyectado: 6750 tokens]
