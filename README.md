# TAPCE

Proyecto desarrollado con Unity. Este documento describe la organización de los scripts y el funcionamiento de los principales sistemas del juego.

## Estructura de scripts

Los scripts se encuentran en `Assets/Scripts` y están separados según su responsabilidad:

```text
Assets/Scripts/
├── Animations/       Comportamientos que activan y coordinan animaciones.
├── Audio/            Reproducción de música y efectos de sonido.
├── Gameplay/
│   ├── Session/      Coordinación y estado de la partida.
│   ├── Input/        Controles de la mesa.
│   ├── Ball/         Bola y respawn.
│   ├── Launcher/     Lanzador y puertas del carril.
│   ├── Table/        Flippers y demás mecanismos de la mesa.
│   └── Bonus/        Configuración y elementos del bonus.
├── Miscellaneous/    Utilidades compartidas por diferentes sistemas.
├── Ranking/          Cliente de la API y datos de clasificación.
└── UI/
    ├── HUD/          Interfaz de partida, puntuación y pausa.
    ├── Menu/         Menú principal e identificación del jugador.
    ├── Results/      Pantalla de resultados.
    └── Splash/       Pantalla inicial.
```

## Dirección de la partida

La dirección de una partida está dividida entre `GameManager`, `GameSession` y `GameHudController`. Los tres colaboran, pero cada uno tiene una responsabilidad diferente:

```text
GameManager
├── crea y actualiza GameSession
├── conecta GameSession con GameHudController
└── conecta GameSession con GameAudioController

GameSession genera cambios
├── GameHudController los representa visualmente
└── GameAudioController reproduce la respuesta sonora
```

Esta separación evita que un único componente tenga que calcular las reglas, modificar la interfaz y reproducir audio al mismo tiempo. Cada parte puede cambiar sin introducir dependencias innecesarias en las demás.

### [GameManager](Assets/Scripts/Gameplay/Session/GameManager.cs)

`GameManager` coordina los componentes principales de la partida.

Al comenzar:

1. Crea una nueva instancia de `GameSession`.
2. Entrega esa sesión al `GameHudController`.
3. Entrega la misma sesión al `GameAudioController`.

Durante la partida actualiza el temporizador del bonus y ofrece los métodos utilizados por otros elementos para añadir puntos, perder vidas, cambiar el nivel de bonus o reiniciarlo.

Cuando `DeadZonaController` detecta una caída, llama a `GameManager.LoseLife()`. Si quedan vidas, la zona repone la bola. Al agotarse, `GameManager` guarda la puntuación final y abre `ScoreScene`.

No calcula directamente la puntuación, no modifica elementos del HUD y no decide qué sonidos deben reproducirse. Su función es conectar y coordinar esos sistemas.

### [GameSession](Assets/Scripts/Gameplay/Session/GameSession.cs)

`GameSession` contiene el estado y las reglas de una partida:

- Puntuación actual.
- Vidas restantes.
- Nivel de bonus.
- Puntos acumulados para alcanzar el siguiente bonus.
- Tiempo restante del bonus.
- Reglas para aumentar o perder el bonus.

Es una clase normal de C# y no hereda de `MonoBehaviour`. Por tanto, no necesita estar añadida a un `GameObject` ni mantener referencias a objetos de una escena.

Cuando cambia su estado emite eventos como `ScoreChanged`, `LivesChanged`, `BonusLevelChanged`, `BonusTimeChanged` y `BonusLost`. Otros componentes pueden reaccionar a esos eventos sin que `GameSession` necesite conocerlos.

La ventaja es que las reglas de la partida permanecen independientes de su representación visual y sonora. Esto facilita entenderlas, modificarlas y probarlas por separado.

### [GameHudController](Assets/Scripts/UI/HUD/GameHudController.cs)

`GameHudController` representa visualmente el estado de `GameSession`.

Se suscribe a los eventos de la sesión y se encarga de:

- Actualizar el contador de puntos.
- Mostrar las vidas restantes activando o desactivando los hijos de `LivesContainer`.
- Mostrar los puntos flotantes obtenidos.
- Actualizar la barra de tiempo del bonus.
- Mostrar el nivel de bonus.
- Activar las animaciones relacionadas con el bonus.

No calcula cuántos puntos deben concederse ni cuándo se pierde un bonus. Recibe el resultado calculado por `GameSession` y lo muestra en pantalla.

### Eventos de la partida

