# Simulador de Movimiento Parabólico - Defensa Espacial 🚀

![C#](https://img.shields.io/badge/Language-C%23-blue)
![WinForms](https://img.shields.io/badge/Framework-WinForms-green)
![Educational](https://img.shields.io/badge/Project-Educational-orange)

Un simulador avanzado de tiro parabólico desarrollado en C# WinForms con una temática de defensa espacial. El proyecto permite calcular trayectorias, manejar rebotes y visualizar datos técnicos de vuelo en tiempo real.

## 🌟 Características Principales

- **Simulación Física**: Implementación de ecuaciones de movimiento parabólico (cinemática).
- **Temática Espacial**: HUD futurista, fondo de estrellas dinámicas y sprites de naves y asteroides.
- **Predicción de Trayectoria**: Visualización de la ruta probable antes de disparar.
- **Sistema de Rebotes**: Cálculo automático de rebotes en obstáculos y suelo (con coeficiente de restitución).
- **Gestión de Datos**: Registro detallado de cada lanzamiento en una tabla con:
  - Velocidad inicial y ángulo.
  - Alcance (ΔX) y altura máxima (ΔY).
  - Tiempo de vuelo.
  - Historial de rebotes.
- **Visualización Gráfica**: Gráficas de posición vs tiempo integradas.

## 🕹️ Cómo Jugar

1. **Ajuste de Disparo**: Usa los controles de Velocidad Inicial y Ángulo.
2. **Lanzamiento**: Haz clic en el botón de disparo o arrastra la catapulta/cañón.
3. **Objetivo**: Destruye la nave enemiga que aparece aleatoriamente. Tienes un límite de rebotes según la configuración.
4. **Análisis**: Revisa tus lanzamientos anteriores en la pestaña de "Historial" para mejorar tu puntería.

## 🛠️ Requisitos Técnicos

- .NET Framework 4.7.2 o superior.
- Visual Studio 2019/2022.

## 📁 Estructura del Proyecto

- `Form1.cs`: Lógica principal, renderizado procedimental y gestión de colisiones.
- `LaunchData.cs`: Estructura de datos para el historial de lanzamientos.
- `assets/`: Galería de recursos visuales (sprites, animaciones GIF).

## 🚀 Portabilidad

El sistema utiliza rutas relativas, por lo que puede ejecutarse desde cualquier ubicación simplemente abriendo el archivo `.sln` y compilando.

---
*Desarrollado para el Taller de Simulación de Computadores.*
