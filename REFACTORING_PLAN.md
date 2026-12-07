# Plan de refactorización de código de TAPCE

## Propósito del documento

Este documento es una propuesta inicial y un documento vivo. No autoriza por sí mismo ningún cambio de código.

La refactorización se realizará por fases. Antes de comenzar cada fase se revisará su alcance y se esperará la aprobación explícita. Después de implementar una fase se validará el comportamiento antes de continuar con la siguiente.

### Criterios acordados

- El proyecto está en una etapa temprana y las escenas se utilizan para experimentar. La consolidación o limpieza de escenas no forma parte de esta propuesta por ahora.
- Los cambios se harán en la rama `feat/code-refactor`.
- Se empezará por organización y cambios estructurales grandes, y se terminará con limpieza y microoptimizaciones.
- La estructura y presentación del Inspector seguirá un estilo similar al proyecto `ButterflyCatcher`: campos privados serializados, regiones, cabeceras, espacios, tooltips y componentes requeridos cuando corresponda.
- Se añadirá un `AnimatorParams` inspirado en el del proyecto de referencia.
- No se eliminarán prototipos ni scripts de prueba hasta la última fase y solo después de comprobar sus referencias.

---

# Parte 1. Propuesta de organización de carpetas

## Problema actual

La carpeta `Assets/Scripts/Controller` agrupa elementos que tienen responsabilidades muy diferentes: gestión de partida, bola, flippers, obstáculos, puertas, bonus y respawn. La carpeta informa de que una clase es un “controller”, pero no permite localizar rápidamente a qué parte del juego pertenece.

La propuesta es organizar principalmente **por funcionalidad**. De esta forma, los scripts que suelen cambiar juntos permanecen juntos.

## Estructura propuesta

```text
Assets/
└── Scripts/
    ├── Core/
    │   ├── GameFlow/
    │   │   └── GameManager.cs
    │   ├── Session/
    │   │   └── GameSession.cs
    │   └── Constants/
    │       ├── AnimatorParams.cs
    │       ├── PlayerPrefsKeys.cs
    │       └── SceneNames.cs
    │
    ├── Input/
    │   └── GameplayInput.cs
    │
    ├── Gameplay/
    │   ├── Ball/
    │   │   ├── PlayerController.cs
    │   │   └── BallShooterController.cs
    │   ├── Flippers/
    │   │   └── FlipperController.cs
    │   ├── Obstacles/
    │   │   ├── BumperController.cs
    │   │   ├── SlingshotController.cs
    │   │   ├── SpinnerController.cs
    │   │   └── TargetController.cs
    │   ├── Teleport/
    │   │   └── TransportHole.cs
    │   ├── Lanes/
    │   │   ├── OpenDoorController.cs
    │   │   └── CloseDoorController.cs
    │   ├── Bonus/
    │   │   ├── BonusItemController.cs
    │   │   └── BonusConfig.cs
    │   └── Respawn/
    │       └── DeadZoneController.cs
    │
    ├── UI/
    │   ├── HUD/
    │   │   ├── GameHudController.cs
    │   │   └── FloatingPoints.cs
    │   ├── Menus/
    │   │   ├── PauseMenu.cs
    │   │   ├── StartGame.cs
    │   │   ├── ConfirmPlayerID.cs
    │   │   └── ChangeIDLetter.cs
    │   ├── Ranking/
    │   │   ├── FinalScorePresenter.cs
    │   │   ├── RankingClient.cs
    │   │   └── RankEntry.cs
    │   └── Splash/
    │       └── SplashScreenController.cs
    │
    ├── Audio/
    │   └── AudioManager.cs
    │
    └── Animation/
        ├── ButtonShineAnimation.cs
        ├── LifeBallBlinkAnimation.cs
        └── ScoreSceneTapceFallingAnimation.cs

Assets/
└── Tests/
    ├── EditMode/
    └── PlayMode/
```

Esta estructura es una orientación. Una carpeta no se creará hasta que contenga o vaya a contener una responsabilidad real. Tampoco se propone crear carpetas vacías solo para cumplir el esquema.

## Criterios de organización

