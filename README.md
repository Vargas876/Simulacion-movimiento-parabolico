## Simulación de Movimiento Parabólico - Taller 2

Este proyecto es una herramienta de simulación para el estudio del movimiento parabólico, diseñada para cumplir con los requerimientos académicos del taller.

### Características Principales

1. **Cálculos en Tiempo Real (HUD)**:

   - Tiempo de vuelo total.
   - Alcance horizontal máximo ($X_{max}$).
   - Altura máxima alcanzada ($H_{max}$).
   - Velocidad en el punto más alto ($V_x, V_y, |V|, \theta$).
   - Velocidad inicial y final (Componentes, magnitud y ángulo).
2. **Gráficas Dinámicas**:

   - **Posición**: $Y$ vs $t$, $X$ vs $t$, Trayectoria ($Y$ vs $X$).
   - **Velocidad**: $V_x$ vs $t$, $V_y$ vs $t$, Magnitud $|V|$ vs $t$, Ángulo $\theta$ vs $t$.
   - *Nota: Las gráficas se generan a partir de la tabla de lanzamientos guardados.*
3. **Física de Colisiones y Rebotes**:

   - Objetivo aleatorio (Nave enemiga).
   - Obstáculos con hitboxes circulares precisos.
   - Rebotes con pérdida de energía del 40% (Coeficiente de restitución = 0.6).
   - Lógica de un rebote adicional después del impacto según requerimiento.

### Instrucciones de Uso

- **Lanzamiento Manual**: Ingresa los valores de $\Delta X$ y $\Delta Y$ en los recuadros superiores y presiona **Lanzar**.
- **Atacar Nave (Auto-Aim)**: El sistema calculará automáticamente la trayectoria parabólica necesaria para impactar al objetivo, navegando entre los obstáculos.
- **Ver Datos**: Presiona el botón **Datos** para abrir el panel con la tabla histórica y las 7 gráficas de análisis físico.
- **Reiniciar**: Limpia la trayectoria actual y genera un nuevo objetivo en una posición aleatoria.

### Requerimientos de la Rúbrica

- [X] Cálculos en tiempo real (Punto 1).
- [X] Generación de 7 gráficas distintas (Punto 2).
- [X] Ejercicio de colisión con rebotes y registro de datos (Punto 3).
- [X] Interfaz con etiquetado, redondeos y validaciones (Punto 4).

**Desarrollado por:** Julian Velandia y Juan Vargas