Un evento permite avisar a otros componentes cuando cambia un dato. En TAPCE, `GameSession` anuncia los cambios y el HUD se suscribe a los que necesita mostrar.

Por ejemplo, `LivesChanged` comunica el número de vidas restantes. `Action<int>` indica que cada método suscrito recibe un entero.

```csharp
public event Action<int> LivesChanged;

// Dentro de GameSession.LoseLife(), después de descontar una vida:
LivesChanged?.Invoke(Lives);
```

En `GameHudController`, `+=` registra el método que recibirá el aviso y `-=` lo retira al destruirse el HUD. Durante la inicialización también se llama al método directamente para mostrar las vidas iniciales.

```csharp
// En Initialize:
session.LivesChanged += HandleLivesChanged;
HandleLivesChanged(session.Lives);

// En OnDestroy:
session.LivesChanged -= HandleLivesChanged;
```

Si quedan 2 vidas después de perder una, `LivesChanged` hace que el HUD ejecute `HandleLivesChanged(2)`. El método deja visibles los dos primeros iconos de `LivesContainer` y oculta el tercero.

### Configuración del bonus

El asset [BonusConfig](Assets/Scriptable%20Objects/BonusConfig.asset) define cuántos puntos acumulados requiere cada nivel y cuánto dura. En el Inspector, el primer elemento corresponde a ×1, el segundo a ×2 y así sucesivamente. Por ejemplo, ×1 requiere 800 puntos acumulados para pasar a ×2 y su ventana inicial dura 15 segundos.

`GameManager` tiene asignado el asset en `GameScene` y `TestScene` y se lo pasa a `GameSession`. Puedes ajustar los umbrales y las duraciones desde el asset. La sesión mantiene el nivel activo, los puntos acumulados y el tiempo restante de cada partida.

## Dirección del menú principal

El inicio desde `StartScreen` está dividido en tres componentes con responsabilidades equivalentes a las de la partida:

```text
MenuManager
├── coordina MenuHudController
├── coordina MenuAudioController
└── carga la siguiente escena
```

### [MenuManager](Assets/Scripts/UI/Menu/MenuManager.cs)

`MenuManager` recibe la acción de comenzar, comprueba que la pantalla inicial haya terminado y coordina la transición a `SetIdentifierScene`. Activa la respuesta visual y sonora, espera el tiempo configurado y carga la siguiente escena.

No contiene referencias a elementos visuales ni a assets de sonido.

### [MenuHudController](Assets/Scripts/UI/Menu/MenuHudController.cs)

`MenuHudController` mantiene la referencia al Animator del texto de inicio y activa su animación cuando `MenuManager` comienza la transición.

### [MenuAudioController](Assets/Scripts/UI/Menu/MenuAudioController.cs)

`MenuAudioController` mantiene los `SoundSO` propios del menú. Reproduce la música al entrar en la escena y el efecto de inicio cuando `MenuManager` se lo solicita.

## Controles de la partida

[GameplayInput](Assets/Scripts/Gameplay/Input/GameplayInput.cs) centraliza todas las acciones con las que el jugador controla la mesa. Lee las teclas configuradas en el mapa `Gameplay` de [PlayerInputActions](Assets/InputActions/PlayerInputActions.inputactions) e interpreta los toques del móvil. En `GameScene` y `TestScene`, los flippers, el lanzador y los spinners reciben una referencia al mismo `GameplayInput` de su escena desde el Inspector.

Cada controlador consulta el estado que necesita o se suscribe al aviso de su acción. Así, `GameplayInput` interpreta qué ha pulsado el jugador y cada objeto se encarga de aplicar su propio comportamiento.

| Acción | Teclado o pantalla táctil | Qué recibe el controlador |
| --- | --- | --- |
| Flipper izquierdo | Flecha izquierda o un dedo en la mitad izquierda | `LeftFlipperPressed` mientras se mantiene la pulsación |
| Flipper derecho | Flecha derecha o un dedo en la mitad derecha | `RightFlipperPressed` mientras se mantiene la pulsación |
| Cargar el lanzador | Espacio o exactamente dos dedos en pantalla | `LaunchPressed` mientras se cumple una de esas condiciones |
| Liberar el spinner | Inicio de una pulsación de Espacio o de un toque | El evento `SpinnerReleaseRequested`, una vez al iniciar cada pulsación |

