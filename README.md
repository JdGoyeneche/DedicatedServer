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

```bash
git clone https://github.com/tuusuario/dedicatedserver.git

##2. Levantar el servidor con Docker

Abrir Docker Desktop y ejecutar:

```bash
docker compose up --build

Esto inicia el servidor Flask encargado de recibir y enviar posiciones.

##3. Verificar la conexión

La API debe quedar funcionando en:

```bash

http://localhost:5005

(si el puerto configurado es 5005)

##4. Abrir el proyecto Unity

Abrir el repositorio del juego en Unity Hub.

Cargar la escena principal de menú.

##5. Ejecutar el juego

Presionar Play desde Unity.

Ambos jugadores podrán jugar al mismo tiempo en pantalla dividida.

Requisitos técnicos
Unity
Docker Desktop instalado
WSL2 habilitado
Windows 10 / 11
conexión local funcionando correctamente
servidor Flask activo antes de ejecutar Unity
Limitaciones conocidas del sistema
El juego fue diseñado principalmente para pruebas locales
actualmente ambos jugadores juegan en el mismo PC mediante pantalla dividida
depende de que Docker y el servidor estén activos antes de iniciar Unity
si el servidor se apaga, la sincronización deja de funcionar
la precisión de colisiones depende de la correcta configuración de colliders y triggers
puede existir pequeño retraso visual por el sistema de polling HTTP


##Conclusión

Este proyecto permitió aplicar el uso de un servidor dedicado mediante peticiones HTTP para crear una experiencia multijugador funcional en Unity.

Aunque el servidor no fue modificado, se logró implementar sincronización en tiempo real, interacción entre jugadores, polling periódico, cambio de roles, sistema de victoria y flujo completo de juego.

El resultado final cumple con los requisitos planteados para demostrar una experiencia multijugador funcional utilizando un servidor central.