- `Core`: coordinación y conceptos que afectan a toda la partida. No contendrá UI ni físicas concretas.
- `Input`: transforma teclado y pantalla táctil en acciones del juego.
- `Gameplay`: comportamiento propio de la mesa de pinball.
- `UI`: presentación e interacción de interfaces, separada por pantalla o función.
- `Audio`: reproducción y configuración de sonido.
- `Animation`: comportamientos puramente visuales relacionados con Animator.
- `Tests`: pruebas separadas del código de ejecución.

## Cómo mover los scripts

Los movimientos se harán desde Unity o moviendo siempre el archivo `.cs` junto con su `.meta`. El GUID del `.meta` es lo que mantiene las referencias de escenas y prefabs. No se moverán todos los scripts a la vez: se hará por bloque funcional y se comprobará que Unity no muestra componentes `Missing Script`.

## Decisión pendiente antes de ejecutar esta parte

Validar los nombres de las carpetas y decidir si se prefiere `UI/HUD` o `UI/Gameplay`. No se moverá ningún archivo hasta recibir aprobación.

---

# Parte 2. Arquitectura de la partida

## Objetivo

Evitar que `GameManager` se convierta en un “gran maestro” que conoce y realiza todas las tareas. El `GameManager` debe actuar como **director de la partida**, no como trabajador de cada sistema.

Para el tamaño actual de TAPCE se proponen inicialmente tres piezas principales. No se propone dividir el proyecto en una gran cantidad de servicios.

## 2.1 `GameManager`: coordinador del flujo

Responsabilidades propuestas:

- Crear o reiniciar una sesión.
- Coordinar inicio, pausa, reanudación y fin de partida.
- Recibir acontecimientos importantes como “se han agotado las vidas”.
- Decidir cuándo guardar la puntuación final y cambiar de pantalla.
- Mantener la referencia a la sesión actual.
- Coordinar sistemas de alto nivel sin actualizar directamente textos, sliders o animaciones.

No debería:

- Cambiar textos o sliders del HUD.
- Buscar objetos por nombre.
- Contener la tabla de balance del bonus.
- Instanciar y configurar directamente los puntos flotantes.
- Reproducir cada sonido concreto.
- Ser la fuente de entrada de teclado o multitouch.

La idea es que al leer `GameManager` se pueda entender el flujo global de una partida sin atravesar detalles de presentación.

## 2.2 `GameSession`: estado y reglas de una partida

`GameSession` representará una partida concreta y contendrá:

- Puntuación actual.
- Vidas actuales.
- Nivel o multiplicador de bonus.
- Puntos acumulados hacia el siguiente bonus.
- Tiempo restante del bonus.
- Identificador del jugador cuando sea necesario durante la partida.

Expondrá operaciones con intención, por ejemplo:

- `Reset()`
- `AddScore(baseReward)`
- `LoseLife()`
- `SetBonusLevel(level)`
- `UpdateBonusTimer(deltaTime)`

También notificará cambios mediante eventos como:

- `ScoreChanged`
- `LivesChanged`
- `BonusChanged`
- `BonusTimeChanged`
- `GameOver`

No conocerá `TMP_Text`, `Slider`, `Animator`, `AudioSource`, escenas ni prefabs. Esto permite probar puntuación, vidas y bonus sin abrir una escena de Unity.

### ¿Por qué no dejar ese estado en la UI?

Actualmente los puntos están en un campo `static` de `PointCounterController`, y las vidas se deducen del ancho de una imagen. Esto hace que la presentación sea la fuente de verdad. Si cambia el diseño del HUD, podría cambiar accidentalmente la lógica.

Con `GameSession`, el flujo correcto será:

```text
Colisión de gameplay
        ↓
GameSession modifica score/vidas/bonus
        ↓
GameSession emite un evento
        ↓
GameHudController actualiza la presentación
```

## 2.3 `GameHudController`: presentación del HUD

Responsabilidades propuestas:

- Mantener referencias serializadas a textos, imágenes, sliders y animators del HUD.
- Escuchar los cambios de `GameSession`.
- Formatear la puntuación, vidas, multiplicador y temporizador.
- Activar animaciones visuales del bonus.
- Pedir al sistema de puntos flotantes que muestre una recompensa.

