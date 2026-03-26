# Proyecto: Simulador de la Liga BetPlay en Consola con C#

## 1. Título del proyecto

**Desarrollo de una aplicación de consola en C# para la simulación y gestión automatizada de la Liga BetPlay**

## 2. Descripción general del proyecto

Este proyecto consiste en el desarrollo de una aplicación de consola en **C#** que permita simular el funcionamiento básico de la **Liga BetPlay**, administrando equipos, resultados de partidos y tabla de posiciones de manera automatizada. El sistema estará diseñado para registrar equipos, simular encuentros deportivos, actualizar estadísticas del torneo y consultar información relevante a través de operaciones realizadas con **Programación Orientada a Objetos (POO)**, **estructuras de datos** y **LINQ**.

La aplicación tendrá un enfoque didáctico y técnico, siendo útil como ejercicio práctico para estudiantes, docentes y desarrolladores que deseen fortalecer sus competencias en desarrollo de software con C#.

## 3. Problema que resuelve

La administración manual de una liga de fútbol implica una serie de tareas repetitivas y propensas al error, como el cálculo de puntos, la actualización de estadísticas y la organización de la tabla de posiciones. Este proceso, además de consumir tiempo, dificulta la consulta rápida de datos y la validación del estado real del torneo.

El proyecto busca resolver este problema mediante una aplicación que automatice la simulación de la Liga BetPlay, permitiendo gestionar equipos, partidos y estadísticas de forma precisa, rápida y ordenada.

## 4. Causas del problema

Entre las principales causas que justifican el desarrollo de esta solución se encuentran las siguientes:

- La gestión manual de una liga requiere cálculos constantes y repetitivos.
- Es frecuente cometer errores al actualizar partidos jugados, goles, victorias, empates, derrotas y puntos.
- Ordenar la tabla de posiciones manualmente puede ser complejo cuando varios equipos tienen estadísticas similares.
- Consultar líderes, equipos con mejor ofensiva o mejor defensa toma más tiempo si no existe automatización.
- En procesos académicos, muchas veces se necesitan ejemplos reales para aplicar conceptos de programación, pero no se cuenta con un caso práctico bien estructurado.

## 5. Usuarios objetivo

Este sistema está dirigido principalmente a:

- **Estudiantes** que deseen practicar programación en C#.
- **Docentes** que necesiten un caso práctico para enseñar POO, listas, métodos y LINQ.
- **Desarrolladores principiantes o intermedios** que quieran fortalecer habilidades en lógica de programación y modelado de datos.
- Personas interesadas en construir simuladores deportivos como ejercicio académico o base para proyectos más avanzados.

## 6. Objetivo general

Desarrollar una aplicación de consola en C# que permita simular la Liga BetPlay, gestionando equipos, partidos y tabla de posiciones de manera automatizada, aplicando Programación Orientada a Objetos, estructuras de datos en memoria y consultas con LINQ.

## 7. Objetivos específicos

- Registrar equipos participantes en una lista en memoria.
- Almacenar la información competitiva de cada equipo.
- Simular partidos entre equipos con resultados actualizables.
- Calcular automáticamente estadísticas del torneo.
- Generar y mostrar la tabla de posiciones ordenada.
- Aplicar consultas con LINQ para filtrar, ordenar y analizar información del campeonato.
- Presentar métricas relevantes como partidos jugados, perdidos, empatados, goles a favor, goles en contra y total de puntos.
- Diseñar una estructura de código clara, organizada y escalable.

## 8. Alcance del proyecto

El sistema permitirá realizar una simulación básica y funcional de una liga de fútbol desde consola. Dentro de su alcance se contempla:

- Registro y visualización de equipos.
- Simulación de partidos entre equipos.
- Actualización automática de estadísticas.
- Cálculo de puntos.
- Generación de tabla de posiciones.
- Consultas usando LINQ para obtener información específica del torneo.
- Menú interactivo en consola para navegar por las opciones del sistema.

No se contempla en esta primera versión:

- Integración con bases de datos.
- Consumo de APIs externas.
- Interfaz gráfica de usuario.
- Persistencia en archivos.
- Gestión de goleadores individuales o calendario de jornadas completas.

## 9. Funcionalidades principales del sistema

La aplicación deberá incluir como mínimo las siguientes funcionalidades:

### 9.1 Registrar equipos

El usuario podrá agregar equipos al torneo, almacenándolos en una lista en memoria.

### 9.2 Guardar estadísticas de cada equipo

Cada equipo tendrá información relacionada con su rendimiento competitivo.

### 9.3 Simular partidos

El sistema permitirá enfrentar dos equipos y registrar o generar el resultado del encuentro.

### 9.4 Actualizar estadísticas

Después de cada partido, el sistema actualizará automáticamente la información de ambos equipos.

### 9.5 Calcular tabla de posiciones

La aplicación organizará los equipos según su rendimiento en el torneo, priorizando los puntos obtenidos.

### 9.6 Consultar estadísticas con LINQ

Se podrán realizar consultas como:

- Equipo con más goles a favor.
- Equipo con menos goles recibidos.
- Equipos ordenados por puntos.
- Equipos con más partidos empatados o perdidos.
- Líder actual del torneo.

## 10. Interfaz del sistema

La interfaz será una **aplicación de consola** con un menú interactivo, sencillo y fácil de usar. El menú principal podrá incluir opciones como:

1. Listar equipos
2. Registrar equipos
3. Simular partidos
4. Ver tabla de posiciones
5. Consultar estadísticas del torneo
6. Salir del sistema

Este enfoque permite centrar el aprendizaje en la lógica del programa, la organización del código y el uso adecuado de estructuras internas.

## 11. Lógica del sistema

La solución se construirá a partir de una arquitectura simple basada en clases y listas en memoria.

### 11.1 Modelo de datos

Se utilizarán clases para representar las entidades principales del sistema, como por ejemplo:

- **Equipo**
- **Torneo**

### 11.2 Almacenamiento

Los datos se almacenarán en una **lista de objetos en memoria**, lo que simplifica la implementación inicial y favorece el aprendizaje.

### 11.3 Procesamiento

La lógica incluirá métodos para:

- Registrar equipos.
- Simular resultados.
- Actualizar estadísticas.
- Calcular puntos.
- Mostrar clasificaciones y métricas.

### 11.4 Consultas con LINQ

Se usará LINQ para realizar consultas sobre la colección de equipos, facilitando operaciones como ordenar, filtrar y proyectar datos.

## 12. Datos a almacenar

Por cada equipo se deberá registrar la siguiente información:

- **Nombre**
- **PJ**: Partidos Jugados
- **PP**: Partidos Perdidos
- **PE**: Partidos Empatados
- **GF**: Goles a Favor
- **GC**: Goles en Contra
- **TP**: Total de Puntos

De forma opcional, y para mejorar la lógica del sistema, también podría agregarse:

- **PG**: Partidos Ganados

Esto permitiría tener un modelo estadístico más completo y realista.

## 13. Beneficios esperados

El desarrollo de este proyecto aportará los siguientes beneficios:

- Automatización del proceso de gestión del torneo.
- Disminución de errores en cálculos y actualizaciones.
- Práctica aplicada de C#, POO, colecciones y LINQ.
- Código organizado, modular y fácil de mantener.
- Base sólida para futuras ampliaciones como jornadas, calendarios, goleadores, archivos o bases de datos.
- Mejor comprensión del uso de listas, métodos y consultas sobre objetos en memoria.

## 14. Requerimientos funcionales

El sistema deberá cumplir con los siguientes requerimientos funcionales:

- Permitir registrar equipos.
- Permitir listar equipos registrados.
- Permitir simular partidos entre dos equipos.
- Actualizar automáticamente las estadísticas después de cada partido.
- Calcular el total de puntos según los resultados.
- Mostrar la tabla de posiciones ordenada.
- Consultar estadísticas generales del torneo mediante LINQ.
- Permitir salir del sistema desde el menú principal.

## 15. Requerimientos no funcionales

- La aplicación debe ser fácil de usar desde consola.
- El código debe estar organizado y documentado.
- La solución debe ser escalable para futuras mejoras.
- El rendimiento debe ser suficiente para manejar una cantidad moderada de equipos en memoria.
- La estructura del proyecto debe favorecer el aprendizaje y la claridad técnica.

## 16. Tecnologías a utilizar

- **Lenguaje:** C#
- **Entorno:** Aplicación de consola
- **Paradigma principal:** Programación Orientada a Objetos
- **Estructuras de datos:** Listas en memoria
- **Consultas:** LINQ
- **IDE sugerido:** Visual Studio o Visual Studio Code

# Consultas

- ## Tabla de posiciones ordenada

Ordenando por:

1. Puntos
2. Diferencia de gol
3. Goles a favor
4. Nombre

- ## Obtener el líder del torneo

- ## Obtener los equipos con más goles a favor

- ## Obtener los equipos con menos goles en contra

- ## Obtener los equipos con más partidos ganados

- ## Obtener los equipos con más empates

- ## Obtener los equipos con más derrotas

- ## Obtener equipos invictos

- ## Equipos que no han perdido ningún partido.

- ## Obtener equipos sin victorias

- ## Top 3 de la tabla

- ## Equipos con diferencia de gol positiva

- ## Equipos con más de cierta cantidad de puntos

- ## Buscar un equipo por nombre

- ## Promedio de goles a favor del torneo

- ## Promedio de goles en contra del torneo

- ## Total de goles marcados en el torneo

- ## Total de puntos sumados por todos los equipos

- ## Mostrar tabla con proyección personalizada

- ## Equipos ordenados alfabéticamente

- ## Resumen general del torneo

- ## Equipos por debajo del promedio de puntos

- ## Método completo para mostrar tabla de posiciones

- ## Método para mostrar estadísticas destacadas

- ## Consulta agrupada para ranking simple#   l i g a b e t p l a y  
 