- [FlipperController](Assets/Scripts/Gameplay/Table/FlipperController.cs) consulta en `FixedUpdate` el estado que corresponde a **Side** (**Left** o **Right**) y mueve el motor con la velocidad y el torque de su prefab. Al soltar, invierte el sentido para volver a reposo. Con un dedo en cada mitad, los dos flippers pueden activarse a la vez.
- [BallShooterController](Assets/Scripts/Gameplay/Launcher/BallShooterController.cs) carga mientras `LaunchPressed` es verdadero y aplica el impulso a la bola cuando pasa a falso. Las dos escenas usan el mismo prefab de lanzador.
- [SpinnerController](Assets/Scripts/Gameplay/Table/SpinnerController.cs) se suscribe a `SpinnerReleaseRequested` al activarse y se desuscribe al desactivarse. Libera la bola si la tiene atrapada cuando llega el aviso. Mantener Espacio pulsado sigue cargando el lanzador, mientras que el aviso al spinner se emite una vez al pulsar.

Los controles de los menús tienen sus propios mapas, `StartMenu` y `ScoreMenu`. La pausa y la reanudación se gestionan mediante botones de la interfaz.

## Pantalla de resultados y ranking

- [FinalScoreController](Assets/Scripts/UI/Results/FinalScoreController.cs) controla la pantalla de resultados. Muestra la puntuación final y los paneles de carga y error, coordina el envío y la consulta del ranking, y gestiona la vuelta al menú. En `ScoreScene`, los cinco textos de la tabla están asignados en el Inspector bajo **Ranking rows**. Si el servidor devuelve menos puntuaciones, las filas sobrantes quedan vacías.
- [RankingClient](Assets/Scripts/Ranking/RankingClient.cs) se comunica con el servidor. Envía la puntuación con una petición POST, consulta el ranking con GET y convierte el JSON recibido en una lista de `RankData`. Si una petición HTTP falla, devuelve el error para que la pantalla pueda mostrarlo.

### Seguridad de la API pendiente

La URL del ranking es pública. La clave que Unity envía en la cabecera `Authorization` está incluida en el cliente y se puede extraer de la build. Un archivo local ignorado por Git evita subir la clave al repositorio, pero la clave seguiría expuesta si acaba incluida en la build.

Queda pendiente revisar qué permisos da esa clave y cómo valida el servidor los envíos. La migración debe preparar primero el servidor para aceptar las operaciones autorizadas del juego sin una clave privada compartida en Unity. Si la clave actual ya se distribuyó, hay que tratarla como expuesta y sustituirla como parte de la migración.

## Modificaciones puntuales y por qué se hicieron

### Rebote del bumper

El bumper conserva la intensidad que calculaba antes para cada golpe. Aplica ese empujón en la dirección que va desde el centro del bumper hacia la bola. Así, el cálculo de la intensidad ya no desvía el empujón. [BumperController](Assets/Scripts/Gameplay/Table/BumperController.cs)

```csharp
Vector2 direction = (playerRbody.position - (Vector2)transform.position).normalized;
float impulseStrength = Vector2.Scale(direction, Vector2.Max(playerRbody.velocity, Vector2.one)).magnitude;
playerRbody.AddForce(direction * impulseStrength, ForceMode2D.Impulse);
```

### Referencias al gestor de partida

Los bumpers y los targets reciben su `GameManager` por el Inspector mediante un campo serializado. Antes lo buscaban por nombre, así que renombrar el objeto en la jerarquía rompía esa búsqueda. [BumperController](Assets/Scripts/Gameplay/Table/BumperController.cs) · [TargetController](Assets/Scripts/Gameplay/Table/TargetController.cs)

```csharp
[SerializeField] private GameManager _gameManager;
```

### Impactos y recorrido del target

Cada golpe válido da puntos, muestra dos destellos blancos y descuenta una vida al terminar. `_isProcessingHit` evita que otro golpe inicie una secuencia simultánea. El bucle usa la misma espera con el material blanco y con el normal. Un solo ajuste, **Flash Duration**, controla los dos tiempos. [TargetController](Assets/Scripts/Gameplay/Table/TargetController.cs)

```csharp
var flashStep = new WaitForSeconds(flashDuration);

for (int i = 0; i < FlashCount; i++)
{
    _spriteRenderer.sharedMaterial = hitFlashMaterial;
    yield return flashStep;
    _spriteRenderer.sharedMaterial = _originalMaterial;
    yield return flashStep;
}
```