No calculará puntuaciones ni decidirá cuándo termina una partida.

El nombre puede ser `GameHudController`, `GameHudView` o `GameplayUIController`. Se propone `GameHudController` porque describe con precisión que controla únicamente el HUD durante la partida.

## 2.4 ¿Por qué dividir el `GameManager`?

La división aporta beneficios concretos:

1. **Menos efectos secundarios:** modificar el texto del bonus no puede romper el cálculo del bonus.
2. **Pruebas más sencillas:** `GameSession` puede comprobarse sin escena, Canvas, Animator ni AudioManager.
3. **Cambios visuales más seguros:** se puede rediseñar el HUD sin tocar las reglas.
4. **Lectura más rápida:** cada script tiene un motivo claro para cambiar.
5. **Menos referencias obligatorias:** el `GameManager` no falla porque falta un texto o animator opcional.
6. **Reutilización:** una sesión puede alimentar otro HUD, una pantalla de depuración o una repetición.

La división también tiene un coste: aparecen más archivos y conexiones mediante eventos. Por eso se limita inicialmente a estas tres piezas. Si más adelante la gestión del bonus crece mucho, se valorará extraer `BonusController`; no se hará de entrada.

## 2.5 Organización del Inspector

Se seguirá el estilo indicado:

```csharp
#region Params
[Header("UI References")]
[Space(10)]
[SerializeField] private TMP_Text scoreText;
[SerializeField] private TMP_Text bonusText;
[SerializeField] private Slider bonusSlider;
#endregion
```

Además:

- Los campos serán privados salvo que exista un motivo real para exponerlos.
- Se usarán `[Min]`, `[Range]` y `[Tooltip]` en valores configurables.
- Se añadirá `[RequireComponent]` cuando el script no pueda funcionar sin ese componente.
- Las referencias obtenidas por `GetComponent` se cachearán en `Awake`.
- Se evitarán regiones demasiado pequeñas o que oculten un script desordenado. Las regiones agruparán secciones reales: parámetros, ciclo de vida, suscripciones, input y lógica pública/privada.

---

# Parte 3. Configuración del sistema de bonus mediante ScriptableObject

## Propuesta

Crear un `BonusConfig : ScriptableObject` que contenga una lista serializable de niveles:

```text
BonusLevelData
- multiplier
- pointsRequired
- duration
```

`GameSession` utilizará esa configuración, pero el asset no almacenará el estado vivo de la partida.

## Ventajas frente al diccionario construido en código

- Los valores se ajustan desde el Inspector sin modificar ni recompilar C#.
- Todos los niveles son visibles juntos y resultan más fáciles de balancear.
- Se pueden validar multiplicadores repetidos, duraciones negativas o listas vacías mediante `OnValidate`.
- Se pueden crear configuraciones diferentes para dificultad, pruebas o eventos.
- Las reglas dejan de estar mezcladas con UI, audio y control de tiempo.
- Los cambios de balance producen un diff del asset, separado de los cambios de comportamiento del código.

## Por qué no guardar el bonus actual en el ScriptableObject

Los ScriptableObjects son assets compartidos. Si se usa el asset como estado mutable durante la partida, puede conservar valores inesperados en Editor o compartirlos entre consumidores. El SO contendrá únicamente **configuración inmutable en ejecución**; el nivel y tiempo actuales vivirán en `GameSession`.

---

# Parte 4. Ranking, configuración y seguridad

## 4.1 ¿Existe un equivalente a `.env` en Unity?

Puede utilizarse un archivo `.env` ignorado por Git, variables de entorno del sistema o secretos de CI para el proceso de build. Esto sirve para no publicar el secreto en el repositorio, pero **no consigue mantenerlo secreto dentro del juego**.

Si durante el build el valor se introduce en el APK, un usuario puede extraerlo mediante análisis del binario, memoria o tráfico. Lo mismo sucede si se guarda en:

- Un ScriptableObject.
- `PlayerPrefs`.
- `Resources` o `StreamingAssets`.
- Una constante C#.
- Un archivo cifrado cuya clave también está en el cliente.

