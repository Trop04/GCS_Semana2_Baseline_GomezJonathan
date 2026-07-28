# SRS_v1 — Especificación de Requisitos de Software

**Proyecto:** Buscador de Palabras Aleatorio
**Versión:** 1.0
**Estado:** Baseline inicial

## 1. Propósito

Este documento describe los requisitos funcionales y no funcionales del sistema de consola que busca, de forma asíncrona y por generación aleatoria de caracteres, una coincidencia con una palabra ingresada por el usuario. El sistema es una aplicación de consola de un solo usuario, sin persistencia de datos ni interfaz gráfica, cuyo propósito es demostrativo/educativo sobre el uso de `async`/`await` en C#, y fue realizado con el propósito de práctica de ello.

## Requisitos Funcionales

| ID | Requisito | Descripción |
|----|-----------|--------------|
| RF-01 | Ingreso de palabra por el usuario | El sistema debe permitir al usuario escribir una palabra por consola, la cual será usada como objetivo de búsqueda. |
| RF-02 | Generación aleatoria de cadenas | El sistema debe generar cadenas de caracteres aleatorios (letras minúsculas/mayúsculas convertidas a minúscula) de la misma longitud que la palabra ingresada. |
| RF-03 | Comparación y conteo de intentos | El sistema debe comparar cada cadena generada contra la palabra ingresada y contar el número de intentos realizados hasta obtener una coincidencia exacta. |
| RF-04 | Ejecución asíncrona de la búsqueda | La búsqueda debe ejecutarse en una tarea en segundo plano (`Task`) sin bloquear el hilo principal, permitiendo que el bucle de solicitud de nuevas palabras continúe operando. |
| RF-05 | Reporte de resultados | Una vez encontrada la coincidencia, el sistema debe informar por consola el número de intentos, la hora de inicio y la hora de finalización de la búsqueda. |
| RF-06 | Ciclo continuo de solicitud | El sistema debe permitir ingresar múltiples palabras de forma consecutiva sin necesidad de reiniciar la aplicación. |
| RF-07 | Validación de entrada | El sistema debe validar que la palabra ingresada no esté vacía ni contenga espacios antes de iniciar la búsqueda, mostrando un mensaje de error si la entrada no es válida. |

## Requisitos No Funcionales

| ID | Requisito | Descripción |
|----|-----------|--------------|
| RNF-01 | Rendimiento / Responsividad | La entrada de una nueva palabra por parte del usuario no debe verse bloqueada mientras una búsqueda anterior sigue en ejecución en segundo plano. |
| RNF-02 | Portabilidad | El sistema debe poder ejecutarse en cualquier entorno compatible con .NET 6.0 o superior (Windows, Linux, macOS), sin dependencias externas adicionales. |
| RNF-03 | Configurabilidad | Los parámetros variables del comportamiento del programa (por ejemplo, el conjunto de caracteres permitido o límites de intentos) deben poder externalizarse a un archivo de configuración en versiones futuras, en lugar de estar codificados de forma fija (*hardcoded*) en el código fuente. |
| RNF-04 | Mantenibilidad | El código debe mantener una estructura simple y comentada que permita a un nuevo desarrollador entender el flujo de ejecución en menos de 15 minutos. |