Los puntos de movimiento también se asignan en el Inspector. Al iniciar, el script guarda sus posiciones. Así, añadir o reordenar hijos en la jerarquía no cambia el recorrido. [Target.prefab](Assets/Prefabs/Target.prefab)

```csharp
// Campos del componente
[SerializeField] private Transform firstWaypoint;
[SerializeField] private Transform secondWaypoint;

// Dentro de Awake, después de comprobar las referencias
_waypoint1 = firstWaypoint.position;
_waypoint2 = secondWaypoint.position;
```

### Filas del ranking

La pantalla usa los textos asignados en el Inspector. Para cada fila, comprueba si existe una puntuación en esa posición. Si faltan resultados, deja vacías las filas sobrantes. [FinalScoreController](Assets/Scripts/UI/Results/FinalScoreController.cs)

```csharp
int entryCount = rankData?.Count ?? 0;

for (int i = 0; i < _rankRows.Length; i++)
{
    TMP_Text row = _rankRows[i];
    if (row == null)
        continue;

    RankData entry = i < entryCount ? rankData[i] : null;
    row.SetText(entry == null ? string.Empty : entry.username + "  " + entry.score);
}
```

## Validación de referencias en el editor

`OnValidate()` es un método que Unity llama en el editor, por ejemplo, al cargar el componente o al cambiar un valor en el Inspector. Permite detectar referencias sin asignar mientras montas una escena o un prefab, antes de pulsar Play.

Los scripts agrupan estas comprobaciones en `#region Validation` al final de la clase. Los mensajes están en inglés y aparecen en la consola. Se usa `Debug.LogError` si falta una referencia imprescindible y `Debug.LogWarning` si falta algo que afecta a la presentación o a una función opcional.

Este fragmento de `DeadZonaController` avisa si falta la cámara de respawn. La bola puede reaparecer sin esa referencia, pero la cámara no pasará a seguirla. Al seleccionar el mensaje en la consola, `this` permite localizar el componente que lo emitió. [DeadZonaController](Assets/Scripts/Gameplay/Ball/DeadZonaController.cs)

```csharp
#region Validation
private void OnValidate()
{
    if (respawnCamera == null)
        Debug.LogWarning("Assign the respawn camera.", this);
}
#endregion
```

Otros ejemplos son **Input Actions** y **Bonus Config**, cuya ausencia genera un error, y **Hit Flash Material**, **Lives Container**, las filas del ranking y la música, que generan avisos. Estas comprobaciones ayudan a detectar problemas de configuración en el editor. Los controles que necesita el juego mientras se ejecuta se hacen en su propia lógica.

## Parámetros de Animator

### [AnimatorParams](Assets/Scripts/Miscellaneous/AnimatorParams.cs)

`AnimatorParams` centraliza los parámetros utilizados desde código para controlar los componentes `Animator`.

Los parámetros se convierten una sola vez mediante `Animator.StringToHash` y después se reutiliza el identificador entero generado. Esto ofrece dos ventajas principales:

- Evita repetir cadenas de texto por distintos scripts y reduce posibles errores tipográficos.
- Evita que Unity tenga que convertir repetidamente el nombre del parámetro durante la ejecución.

En lugar de escribir directamente el nombre:

```csharp
animator.SetTrigger("Blink");
```

se utiliza su referencia centralizada:

```csharp
animator.SetTrigger(AnimatorParams.blink);
```

Si se añade un parámetro nuevo a un Animator Controller y debe utilizarse desde código, también debe añadirse a `AnimatorParams`:

```csharp
public static readonly int newParameter =
    Animator.StringToHash("NewParameter");
```

El texto utilizado en `StringToHash` debe coincidir exactamente, incluyendo mayúsculas y minúsculas, con el parámetro definido en el Animator Controller.

## Sistema de audio

El sistema de audio está dividido en tres piezas:

```text
SoundSO             Define qué sonido se puede reproducir y sus ajustes.
GameAudioController Decide cuándo debe sonar el audio de la partida.
AudioManager        Reproduce el sonido y controla el estado global del audio.
```

### [SoundSO](Assets/Scripts/Audio/SoundSO.cs) y los ScriptableObjects

`SoundSO` es un `ScriptableObject` que contiene la configuración de un sonido:

- Uno o varios `AudioClip`.
- Volumen.
- Rango de variación del pitch.
- Grupo del `AudioMixer`.