En desarrollo web, un `.env` solo es secreto cuando la variable se usa exclusivamente en el servidor. Si el bundler la incorpora al JavaScript del navegador, también pasa a ser pública.

### Uso recomendado en TAPCE

- **URL y configuración no secreta:** `RankingConfig` o configuración inyectada durante el build.
- **Secretos reales:** únicamente en Vercel/backend o en el proveedor de CI.
- **Cliente Unity:** llama a una API pública y limitada. El servidor valida, limita frecuencia y decide qué operaciones acepta.
- Rotar la clave que ya ha estado incluida en el cliente cuando se modifique el backend.

Para un ranking de arcade, el servidor debería validar al menos formato del identificador, rango de puntuación, tamaño de la petición y frecuencia. Ocultar una clave en Unity no evita puntuaciones manipuladas.

## 4.2 Separación propuesta

### `RankEntry`

Modelo de datos:

- `username`
- `score`

No contiene UI ni red.

### `RankingClient`

Se encarga exclusivamente de la comunicación:

- Construir y serializar la petición de publicación.
- Enviar `POST` y `GET`.
- Configurar headers no secretos.
- Gestionar timeout y resultados HTTP.
- Deserializar la respuesta.
- Devolver éxito, datos o un error controlado.

No conoce paneles, animaciones, `TMP_Text` ni nombres de GameObjects.

### `FinalScorePresenter`

Se encarga de la pantalla:

- Obtener la puntuación final y el identificador.
- Mostrar estado de carga, error o ranking.
- Pedir a `RankingClient` que publique/recupere datos.
- Rellenar una lista serializada de filas.
- Permitir continuar cuando corresponda.

No construye JSON ni interpreta directamente códigos de red.

## 4.3 Ventaja de esta separación

- Se puede cambiar Vercel, la URL o el formato de API sin tocar la pantalla.
- Se puede rediseñar el ranking sin tocar las peticiones.
- Es posible probar la UI con datos simulados y probar el cliente HTTP sin Canvas.
- Los estados de error quedan explícitos.
- Se evita que un único script mezcle persistencia, red, formato, navegación e interfaz.

## 4.4 Robustez de la tabla

Las cinco referencias `TMP_Text` se serializarán como lista. El código recorrerá solo los resultados disponibles, limpiará filas sobrantes y manejará respuestas vacías o JSON inválido. No se asumirá que el servidor devuelve siempre cinco posiciones.

---

# Parte 5. Corrección del slingshot

El código actual contiene:

```csharp
rigidbody.velocity.Set(0f, 0f);
```

`Vector2` es un tipo valor (`struct`). La propiedad `rigidbody.velocity` devuelve una copia del vector. `Set` modifica esa copia temporal y después se pierde; no cambia la velocidad almacenada en el `Rigidbody2D`.

La intención debe expresarse mediante una asignación:

```csharp
rigidbody.velocity = Vector2.zero;
```

Esto sí invoca el setter de la propiedad y actualiza la velocidad física.

Durante esta fase también se revisará:

- Renombrar `SlignshotController` a `SlingshotController` sin perder referencias serializadas.
- Comprobar que `attachedRigidbody` no sea nulo.
- Sustituir `System.Math` por `Mathf` para mantener tipos `float` y consistencia con Unity.
- Hacer configurables y visibles en Inspector las fuerzas mínima y adicional.
- Validar la dirección de impulso de los slingshots izquierdo y derecho.

El cambio se probará por separado antes de modificar otros elementos físicos.

---

# Parte 6. Sistema de input unificado

## Problema actual

Cada flipper y lanzador pregunta directamente al teclado o a `Touch.activeTouches`. Además, varios componentes habilitan y deshabilitan `EnhancedTouchSupport`, que es un sistema global.

Esto provoca:

- Repetición de la misma lógica.
- Posibles interferencias cuando un componente se deshabilita.
- Reglas táctiles repartidas entre scripts de física.
- Dificultad para cambiar controles o simular input en pruebas.

## Propuesta

Ampliar `PlayerInputActions.inputactions` con un mapa `Gameplay` y acciones como:

- `LeftFlipper`
- `RightFlipper`
- `Launch`
- `ReleaseSpinner`
- `Pause`

Un `GameplayInput` será el único responsable de interpretar dispositivos. Por ejemplo, podrá traducir un toque en la mitad izquierda a `LeftFlipper` y uno en la derecha a `RightFlipper`.

Los controladores de física recibirán un estado sencillo:

```text
Input System / Enhanced Touch
            ↓
       GameplayInput
       ↙     ↓      ↘
LeftFlipper RightFlipper Launcher
```

El flipper no necesita saber si la acción procede de una flecha, un dedo o un mando; solo necesita saber si está pulsado.

## Ventajas

- Un único lugar controla la activación y suscripción a Enhanced Touch.
- Se pueden añadir mando, accesibilidad o reasignación sin modificar físicas.
- El input se lee en `Update`, y el resultado se aplica a físicas en `FixedUpdate`.
- Los controladores izquierdo y derecho pueden unificarse en un mismo `FlipperController` configurable.
- Es más sencillo comprobar el comportamiento enviando estados de input simulados.

No se cambiará todo el input de una vez. Primero se definirá el mapa y después se migrará un elemento, preferiblemente los flippers, para validar el patrón.

---

# Parte 7. Física 2D

Cada cambio de esta parte se implementará y probará de manera independiente para evitar alterar simultáneamente el tacto del pinball.

## 7.1 Flippers

- Unificar los controladores izquierdo y derecho.
- Serializar una dirección o signo de motor en lugar de duplicar el script.
- Mantener lectura de input en `Update` y cambios físicos en `FixedUpdate`.
- Aplicar el motor solamente cuando cambia el estado de pulsación, no reasignar exactamente la misma estructura en todos los pasos físicos.
- Mantener velocidad y torque como parámetros visibles y validados en Inspector.

## 7.2 Spinner

- Renombrar el booleano privado `enabled`; actualmente oculta la propiedad `Behaviour.enabled` de Unity y puede inducir a errores.
- Suscribirse a input en `OnEnable` y desuscribirse en `OnDisable`.
- Deshabilitar correctamente Enhanced Touch si continúa utilizándose temporalmente.
- Usar `Time.fixedDeltaTime` dentro de `FixedUpdate`.
- Validar `joint` y `stuckBody` antes de utilizarlos.
- Separar claramente estados libre, reteniendo bola y cooldown.

## 7.3 Bumper

- Sustituir el cálculo componente a componente por una dirección radial y una magnitud de impulso explícita.
- Serializar la fuerza del bumper.
- Mantener un cooldown de recompensa independiente y claramente nombrado.
- Evitar que un mismo contacto conceda varias recompensas no deseadas.

## 7.4 Target

- Añadir un estado de impacto para que varias colisiones no inicien simultáneamente varias corutinas.
- Conceder una sola recompensa por impacto válido.
- Separar la configuración de movimiento de la configuración de recompensa.
- Cachear waypoints o serializarlos explícitamente en vez de depender de los hijos 0 y 1.

## 7.5 TransportHole

- Cachear collider, joint y referencias del destino.
- Bloquear nuevas entradas mientras un teletransporte está en curso.
- Validar `attachedRigidbody` y animator.
- Sustituir `Invoke("ResetColliders")` por una llamada tipada/corutina para evitar nombres de métodos en strings.
- Asegurar la restauración de colliders y joints aunque el objeto se desactive durante la secuencia.

## 7.6 Respawn y vidas

- Dejar de usar el ancho de una imagen como contador de vidas.
- `GameSession` reducirá las vidas y notificará el nuevo valor.
- `GameHudController` actualizará las imágenes.
- `GameManager` coordinará respawn o fin de partida.
- La cámara recibirá una referencia al nuevo jugador mediante un componente responsable del respawn, en vez de buscar y configurar componentes repetidamente.

## 7.7 Puertas y lanzador

- Mantener temporalmente las implementaciones experimentales.
- Elegir la implementación definitiva solo en la fase de limpieza.
- Valorar combinar `OpenDoorController` y `CloseDoorController` en un trigger configurable cuando el comportamiento se estabilice.

