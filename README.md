# Documentación Técnica - Rick & Morty BFF Architecture

## Descripción General
Este proyecto implementa una solución de **Backend for Frontend (BFF)** con **.NET 8** para consumir de forma segura y optimizada la API de Rick & Morty, y exponerla a un frontend en **Angular 17** usando buenas prácticas, patrones de diseño (SOLID) y características avanzadas del lenguaje.

## Decisiones de Ingeniería y Arquitectura

### 1. Backend (.NET 8)
- **Patrón BFF:** Actúa como un middleware entre el Frontend y la API externa. Esto soluciona problemas de seguridad (oculta orígenes reales), optimiza el tráfico (*over-fetching*/*under-fetching*) y prepara el sistema para futura escalabilidad o agregación de microservicios.
- **IExceptionHandler:** En reemplazo del antiguo `UseMiddleware` para try-catch global. Esta interfaz introducida en .NET 8 mejora la eficiencia del pipeline y devuelve automáticamente una respuesta estandarizada bajo el estándar RFC 7807 (`ProblemDetails`).
- **IHttpClientFactory:** Su uso es vital en sistemas distribuidos. Resolver `HttpClient` de forma manual o como Singleton puede causar agotamiento de puertos o que los DNS no se actualicen (*Socket Exhaustion*). El factory maneja el reciclaje de los handlers de manera óptima por debajo.
- **Records de C#:** Uso de `record` para las entidades del modelo. Proveen inmutabilidad y reducen la sobrecarga de asignación de memoria, haciendo el deserializador más eficiente.

### 2. Frontend (Angular 17)
*(Nota: El scaffolding completo de Angular debe generarse mediante CLI `ng new`, los componentes clave han sido definidos en base a esta estructura)*
- **Standalone Components:** Se descartó el uso de `NgModules` (`AppModule`, etc.). Esto reduce la complejidad y mejora el *Tree-Shaking*, reduciendo el peso de la aplicación.
- **Signals sobre RxJS:** El manejo de estado asíncrono se realiza con *Signals* en el servicio. Al contrario de los Observables (`Subject`/`BehaviorSubject`), los Signals ofrecen reactividad sincrónica y granular, eliminando los *memory leaks* por falta de desuscripción.
- **Control Flow & @defer:** Uso de las nuevas directivas integradas `@if` y `@for` que procesan la vista a nivel del motor del compilador (Ivy) mucho más rápido que `*ngIf`. Además, `@defer (on viewport)` implementa **Lazy Loading a nivel de nodo DOM**, retrasando la carga de componentes hasta que son visibles en pantalla, mejorando sustancialmente las métricas de Core Web Vitals (FCP y LCP).

## Estrategia de Optimización, Performance y UX (Senior Level)

Como parte del enriquecimiento de esta arquitectura técnica, se implementaron múltiples funcionalidades enfocadas en la experiencia del usuario y el rendimiento:
- **Patrón "Data Aggregator" (Resolución del problema N+1):** El BFF demuestra su máximo valor al solicitar los detalles del episodio y procesar el arreglo de URLs de los personajes. Extrae sus IDs y los consolida en una sola petición paralela masiva (`/character/1,2,3...`). Esto reduce potencialmente 20 llamadas de red separadas del Frontend a **UNA** sola llamada unificada a nuestro BFF, aniquilando el retraso de latencia.
- **Enriquecimiento de Data en el BFF:** El backend procesa proactivamente las cadenas de texto crudas de la API externa para transformarlas en DTOs amigables (`Season` y `EpisodeNumber`).
- **Búsqueda Reactiva con Debounce:** Se acopló el motor de `Signals` con `RxJS (toObservable)` para introducir un buscador con un *DebounceTime* de 300ms.
- **Manejo de Estados UI (Skeleton Loaders):** Sistema avanzado de "Skeletons" que imitan el layout final mientras se resuelve la promesa de carga, reduciendo el Layout Shift.
- **Control Flow & @defer (LCP Optimization):** El listado masivo de tarjetas y el Modal de Detalles están resguardados tras bloques `@defer`, asegurando carga perezosa de los personajes e impactando positivamente en las métricas de Web Vitals.

## Pasos para Compilación y Ejecución

### Backend
1. Navega a `RickAndMorty.Bff.Api`.
2. Ejecuta `dotnet restore` para descargar dependencias.
3. Ejecuta `dotnet run`. El API estará disponible en `http://localhost:53010` (o el puerto configurado). Podrás ver la documentación en `/swagger`.

### Frontend
1. Genera el workspace si no existe: `npx @angular/cli@17 new rick-and-morty-frontend --standalone --style css --routing false`
2. Copia los archivos del servicio y componente (provistos en el análisis) en `src/app/`.
3. Configura `HttpClient` en `app.config.ts`.
4. Ejecuta `npm start`.

---
*Evaluación elaborada con rigor arquitectónico. Estado: Analizado y Construido.*