Un `ScriptableObject` es un contenedor de datos de Unity que se guarda como un asset independiente. No necesita estar añadido a un `GameObject` y puede ser referenciado desde diferentes escenas, prefabs y componentes.

En este caso permite definir un sonido una sola vez y reutilizarlo donde sea necesario. Si se modifica su volumen, sus clips o su grupo de mezcla, todos los componentes que referencian ese asset utilizarán la nueva configuración.

La posibilidad de incluir varios clips sirve para guardar diferentes variaciones de un mismo sonido. Al reproducirlo se elige uno de ellos aleatoriamente, evitando que efectos frecuentes suenen siempre exactamente igual. Un `SoundSO` también puede contener un único clip.

Para crear uno desde Unity:

```text
Create → Scriptable Objects → Audio → Sound
```

Después se añaden los clips y se configura el resto de sus propiedades desde el Inspector.

### [AudioManager](Assets/Scripts/Audio/AudioManager.cs)

`AudioManager` es el reproductor global de audio. Contiene un `AudioSource` para música y otro para efectos, y ofrece operaciones para:

- Reproducir música desde un `SoundSO`.
- Reproducir efectos desde un `SoundSO`.
- Detener la música.
- Silenciar o reactivar el audio.

Hereda de `PersistentSingleton<AudioManager>`, por lo que existe una sola instancia y se conserva al cambiar de escena mediante `DontDestroyOnLoad`.

`AudioManager` no contiene referencias a sonidos concretos ni conoce las reglas de la partida. Recibe un `SoundSO` y se limita a reproducirlo.

Ejemplo de reproducción:

```csharp
[SerializeField] private SoundSO clickSound;

private void PlayClickSound()
{
    AudioManager.Instance.PlaySFX(clickSound);
}
```

### [GameAudioController](Assets/Scripts/Audio/GameAudioController.cs)

`GameAudioController` controla el audio específico de una partida. Mantiene las referencias a la música de gameplay y a los sonidos relacionados con el bonus.

Recibe la misma `GameSession` creada por `GameManager` y se suscribe a sus eventos. Cuando aumenta el bonus o se pierde, solicita al `AudioManager` que reproduzca el `SoundSO` correspondiente.

Esto mantiene separadas dos decisiones:

- `GameAudioController` decide cuándo y qué sonido corresponde a un evento de la partida.
- `AudioManager` decide cómo reproducir el `SoundSO` recibido.

Un controlador de audio no es obligatorio para cada pantalla. Los componentes sencillos pueden referenciar directamente un `SoundSO` y solicitar su reproducción al `AudioManager`. Un controlador específico resulta útil cuando es necesario agrupar varios sonidos relacionados con un mismo sistema.

## Singletons

Las clases genéricas `Singleton<T>` y `PersistentSingleton<T>` permiten implementar componentes de los que debe existir una única instancia.

Su uso debe reservarse para servicios realmente globales. No todos los controladores necesitan ser singletons.

### [Singleton\<T\>](Assets/Scripts/Miscellaneous/Singleton.cs)

`Singleton<T>` proporciona una propiedad estática `Instance` y garantiza que solamente permanezca una instancia activa del componente. Si aparece un duplicado, su `GameObject` se destruye.

Esta variante no impide que la instancia original se destruya al cambiar de escena.

Ejemplo:

```csharp
public class ExampleManager : Singleton<ExampleManager>
{
    public void ExecuteAction()
    {
        // Acción del servicio.
    }
}
```

Desde otro componente se puede acceder mediante:

```csharp
ExampleManager.Instance.ExecuteAction();
```

### [PersistentSingleton\<T\>](Assets/Scripts/Miscellaneous/Singleton.cs)

`PersistentSingleton<T>` hereda de `Singleton<T>` y añade `DontDestroyOnLoad`. Se utiliza para servicios que deben mantenerse disponibles durante los cambios de escena.

`AudioManager` es un ejemplo:

```csharp
public class AudioManager : PersistentSingleton<AudioManager>
{
    // Reproducción y control global del audio.
}
```

Las ventajas de utilizar estas clases base son:

- La gestión de `Instance` no se repite en cada manager.
- Todos los singletons siguen el mismo comportamiento frente a duplicados.
- La persistencia entre escenas queda explícita en la herencia de la clase.

Estas clases no crean automáticamente una instancia. El componente correspondiente debe existir previamente en una escena o ser instanciado por otro sistema antes de acceder a `Instance`.