---

# Parte 8. Animaciones y `AnimatorParams`

## 8.1 `AnimatorParams`

Se propone aplicar el patrón del archivo de referencia: convertir los nombres a hashes una sola vez y utilizar identificadores tipados en todos los `SetTrigger`, `SetBool` y `SetFloat`.

Para evitar una lista plana difícil de mantener, TAPCE puede agruparlos mediante clases estáticas anidadas:

```csharp
public static class AnimatorParams
{
    public static class Menu
    {
        public static readonly int Started = Animator.StringToHash("Started");
        public static readonly int Blink = Animator.StringToHash("MenuTapceBlinks");
    }

    public static class Player
    {
        public static readonly int Respawn = Animator.StringToHash("Respawn");
        public static readonly int Disappear = Animator.StringToHash("Disappear");
        public static readonly int Appear = Animator.StringToHash("Appear");
    }

    public static class Bonus
    {
        public static readonly int Update = Animator.StringToHash("UpdateBonus");
        public static readonly int Blink = Animator.StringToHash("Blink");
    }
}
```

Ventajas:

- Evita repetir strings por el proyecto.
- Reduce errores tipográficos.
- El hash se calcula una sola vez.
- Permite localizar todos los parámetros usados por código.
- La agrupación evita confundir parámetros con el mismo nombre pertenecientes a animators diferentes.

`AnimatorParams` solo contendrá identificadores. No gestionará el estado de los animators ni sustituirá a los scripts de animación.

## 8.2 Corutinas desde `OnEnable`

La propuesta de usar `OnEnable` sigue siendo apropiada para animaciones visuales repetitivas, pero debe implementarse con control explícito:

```text
OnEnable  → iniciar una única corutina y guardar su referencia
OnDisable → detenerla y limpiar la referencia
```

La ventaja frente a comprobar una bandera en cada `Update` es que no se ejecuta una condición todos los frames para una tarea que solo necesita despertarse cada varios segundos. También queda ligado al ciclo de vida del objeto.

No se aplicará ciegamente:

- Si la animación debe comenzar una sola vez durante toda la vida del objeto, puede corresponder `Start`.
- Si se debe reiniciar cada vez que el objeto reaparece, corresponde `OnEnable`.
- Si depende de una transición de gameplay, debe iniciarse mediante un evento o método explícito.

En `LifeBallBlinkAnimation` y `ScoreSceneTapceFallingAnimation` la intención parece ser un bucle mientras el objeto esté activo, por lo que `OnEnable`/`OnDisable` encaja mejor. Se confirmará visualmente antes de modificarlo.

## 8.3 Finales de animación

Cuando una acción dependa exactamente del final de un clip, se preferirá:

- Un Animation Event y un pequeño bridge cuando el evento pertenezca al clip.
- Una StateMachineBehaviour cuando dependa del estado del Animator.
- Una duración fija solo si forma parte deliberada del diseño.

Leer la duración inmediatamente después de cambiar un bool puede devolver todavía el estado anterior del Animator, por lo que `ButtonShineAnimation` necesita revisión.

---

# Parte 9. Referencias y robustez de componentes

## Referencias

Se reemplazarán gradualmente búsquedas por nombre como `GameObject.Find("GameManager")` y `GameObject.Find("AudioManager")`.

Orden de preferencia:

1. `[SerializeField]` para relaciones de escena o prefab.
2. `GetComponent` cacheado para componentes del mismo objeto.
3. Referencia controlada a un servicio persistente cuando corresponda.
4. Eventos cuando el emisor no debe conocer al receptor, especialmente gameplay → UI.

## ¿Qué significa cachear un componente?

Significa obtenerlo una vez y conservar la referencia:

```csharp
private Collider2D cachedCollider;

private void Awake()
{
    cachedCollider = GetComponent<Collider2D>();
}
```

Después se usa `cachedCollider` en lugar de ejecutar `GetComponent<Collider2D>()` cada vez. Esto mejora claridad, evita búsquedas repetidas y centraliza la validación. TAPCE ya lo hace en varios scripts; se aplicará donde todavía se repite, especialmente en `TransportHole` y en la configuración de puntos flotantes.

