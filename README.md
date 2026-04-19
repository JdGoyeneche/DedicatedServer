# Server Escape

## Integrantes

- Juan Goyeneche
- Luis Miguel Guerrero

---

## Descripción general del juego

Server Escape es un videojuego multijugador para 2 jugadores desarrollado en Unity utilizando un servidor dedicado mediante peticiones HTTP.

La dinámica principal consiste en una persecución entre dos jugadores:

- un jugador toma el rol de Alien (perseguidor)
- el otro jugador toma el rol de Humano (quien debe escapar)

Al iniciar la partida, el sistema asigna de forma aleatoria quién será el perseguidor. El Alien debe atrapar al Humano antes de que termine el tiempo límite de 60 segundos. Si lo logra, gana el Alien. Si el tiempo se agota y el Humano no ha sido atrapado, gana el Humano.

El juego cuenta con:

- menú inicial en pantalla dividida
- sistema de confirmación de ambos jugadores
- cambio automático de roles
- sincronización de movimiento en tiempo real
- temporizador de partida
- detección de colisiones
- pantalla final de Game Over según el ganador

El proyecto fue desarrollado utilizando exclusivamente el servidor entregado en clase, sin modificar su funcionamiento interno.

---

## Comunicación cliente-servidor

La comunicación entre Unity y el servidor se realiza mediante peticiones HTTP utilizando polling periódico.

Cada cliente envía constantemente al servidor:

- vector de posición (X, Y, Z)
- identificador único del jugador (player ID)

El servidor mantiene el estado actualizado de ambos jugadores y responde con la información necesaria para sincronizar sus posiciones.

Esto permite que ambos jugadores puedan verse e interactuar en tiempo real dentro de la partida.

No se modificó el servidor entregado; únicamente se consumieron sus endpoints desde Unity.

---

## Uso de GET y POST

### POST

Se utiliza para enviar al servidor la posición actual del jugador local.

Ejemplo:

- posición X
- posición Y
- posición Z
- player ID

Esto permite que el servidor actualice constantemente la ubicación del jugador.

---

### GET

Se utiliza para consultar periódicamente la posición del otro jugador.

De esta forma Unity recibe la información actualizada y puede mover al jugador remoto dentro de la escena.

---

## Sistema de polling

Se implementó un sistema de polling periódico que consulta constantemente el servidor para obtener el estado actualizado del otro jugador.

Este proceso se realiza de forma continua y suficientemente frecuente para permitir una experiencia multijugador jugable en tiempo real.

Además, se evitó bloquear el juego durante estas solicitudes utilizando llamadas asincrónicas para mantener la fluidez de la partida.

También se aplicó interpolación de movimiento (Lerp) para suavizar visualmente el desplazamiento de los jugadores y reducir el efecto de saltos bruscos por sincronización.

---

## Flujo del juego

### Inicio

El juego inicia en un menú principal en pantalla dividida donde ambos jugadores deben presionar su botón de listo.

Hasta que ambos jugadores no confirman, la partida no comienza.

---

### Desarrollo

Una vez ambos jugadores están listos:

- se carga la escena principal
- se asignan los roles de forma aleatoria
- inicia el temporizador de 60 segundos
- comienza la persecución Alien vs Humano

El Alien debe atrapar al Humano antes de que el tiempo termine.

---

### Finalización

Existen dos finales posibles:

### Victoria Alien

Si el Alien logra tocar al Humano antes de terminar el tiempo.

---

### Victoria Humano

Si el Humano logra sobrevivir durante los 60 segundos.

---

Después de esto se carga automáticamente la escena GameOver mostrando el ganador correspondiente.

---

## Instrucciones para ejecutar el juego

## 1. Clonar el repositorio
```
Ejecuta el siguiente comando en tu terminal para obtener los archivos del proyecto:

```bash
git clone [https://github.com/tuusuario/dedicatedserver.git](https://github.com/tuusuario/dedicatedserver.git)

```

## 2. Levantar el Servidor con Docker

Abre **Docker Desktop** y ejecuta el siguiente comando en la terminal desde la raíz del proyecto:

Bash

```
docker compose up --build

```

_Esto inicia el servidor Flask encargado de recibir y enviar las posiciones de los jugadores._

## 3. Verificar la Conexión

La API debe quedar funcionando en la siguiente dirección:

> `http://localhost:5005`

----------

## 4. Interfaz y Flujo del Juego

### Menú de Inicio

Carga la escena principal en Unity Hub para acceder al menú.

![Menú](Images/menu.png)

### Asignación de Roles

El sistema gestiona la identidad de cada jugador al conectar con el servidor.

![Roles](Images/roless.png)

### Gameplay

Al presionar **Play**, ambos jugadores podrán jugar simultáneamente en pantalla dividida.

![Gameplay](Images/gameplay.png)


### Pantalla de Game Over

El sistema detecta automáticamente cuando se cumplen las condiciones de victoria.

![Game Over](Images/gameover.png)

----------

## Requisitos Técnicos

-   **Unity**
    
-   **Docker Desktop** instalado
    
-   **WSL2** habilitado
    
-   **Windows 10 / 11**
    
-   Conexión local funcionando correctamente
    
-   Servidor Flask activo **antes** de ejecutar Unity
    

## Limitaciones Conocidas

-   **Pruebas Locales:** Diseñado principalmente para ejecución en un mismo entorno.
    
-   **Pantalla Dividida:** Ambos jugadores operan en el mismo PC.
    
-   **Sincronización:** Depende totalmente de que Docker esté activo; si el servidor cae, la sesión se interrumpe.
    
-   **Física:** La precisión depende de la configuración de _colliders_ y _triggers_.
    
-   **Latencia:** Puede existir un pequeño retraso visual debido al sistema de _polling_ HTTP.
    

----------

## Conclusión

Este proyecto permitió aplicar el uso de un **servidor dedicado mediante peticiones HTTP** para crear una experiencia multijugador funcional en Unity.

A pesar de utilizar un servidor centralizado, se logró implementar con éxito la sincronización en tiempo real, el intercambio de datos, el sistema de roles y el flujo completo de juego, cumpliendo con los objetivos técnicos planteados.
