# Quiz 29N: ¿De quién es la propuesta?

Juego para las elecciones generales del 29N: lees una propuesta real de un programa electoral, sin marca ni pista de origen, y adivinas qué partido la firma. Tiene cuatro modos: Clásico, Por tema, Afinidad e Hipocresía.

El diseño completo está en [`Docs/Diseno.md`](Docs/Diseno.md).

- **Unity:** 6000.6.0f1 (Unity 6.6), Built-in Render Pipeline, UI Toolkit
- **Plataformas:** Android, iOS y WebGL
- **Assets binarios:** Git LFS (ver `.gitattributes`)

## Primer arranque

1. Instala Git LFS (`git lfs install`) antes de clonar.
2. Abre la carpeta del repo desde Unity Hub con la 6000.6.0f1.
3. La primera vez, el script `ProjectSetup` del editor crea la escena `Assets/_Project/Scenes/Main.unity`, los seis `PartyDefinition`, el `PartyCatalog`, el `QuizConfig` y el `PanelSettings`, ajusta el Player (nombre y orientación vertical) e instala el paquete Test Framework. Puedes volver a lanzarlo desde el menú **Quiz 29N → Configurar proyecto**; nunca sobrescribe assets que ya existen.
4. Abre `Main.unity` y pulsa Play.
5. Haz commit de todo lo que genere Unity (`ProjectSettings/`, `Packages/packages-lock.json`, los assets de `Assets/_Project/Settings/`, la escena y todos los `.meta`).

## Contenido

`Assets/StreamingAssets/content/` contiene **datos de prueba** ficticios, marcados con `isSample: true` para que el juego muestre el aviso "DATOS DE PRUEBA". Para regenerarlos ejecuta `python3 Tools/generate_sample_content.py`.

El contenido real se publica en un CDN y se configura en `QuizConfig.remoteContentBaseUrl`, así que añadir propuestas no requiere una nueva build.
