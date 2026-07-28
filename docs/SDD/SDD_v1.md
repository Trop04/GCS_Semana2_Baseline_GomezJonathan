# SDD_v1 — Documento de Diseño de Software

**Proyecto:** Buscador de Palabras Aleatorio
**Versión:** 1.0
**Estado:** Baseline inicial
**Referencia:** SRS_v1.md

## Propósito

Describir de forma breve la arquitectura, los componentes y las decisiones técnicas del sistema, sirviendo de referencia para su mantenimiento y evolución futura.

## Arquitectura general

El sistema sigue una arquitectura muy simple de **un solo proceso, un solo módulo**, típica de una aplicación de consola educativa. No existen capas de presentación/negocio/datos separadas; todo el comportamiento reside en la clase `Program`.

```
┌─────────────────────────────────────────────┐
│                  Program (Main)              │
│                                               │
│   ┌───────────────┐      ┌────────────────┐  │
│   │  Bucle de      │      │  searchForWord  │  │
│   │  entrada        │─────▶│  (async void)   │  │
│   │  (Console I/O) │      └───────┬────────┘  │
│   └───────────────┘              │           │
│                                    ▼           │
│                        ┌────────────────────┐ │
│                        │ RandomlyCreateAsync │ │
│                        │  (Task<int>)         │ │
│                        │  vía Task.Run        │ │
│                        └────────────────────┘ │
└─────────────────────────────────────────────┘
```

## Componentes

| Componente | Tipo | Responsabilidad |
|------------|------|------------------|
| `Main` | Método async (`Task`) | Punto de entrada. Ejecuta un bucle infinito que lee la palabra ingresada por el usuario y delega la búsqueda. |
| `searchForWord` | Función local `async void` | Orquesta una búsqueda: registra la hora de inicio, espera (`await`) el resultado de `RandomlyCreateAsync` y reporta el resultado por consola. |
| `RandomlyCreateAsync` | Función local (`Task<int>`) | Ejecuta en un hilo de *thread pool* (`Task.Run`) el algoritmo de generación aleatoria de cadenas y comparación, hasta encontrar coincidencia. Retorna el número de intentos. |

## Flujo de ejecución

1. `Main` solicita una palabra por consola.
2. `Main` invoca `searchForWord(word)` **sin esperarla** (es `async void`, dispara y continúa).
3. `Main` vuelve inmediatamente al inicio del bucle `do...while` y solicita una nueva palabra, sin bloquearse.
4. En paralelo, `searchForWord` espera (`await`) a que `RandomlyCreateAsync` termine su búsqueda en un hilo de fondo.
5. Cuando la tarea concluye, `searchForWord` imprime el número de intentos y los tiempos de inicio/fin.

## Decisiones técnicas

- **Uso de `Task.Run` para trabajo intensivo en CPU**: la generación y comparación de cadenas es una operación *CPU-bound*, por lo que se delega a un hilo del *thread pool* mediante `Task.Run`, dejando el hilo principal libre para la interacción con el usuario.
- **`async void` en `searchForWord`**: se documenta como decisión consciente y **riesgo conocido**. `async void` es aceptable únicamente para manejadores de eventos; en este caso se usa para permitir que múltiples búsquedas corran en paralelo sin bloquear el bucle principal, pero implica que las excepciones no capturadas dentro de `searchForWord` no pueden ser observadas ni manejadas por el caller.
- **Funciones locales en lugar de métodos de clase**: `searchForWord` y `RandomlyCreateAsync` se definen como funciones locales dentro de `Main` por simplicidad del ejercicio. Para una evolución del proyecto se recomendaria extraerlas a una clase de servicio independiente (por ejemplo, `WordSearchService`), mejorando la separación de responsabilidades y la capacidad de prueba unitaria.
- **Externalización de configuración (futuro)**: actualmente el conjunto de caracteres (A–Z) y la lógica de generación están codificados en el código fuente. Se define en `config/config.example` una propuesta de configuración externa para controlar estos parámetros sin modificar el código, en línea con el requisito RNF-03.
- **Sin dependencias externas**: el proyecto usa únicamente la biblioteca estándar de .NET (`System.Threading.Tasks`), minimizando riesgos de compatibilidad y de cadena de suministro (*supply chain*).

## Elementos fuera de alcance (v1)

- Persistencia de resultados (archivo/base de datos).
- Interfaz gráfica.
- Cancelación de tareas en ejecución.
- Pruebas automatizadas (unit tests)
