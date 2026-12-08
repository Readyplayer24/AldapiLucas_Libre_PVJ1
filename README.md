### Space Nightmare

<img width="702" height="395" alt="image" src="https://github.com/user-attachments/assets/209889cb-9180-414b-864a-9e73a5c4d2af" />
<img width="702" height="389" alt="image" src="https://github.com/user-attachments/assets/c7f619fe-2800-4521-ae42-c6c54947223e" />

Lucas Joaquin Aldapi LU:TUV000559

**Space Nightmare** es un videojuego de **terror y supervivencia en tercera persona (3D)** ambientado en el espacio. Combina exploración, gestión de recursos (salud y munición), combate a distancia y enfrentamientos contra amenazas hostiles a través de un flujo de niveles conectado con pantallas de Menú Principal, Opciones, Pausa, Game Over.

### Historia

Tras una falla crítica a bordo de una estación en órbita profunda, despiertas en medio del silencio y las luces de emergencia. Los sistemas principales están comprometidos y las tripulaciones ya no responden, mientras algo hostil se mueve por los pasillos y salas de carga.

Sin más margen que los recursos que logres reunir en el camino, deberás avanzar desde los primeros sectores hasta las zonas más profundas de la instalación, enfrentando amenazas y sobreviviendo a cada encuentro para intentar alcanzar una vía de escape.

### Ficha Técnica

* **Motor:** Unity `[Unity 6.3.29f1 LTS]`
* **Pipeline de Renderizado:** `[URP]`
* **Perspectiva y Entorno:** Tercera persona (3D), ambientación de terror espacial
* **Plataforma de Entrega:** WebGL (para navegador / itch.io)
* **Escenas Incluidas:** `MainMenu`, `Level1`, `Level2`, `PantallaDeCarga`, `Game Over`

---

### Guía de Controles

* **Movimiento:** `W / A / S / D` para desplazarse por los sectores
* **Cámara / Apuntado:** `Mouse`
* **Disparo / Ataque:** `Clic Izquierdo` *(y `R` para recargar)*
* **Interacción:** `E` *(tecla configurada para interactuar con puertas, objetos o terminales)*
* **Pausa:** `ESC` para abrir o cerrar el menú de pausa

---

### Arquitectura del Proyecto

El proyecto está organizado separando el estado global de la partida de los elementos propios de cada escena:

* **`GameManager`:** Singleton persistente (`DontDestroyOnLoad`) que administra el flujo general del juego, el estado de la partida y las transiciones entre escenas (`MainMenu`, `Level1`, `Level2`, `PantallaDeCarga`, `Game Over`).
* **`PauseMenu`:** Gestiona la pausa local de cada nivel (`Time.timeScale`, visibilidad del panel de pausa y bloqueo/liberación del cursor) evitando conflictos entre escenas.
* **Jugador y Combate:** Scripts encargados del movimiento del personaje, cámara, vida/salud, munición y disparo.
* **Enemigos / IA:** Controlan el comportamiento de las amenazas dentro de los niveles (patrullaje, detección, persecución y ataque).
* **UI y Pantallas:** Scripts para actualizar HUD (salud, munición), menú principal, pantalla de carga, pausa y `Game Over`.

---

### Detalle de Módulos Opcionales

* **Módulo Opcional 1 — `[Nombre del módulo, ej. Sistema de Audio / Mezcla o IA / Eventos]`:** `[Describir brevemente qué implementa, cómo funciona en el juego y en qué escenas/sistemas se nota]`
* **Módulo Opcional 2 — `[Nombre del módulo, ej. Guardado / Linterna / Recolección / UI avanzada]`:** `[Describir brevemente qué implementa, cómo funciona en el juego y qué aporta a la jugabilidad o al TFI]`