## Validación

- `[RequireComponent]` para dependencias obligatorias del mismo GameObject.
- Comprobaciones en `Awake` para referencias serializadas críticas.
- `OnValidate` para configuraciones de arrays, rangos y listas.
- Mensajes de error concretos que indiquen objeto y referencia ausente.

---

# Parte 10. Optimizaciones y aclaraciones

## 10.1 LINQ

LINQ (`System.Linq`) permite consultar colecciones con métodos como `Any`, `Where`, `First` o `ToList`. Es expresivo, pero algunas operaciones crean enumeradores, listas temporales o closures.

En TAPCE se usa, por ejemplo:

- `activeTouches.Any(...)` en cada `Update` de los flippers.
- `alpha.ToList().FindIndex(...)` cada vez que se cambia una letra.
- `_currentID.ToArray()` repetidamente para acceder a caracteres.

Con pocos elementos el coste es pequeño y no es un problema urgente. Aun así, en código ejecutado cada frame es sencillo evitarlo con un bucle `for`. En `ChangeIDLetter`, ni siquiera hace falta crear una lista: se puede obtener el índice del carácter y aplicar aritmética circular.

Este cambio se considera limpieza/optimización, no una prioridad arquitectónica.

## 10.2 Pool de puntos flotantes

Actualmente cada recompensa crea un objeto con `Instantiate` y lo destruye un segundo después. Un pool mantiene un pequeño conjunto de objetos desactivados y los reutiliza.

Ventajas:

- Menos creación y destrucción de GameObjects durante el juego.
- Menos basura para el recolector de memoria.
- Menos picos si se producen muchos impactos seguidos.

Primero se corregirá el flujo para instanciar/configurar la **instancia**, no modificar el prefab antes de instanciarlo. El pool se añadirá después, si el profiler o la frecuencia de impactos lo justifican.

## 10.3 Logs de desarrollo

Los logs actuales son temporales y no se eliminarán hasta la fase de limpieza. Si en el futuro interesa conservar diagnóstico, puede condicionarse:

```csharp
#if UNITY_EDITOR || DEVELOPMENT_BUILD
Debug.Log("...");
#endif
```

Así aparece en Editor y builds de desarrollo, pero no en la build final. También se puede crear un helper con `[Conditional]` para no repetir directivas. No hace falta introducirlo si simplemente se van a retirar los logs.

## 10.4 Evitar escrituras físicas idénticas

Los flippers reconstruyen y asignan el mismo `JointMotor2D` en cada `FixedUpdate`, incluso cuando el dedo continúa en el mismo estado.

Se puede recordar el último estado y actualizar el motor únicamente al pasar de reposo a pulsado o de pulsado a reposo. El joint conserva su configuración entre frames. Esto reduce trabajo y, sobre todo, hace explícitas las transiciones. Es una microoptimización; se realizará al unificar los flippers, no como una fase independiente.

## 10.5 Otras mejoras menores

- Usar TextMesh Pro para los puntos flotantes en lugar de `TextMesh` legado.
- Eliminar imports no utilizados, especialmente dependencias accidentales de Visual Scripting.
- Sustituir strings de escenas y claves de PlayerPrefs por constantes agrupadas.
- Mantener nombres y convenciones consistentes.
- Añadir `FormerlySerializedAs` cuando se renombren campos serializados.

---

# Parte 11. Pruebas y validación

## Pruebas Edit Mode

- Suma de puntuación con multiplicador.
- Progresión, expiración y reinicio del bonus.
- Pérdida de vidas y señal de fin de partida.
- Cambio circular de letras.
- Ranking con 0, menos de 5, 5 y más de 5 resultados.
- Validación de una configuración de bonus incorrecta.

## Pruebas Play Mode

- Pausa y reanudación restauran `Time.timeScale`.
- Una nueva sesión empieza con score, vidas y bonus correctos.
- Respawn actualiza el seguimiento de cámara.
- Flippers responden a cada mitad de pantalla y teclado.
- Spinner se libera una sola vez por acción.
- Teletransporte no duplica entradas ni deja colliders deshabilitados.
- El ranking muestra correctamente loading, éxito y error.

