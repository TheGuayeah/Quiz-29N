# Quiz 29N: ¿De quién es la propuesta?

Juego para las elecciones generales del 29N: lees una propuesta real de un programa electoral, sin marca ni pista de origen, y adivinas qué partido la firma. Tiene cinco modos:

- **Clásico:** 12 propuestas al azar, sin tiempo.
- **Por tema:** 12 propuestas del tema que elijas.
- **A ciegas:** eliges propuestas sin saber de quién son y al final ves con qué partidos coincides. En el diseño y en el código se llama Afinidad. El resultado se calcula y se guarda solo en el dispositivo.
- **Hipocresía:** decides si se cumplieron promesas pasadas (Cumplida, A medias o No cumplida) y ves el veredicto con su fuente.
- **Barómetro:** repartes los 350 escaños, los ves en el hemiciclo y pruebas pactos de investidura. Es una simulación del jugador, no una encuesta: no carga sondeos, no puntúa y no guarda nada.

El juego no tiene cuentas, no recoge datos y no tiene botones de compartir. El diseño completo está en [`Docs/Diseno.md`](Docs/Diseno.md).

- **Unity:** 6000.6.0f1 (Unity 6.6), Built-in Render Pipeline, UI Toolkit
- **Plataformas:** Android, iOS y WebGL
- **Assets binarios:** Git LFS (ver `.gitattributes`)

## Primer arranque

1. Instala Git LFS (`git lfs install`) antes de clonar.
2. Abre la carpeta del repo desde Unity Hub con la 6000.6.0f1.
3. La primera vez, el script `ProjectSetup` del editor crea la escena `Assets/_Project/Scenes/Main.unity`, los seis `PartyDefinition`, el `PartyCatalog`, el `QuizConfig` y el `PanelSettings`, ajusta el Player (nombre y orientación vertical) e instala el paquete Test Framework. Puedes volver a lanzarlo desde el menú **Quiz 29N → Configurar proyecto**; nunca sobrescribe assets que ya existen.
4. Abre `Main.unity` y pulsa Play.
5. Haz commit de todo lo que genere Unity (`ProjectSettings/`, `Packages/packages-lock.json`, los assets de `Assets/_Project/Settings/`, la escena y todos los `.meta`).

## Tests

Los tests EditMode están en **Window → General → Test Runner → EditMode**. Sin abrir el Editor:

```bash
Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml
```

## Contenido

`Assets/StreamingAssets/content/` contiene **datos de prueba** ficticios, marcados con `[EJEMPLO]` e `isSample: true`; la página de Metodología avisa de que no son reales. Para regenerarlos ejecuta `python3 Tools/generate_sample_content.py`.

Hasta que existan los programas del 29N, los borradores reales están en `Docs/Propuestas/propuestas_borrador.json` (propuestas) y `Docs/Hipocresia/promesas_borrador.json` (promesas). Con `QuizConfig.previewDraftProposals` y `QuizConfig.previewDraftPromises`, el Editor los carga en lugar de los datos de prueba y cada ronda indica «BORRADOR». Las builds normales nunca los cargan: solo pasan a `StreamingAssets/content` después de la doble revisión. La única excepción es el app bundle de prueba con borradores (ver Google Play), que es solo para la prueba cerrada.

El contenido real se publica en un CDN y se configura en `QuizConfig.remoteContentBaseUrl`, así que añadir propuestas no requiere una nueva build.

La música del tema se genera con `python3 Tools/generate_theme_music.py` y los sonidos de los botones se sintetizan en código.

## Google Play

Todo se lanza desde el menú **Quiz 29N** del Editor:

- **Capturas para Google Play (teléfono):** todas las pantallas a 1080×1920 y el gráfico de funciones a 1024×500.
- **Capturas para Google Play (tablet):** todas las pantallas a 1440×2560, válidas para tablets de 7" y de 10".
- **Capturas para Google Play Games (PC):** todas las pantallas a 2560×1440, en vertical y centradas sobre el fondo del juego.
- **Compilar app bundle (Google Play):** genera `Builds/Android/QuizElectoral-<versión>-<código>.aab` (IL2CPP, ARM64) firmado con la clave de subida.
- **Compilar build Web (itch.io):** genera `Builds/Web/QuizElectoral-<versión>.zip`, listo para subir a itch.io con `index.html` en la raíz. Usa Brotli con descompresión de respaldo y un lienzo de 450×800. En itch.io marca «This file will be played in the browser», «Insertar en la página» a 450×800, «Compatible con dispositivos móviles» y «Botón de pantalla completa». También se lanza sin abrir el Editor con `-batchmode -executeMethod Quiz29N.Editor.WebBuild.BuildFromCommandLine`; añade `-drafts` para la versión con borradores.
- **Compilar build Web con borradores (itch.io, página restringida):** igual, con los borradores, solo para una página restringida o con contraseña.
- **Compilar app bundle de prueba con borradores (solo prueba cerrada):** igual, pero incluye los borradores de propuestas y promesas sin verificar, y cada ronda indica «BORRADOR». Genera `…-borradores.aab`. Nunca lo subas a producción.

Las capturas se guardan en `Screenshots/GooglePlay`, que no está en git. Usan el contenido que cargue `QuizConfig`, borradores incluidos, así que antes de publicarlas comprueba que el contenido esté verificado.

Para el app bundle, activa **Custom Keystore** en **Project Settings → Player → Android → Publishing Settings** y escribe las contraseñas del keystore y del alias. Unity no las guarda entre sesiones. Guarda el keystore fuera del repo, y sube el **Bundle Version Code** en cada versión nueva.
