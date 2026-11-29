# Diseño Preliminar — Proyecto 12: Historial Reversible de Edición Multimedia

## 1. Objetivo
Desarrollar un sistema en C# Windows Forms para administrar el historial reversible de comandos de edición multimedia (Deshacer / Undo y Rehacer / Redo), truncar ramas futuras tras retroceder, purgar hitos intermedios, buscar acciones y recorrer el historial en ambos sentidos mediante una lista doblemente enlazada propia (`ListaDoble<T>` con `NodoDoble<T>`), contrastada contra un adaptador basado en `LinkedList<AccionEdicion>`.

## 2. Arquitectura y POO
* **Clase abstracta `AccionEdicion`**: encapsula `IdOperacion`, `MarcaTiempo` y `ConsumoMemoriaBytes` con validación en propiedades, junto con las especializaciones polimórficas `AjusteColor`, `RecorteEspacial`, `FiltroAudio` y `CapaTexto` (`Aplicar()` y `Revertir()`)
* **Contratos e Inyección de Dependencias**: `IHistorialRepositorio` e `IServicioEdicion` inyectados por constructor en `frmEditorHistorial`, sin lógica de negocio ni manipulación directa de estructuras en el code-behind

## 3. Estructura de Datos y Adaptador Comparativo
* **Implementación propia**: `NodoDoble<T>` (`Anterior`, `Siguiente`, `Valor`) y `ListaDoble<T>` (`Cabeza`, `Cola`, `CursorActual`) con desplazamiento bidireccional en tiempo O(1), sin usar `List<T>`, `LinkedList<T>`, `Stack<T>` o `Queue<T>` en la lógica principal

## 4. Interfaz Visual (`frmEditorHistorial`)
* **Estilo de estudio creativo**: paleta de máximo 4 colores (índigo profundo, gris humo, blanco neutro y texto oscuro WCAG AA) y máximo 2 fuentes
* **Controles y fluidez**: `TableLayoutPanel`, `Dock`/`Anchor`, `MinimumSize`, `ListView` de estados (activos y revertidos), `ErrorProvider`, `StatusStrip` y ejecución asíncrona (`async`/`await` o `BackgroundWorker`)

## 5. Plan de Benchmarking
* Compilación en modo **Release** sin depurador adjunto, *warm-up* previo, comprobación de equivalencia funcional y medición con `Stopwatch` sin I/O dentro del bloque medido.
* Volúmenes de $n = 100$, $1,000$, $10,000$ y $100,000$ elementos, con mínimo **30 repeticiones** por prueba reportando **promedio** y **mediana**