## Validación por fase

Cada fase deberá cumplir:

1. Unity compila sin errores.
2. No aparecen componentes `Missing Script`.
3. Se ejecuta la prueba funcional específica del cambio.
4. Se revisa el diff antes de continuar.
5. La siguiente fase espera aprobación explícita.

---

# Parte 12. Limpieza final

Esta será deliberadamente la última fase.

- Elegir la implementación definitiva del lanzador.
- Renombrar scripts que conserven `TEST` cuando sean definitivos.
- Eliminar únicamente scripts y prefabs sin referencias tras buscar sus GUID.
- Retirar logs temporales y comentarios obsoletos.
- Eliminar `using` no utilizados.
- Revisar paquetes realmente usados.
- Excluir prototipos del build cuando dejen de ser necesarios.
- Revisar nombres con erratas como `Slignshot` y `DeadZona` conservando referencias mediante `.meta`, `MovedFrom` o migración controlada.

---

# Orden de trabajo propuesto

## Fase 1 — Organización de carpetas

- Validar el árbol propuesto.
- Mover scripts por bloques conservando `.meta`.
- No modificar comportamiento.

## Fase 2 — Base arquitectónica

- Crear `GameSession`.
- Reducir `GameManager` a coordinación.
- Crear `GameHudController`.
- Migrar score y vidas sin cambiar el bonus todavía, si conviene reducir riesgo.

## Fase 3 — Bonus configurable

- Implementado. [BonusConfig](Assets/Scriptable%20Objects/BonusConfig.asset) contiene los nueve niveles con sus umbrales y duraciones originales. `GameManager` usa el mismo asset en `GameScene` y `TestScene`, y `GameSession` controla el estado del bonus y sus eventos.
- Verificado. La compilación pasa y los nueve pares de umbral y duración coinciden con los originales.
- Pendiente. Comprobar la subida de nivel y la expiración en Play Mode.

## Fase 4 — Ranking

- Implementado. `FinalScoreController` controla la pantalla y `RankingClient` se encarga de las peticiones HTTP y de leer la respuesta como una lista de `RankData`.
- Implementado. La tabla usa cinco referencias asignadas en el Inspector y deja vacías las filas sin resultado.
- Aplazado. Revisar qué protege la clave que Unity envía al servidor y acordar un mecanismo que mantenga las credenciales privadas en el servidor.

## Fase 5 — Input

- Implementado para los flippers. El mapa `Gameplay` define las flechas y `GameplayInput` combina esas acciones con los toques por mitad de pantalla.
- Implementado para el lanzador. Ambas escenas usan `BallShooterController` y leen `LaunchPressed` de `GameplayInput`.
- Implementado para el spinner. `GameplayInput` avisa al iniciar una pulsación de Espacio o un toque y `SpinnerController` libera la bola si está atrapada.
- Pendiente. Validar en Play Mode el lanzador de `GameScene` y la liberación del spinner en ambas escenas.

## Fase 6 — Física

- Corregir slingshot.
- Implementado. Ambos prefabs usan `FlipperController`. El selector `Side` determina la entrada y el sentido del motor. Se conservan las referencias de escena y los ajustes de velocidad y torque.
- Revisar spinner, bumper, target, teletransporte y respawn uno por uno.

## Fase 7 — Animaciones y referencias

- Crear `AnimatorParams`.
- Migrar hashes por grupos.
- Revisar ciclos de corutinas y eventos de animación.
- Sustituir búsquedas frágiles y añadir validaciones.

## Fase 8 — Optimización medida

- Corregir creación/configuración de puntos flotantes.
- Añadir pool si resulta apropiado.
- Retirar LINQ de rutas frecuentes.
- Evitar escrituras físicas redundantes.

## Fase 9 — Limpieza

- Retirar prototipos confirmados, logs e imports.
- Normalizar nombres y revisar paquetes.

---

# Próxima decisión

Tras validar el lanzador y el spinner en Play Mode, el siguiente bloque propuesto es la **Fase 6: física**, empezando por el slingshot. La organización de carpetas queda para el final.
