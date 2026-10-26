# Quiz 29N: ¿De quién es la propuesta?

> Copia exportada el 2026-10-26 del doc de diseño original (https://claude.ai/artifact/E9jutWiTtWwFycd3z97AFF). Los mockups y el roadmap visual están embebidos en el doc original y aquí solo aparecen como marcadores.

## Concepto

El jugador lee una propuesta real de un programa electoral del 29N, sin marca ni pista de origen, y adivina qué partido la firma pulsando uno de seis botones con el color y el logo de cada partido. Tras responder se revela el partido y la fuente exacta (programa y página). Dos modos posteriores amplían el juego: Afinidad (elegir propuestas a ciegas y ver con qué partidos coincides) e Hipocresía (juzgar si se cumplieron promesas pasadas).

Objetivos:

- Que la gente lea propuestas concretas en lugar de siglas y caras.
- Mostrar qué partidos se parecen más de lo que parece (y cuáles menos).
- Ser escrupulosamente neutral: el juego no recomienda voto; Afinidad muestra coincidencias con propuestas concretas, no a quién votar.

Principios de neutralidad que condicionan todo el diseño:

1. Mismo número de propuestas por partido en el banco total. En Clásico y Por tema cada partida es aleatoria; en Afinidad cada pregunta incluye exactamente una opción por partido.
2. Mismo reparto por temas para todos los partidos.
3. Mismo estilo de redacción, longitud similar y ningún adjetivo valorativo añadido.
4. Cada propuesta enlaza a su fuente original verificable.
5. Ningún partido tiene posición privilegiada en pantalla (orden de botones aleatorio por sesión).

## Contexto electoral y partidos

Las generales son el domingo 29 de noviembre de 2026, con campaña del 13 al 27 de noviembre y jornada de reflexión el 28 ([El Español](https://www.elespanol.com/elecciones/generales/)). Las candidaturas se proclaman el 2 de noviembre y se publican en el BOE el 3.

| Partido | Nota para el juego |
| --- | --- |
| PP | Programa estatal único |
| PSOE | Programa estatal; listas conjuntas al Senado con el Frente Amplio (Senat de Progrés), irrelevante para el Congreso |
| VOX | Programa estatal único |
| Frente Amplio | Coalición de IU, Movimiento Sumar, Más Madrid y Comuns, con Ada Colau como candidata ([Diari de Tarragona](https://www.diaridetarragona.com/espana/273314/frente-amplio-concurriran-separado-catalunya-madrid.html)) |
| Podemos | Concurre por separado del Frente Amplio en casi todo el país ([Demócrata](https://www.democrata.es/politica/frente-amplio-propone-a-podemos-un-pacto-con-puestos-de-salida-prioritarios-en-madrid-y-cataluna/)) |
| SALF | Programa estatal único |

Matiz importante: Frente Amplio y Podemos van juntos en Canarias y la Comunitat Valenciana (allí liderado por Compromís). El juego usará solo los programas estatales de cada partido y lo dirá en la pantalla de créditos.

Abierto: los programas aún no están publicados; hay que confirmar fechas de publicación de cada uno.

## Mecánica de juego

Una partida de Clásico o Por tema son 12 propuestas aleatorias, sin repetir propuestas ya vistas en las últimas partidas del jugador.

Bucle de cada ronda:

1. Aparece la tarjeta con la propuesta y su tema (Vivienda, Economía, Sanidad…).
2. El jugador pulsa uno de los 6 botones de partido.
3. Revelación: el botón correcto se ilumina, el elegido se marca si falló, y la tarjeta se da la vuelta mostrando partido, extracto breve y "Programa, pág. N".
4. Botón "Siguiente" (sin avance automático, para dar tiempo a leer la fuente).

Modos:

|  Modo |  Reglas |  Fase |
| --- | --- | --- |
|  Clásico |  12 propuestas aleatorias, sin tiempo |  MVP |
|  Por tema |  12 propuestas de un solo tema elegido, sin tiempo |  MVP |
|  Afinidad |  Preguntas sobre temas clave que el jugador elija entre lo que proponen los partidos sin saber quien lo ha propuesto, al final se revela a qué partido pertenecían todas las propuestas seleccionadas en una lista y un gráfico hexagonal con puntuación numérica que indica a qué partidos eres más afín según tus respuestas |  v1.1 |
|  Hipocresía |  Promesas que hicieron los candidatos en el pasado, el jugador tiene que seleccionar si (la ha cumplido, no la ha cumplido, a medias). Al final se muestra los resultados de cada candidato |  v1.1 |

Puntuación: 100 por acierto, +20 por cada acierto seguido (racha, tope +100)

Pantalla final en Clásico y Por tema: aciertos totales, aciertos por partido y una matriz de confusión simple ("confundiste PSOE con Frente Amplio 2 veces"). Es el dato más interesante del juego y no favorece a nadie.

Propuestas compartidas: si dos o más partidos proponen lo mismo, en el MVP se excluyen. Más adelante pueden ser una ronda especial de selección múltiple.

Afinidad (v1.1): cada pregunta es un tema y muestra 18 propuestas a ciegas, 3 por partido, en orden aleatorio; el jugador elige la que prefiere o "ninguna". Al final se revela el partido de cada elección en una lista y un gráfico hexagonal (radar de 6 ejes, uno por partido) con la puntuación: +1 al partido de cada propuesta elegida, mostrado como % de preguntas. Se calcula solo en el dispositivo y nunca se envía (ver Legal).

Hipocresía (v1.1): se muestran 3 promesas pasada de cada candidato o partido y el jugador elige Cumplida, No cumplida o A medias; después se revela el veredicto con su fuente. Al final, aciertos del jugador y balance de promesas de cada candidato.

Hipocresía incluye también rondas de coherencia de voto: se muestra una promesa de un programa electoral anterior junto a una votación parlamentaria relacionada (Congreso, Senado o Parlamento Europeo), y el jugador elige Coherente (votó lo prometido), Incoherente (votó lo contrario) o A medias (abstención o voto dividido del grupo). La revelación enseña fecha, iniciativa votada, voto del grupo y enlace al registro oficial. Solo se usan votaciones de texto final o de totalidad, nunca enmiendas sueltas, porque sacadas de contexto inducen a error.

Riesgo de neutralidad en Hipocresía: los historiales no son comparables. PP, PSOE, Podemos y los socios del Frente Amplio han gobernado en el Estado; VOX en comunidades autónomas; SALF solo tiene la campaña europea de 2024. Decisión abierta: igualar el número de promesas por partido, limitar el modo a quienes han gobernado o medir solo el acierto del jugador sin mostrar balance por partido.

Con votaciones el desequilibrio cambia de forma: PP, PSOE, VOX y Podemos tienen voto propio en el Congreso esta legislatura; el Frente Amplio nunca ha votado como tal, así que se usan los votos de sus partidos dentro del grupo Sumar, indicándolo en la revelación; SALF no tiene escaños en el Congreso y solo puede evaluarse con sus votos en el Parlamento Europeo desde 2024. Decisión: desequilibrio aceptado; se explica en la página de metodología y en la revelación de cada ronda afectada.

## Pantallas y botones de partido

Flujo de pantallas: Inicio → Selección de modo (y tema) → Partida → Resumen final → Fuentes y créditos. En Afinidad la pantalla de juego muestra 6 tarjetas seleccionables en lugar de los botones de partido, y el resumen es la lista revelada más el gráfico hexagonal, con el nombre de cada partido en su eje (no solo el color). En Hipocresía los botones son Cumplida, No cumplida y A medias, en colores neutros.

Pantalla de partida, en vertical (móvil primero):

- Arriba: progreso (7/12), puntuación y racha.
- Centro: tarjeta de propuesta con chip de tema; texto de 120 a 220 caracteres, nunca más de 5 líneas.
- Abajo: rejilla de botones 2 columnas × 3 filas, cada botón con logo a la izquierda y nombre del partido en texto. En horizontal o web: 3 × 2.

Reglas de los botones:

- Fondo del color de marca, logo oficial sin modificar y nombre siempre en texto: el color nunca es la única pista.
- Daltonismo: el rojo del PSOE y el verde de VOX son indistinguibles con deuteranopia, por eso logo (sombreado) + nombre son obligatorios. Probar con un simulador de daltonismo.
- Contraste de texto mínimo 4,5:1 (WCAG AA); si el color de marca no lo permite, texto blanco con sombra o borde.
- Mismo tamaño, tipografía y animación para los seis.
- Orden aleatorio al iniciar la sesión y fijo durante toda la partida, para evitar sesgo de posición sin confundir al jugador.
- Feedback: acierto con borde verde y pulso; fallo con sacudida del botón elegido y resalte del correcto. Iconos ✓/✗ además del color.

| Partido | Color de referencia | Estado |
| --- | --- | --- |
| PP | Azul (aprox. #1D84CE) | Verificar con manual de marca |
| PSOE | Rojo (aprox. #E30613) | Verificar con manual de marca |
| VOX | Verde (aprox. #63BE21) | Verificar con manual de marca |
| Podemos | Morado (aprox. #6B2D6F) | Verificar con manual de marca |
| Frente Amplio | Bermellón #F03C00 con lima #CAE776 (rosado #F4ADA1 como tono secundario) | Extraído del CSS de frenteamplio.info (26 oct). Texto blanco sobre #F03C00 no llega a AA (3,7:1): usar texto #18181B o texto grande en negrita |
| SALF | Marrón #785A46 (botones), con verde casi negro #0D1B0B como principal | Extraído del CSS de seacabolafiesta.com (26 oct). Texto blanco sobre #785A46 cumple AA |

Los hex son aproximados; los definitivos salen del kit de prensa de cada partido y se guardan como datos, no en el código.

### Estilo visual

Estética inspirada en el canal [Veletapolitica](https://www.youtube.com/@veletapolitica): fondo azul noche con rayos, titulares en mayúsculas condensadas con una palabra en amarillo, tarjetas crema con contorno grueso y cintas rojas para etiquetas y acciones. Se toma el estilo, no su logo, su mascota ni su nombre, y no se dibujan caricaturas de políticos reales.

| Uso | Color |
| --- | --- |
| Fondo | Azul noche #1E2A44, rayos #26345A |
| Titulares y destacados | Amarillo mostaza #F4C430 |
| Cintas, etiquetas y botón de acción | Rojo cartel #D7362B |
| Tarjetas | Crema #F4ECD8 |
| Contornos | Tinta #14171F, 2,5–3 px |

Tipografía: display condensada en mayúsculas para titulares y botones (Bebas Neue o Anton, ambas con licencia OFL) y una sans legible para el texto de las propuestas. Colores aproximados a partir de las miniaturas del canal.

### Mockups

> *[Contenido embebido en el doc original: mockups · pantalla principal, Clásico y Por tema]*

La pantalla principal da acceso directo a los cuatro modos y destaca el botón de información legal. En Clásico, cada botón de partido lleva color, logo y nombre.

> *[Contenido embebido en el doc original: mockups · Afinidad e Hipocresía]*

Afinidad usa tarjetas a ciegas y termina en el gráfico hexagonal; Hipocresía usa botones de veredicto neutros, sin colores de partido.

## Contenido: de programa a propuesta a ciegas

Objetivo del banco inicial: 8 temas × 5 propuestas × 6 partidos = 240 propuestas. Si un partido no tiene propuesta clara en un tema, ese tema queda con menos para todos (se iguala por abajo).

Temas: Vivienda, Economía e impuestos, Empleo, Sanidad, Educación, Inmigración, Modelo territorial, Medio ambiente y energía.

Proceso por propuesta:

1. Descargar el PDF oficial del programa desde la web del partido y guardar copia con fecha (los PDFs cambian).
2. Extraer candidatas por tema. Se puede usar un LLM para preseleccionar, nunca para redactar la versión final sin revisión.
3. Redactar la versión a ciegas siguiendo las reglas de abajo.
4. Segunda revisión por otra persona, idealmente de sensibilidad política distinta, que compara con el original.
5. Registrar fuente: URL, página y extracto literal corto.
6. Publicar solo propuestas con estado "verificada".

Reglas de redacción a ciegas:

- Fiel al contenido: se puede resumir, no reinterpretar. Cifras y plazos del original se mantienen.
- Quitar nombres de partido, líderes, eslóganes y autorreferencias ("nuestro proyecto", "el Gobierno de Pedro Sánchez ha…").
- Quitar menciones a rivales que delaten el origen ("derogaremos la ley X del PSOE" pasa a "derogar la ley X").
- Formato común: infinitivo y tercera persona neutra ("Crear…", "Bajar…").
- Sin adjetivos valorativos que no estén en el original.
- Si al quitar las pistas la propuesta pierde su sentido, se descarta.

Dificultad: cada propuesta se etiqueta 1–3 por los redactores y luego se recalibra con el porcentaje real de aciertos de los jugadores.

Afinidad reutiliza el mismo banco: cada pregunta toma una propuesta verificada de cada partido dentro del mismo tema, con longitudes parecidas para que ninguna destaque.

Hipocresía necesita un banco aparte de promesas pasadas, con el mismo proceso de doble revisión: texto de la promesa, fecha y fuente original, veredicto (Cumplida, No cumplida, A medias) y fuente del veredicto (verificadores externos o metodología propia publicada). Ninguna promesa se publica sin las dos fuentes. Para las rondas de voto, la fuente del veredicto es el registro oficial de votaciones (datos abiertos del Congreso y del Senado, actas del Parlamento Europeo) y la promesa debe venir del programa de las elecciones anteriores a esa votación.

## Modelo de datos

Partidos como ScriptableObject (cambian poco y llevan assets); propuestas como JSON remoto (cambian a diario durante la campaña y no deben requerir nueva build).

`PartyDefinition` (ScriptableObject):

| Campo | Tipo | Nota |
| --- | --- | --- |
| id | string | "pp", "psoe", "vox", "fa", "podemos", "salf" |
| displayName | string | Nombre en el botón |
| brandColor | Color | Fondo del botón |
| textColor | Color | Garantiza contraste AA |
| logo | Sprite | Del kit de prensa oficial |
| programUrl | string | Enlace al PDF oficial |

`Proposal` (JSON, deserializado a clase C#):

| Campo | Tipo | Nota |
| --- | --- | --- |
| id | string | Estable, p. ej. "viv-pp-03" |
| partyId | string | Respuesta correcta |
| topic | string | Uno de los 8 temas |
| blindText | string | Texto mostrado, 120–220 caracteres |
| sourceExcerpt | string | Extracto literal corto para la revelación |
| sourceUrl, sourcePage | string, int | Fuente verificable |
| difficulty | int | 1–3 |
| status | string | draft, reviewed, verified |
| contentVersion | int | Para invalidar caché |

```json
{
  "id": "viv-xx-01",
  "partyId": "xx",
  "topic": "vivienda",
  "blindText": "Texto de ejemplo de una propuesta redactada a ciegas.",
  "sourceExcerpt": "Extracto literal corto",
  "sourceUrl": "https://…",
  "sourcePage": 42,
  "difficulty": 2,
  "status": "verified",
  "contentVersion": 3
}
```

`AffinityQuestion` (JSON): id, topic, prompt (la pregunta del tema) y `proposalIds` con exactamente 6 ids, uno por partido.

`PastPromise` (JSON):

| Campo | Tipo | Nota |
| --- | --- | --- |
| id | string | Estable |
| partyId, candidate | string | Candidato opcional |
| text | string | Promesa redactada |
| madeOn, sourceUrl | string | Fecha y fuente de la promesa |
| verdict | string | fulfilled, broken, partial |
| verdictSourceUrl | string | Fuente del veredicto |
| status | string | draft, reviewed, verified |
| kind | string | promise (cumplimiento) o vote (coherencia de voto) |
| chamber, voteDate, initiative | string | Solo si kind = vote: cámara, fecha e iniciativa votada |
| groupVote, voteUrl | string | Voto del grupo (sí, no, abstención, dividido) y enlace al registro oficial |

Estado local del jugador (PlayerPrefs o un JSON en `persistentDataPath`): ids vistos recientemente, mejores puntuaciones por modo, ajustes y el último resultado de Afinidad. Nada identificable, y nada de Afinidad sale del dispositivo.

## Arquitectura en Unity

Unity 6, con Android e iOS como plataformas objetivo desde el lanzamiento. Una sola base de código y el mismo JSON de contenido para las tres: el enlace web sirve para compartir en redes y las apps para quien juegue a diario. Como el contenido es remoto, las apps se pueden enviar a revisión antes de tener todas las propuestas.

| Plataforma | Distribución | Puntos clave |
| --- | --- | --- |
| Android | Google Play (AAB) | Target API exigido por Google Play en 2026; beta en pista de prueba interna; revisar la política de contenido electoral |
| iOS | App Store | Build en Mac con Xcode; cuenta Apple Developer; beta con TestFlight; ficha de privacidad "sin datos recogidos"; riesgo de rechazo por funcionalidad mínima, mitigado con los 4 modos de juego |

Ajustes específicos de móvil:

- Orientación vertical bloqueada en móvil; la web admite ambas.
- Safe area para notch e isla dinámica aplicada al contenedor raíz de UI Toolkit.
- Vibración corta al acertar o fallar (desactivable en ajustes).
- Compartir resultado con la hoja nativa de Android/iOS (plugin de share nativo); en web, copiar enlace.
- Enlaces a la fuente con `Application.OpenURL`, que abre el navegador del sistema.
- Caché del JSON en `persistentDataPath` para jugar sin conexión.

| Pieza | Decisión | Motivo |
| --- | --- | --- |
| UI | UI Toolkit (UXML + USS) | Botones generados desde datos, color aplicado por código, layout responsive vertical/horizontal |
| Texto | Fuente con glifos de castellano y catalán | Acentos, ñ, ç, l·l |
| Logos | PNG @2x desde SVG oficial, o paquete Vector Graphics | Nitidez en cualquier resolución |
| Contenido | JSON en CDN (Azure Blob, GitHub Pages…) leído con UnityWebRequest | Añadir propuestas sin nueva build |
| Fallback | Copia del JSON en StreamingAssets | Funciona offline o si cae el CDN |
| Estadísticas | Opcional: ASP.NET Core minimal API o Unity Gaming Services | % de acierto por propuesta, anónimo |
| Idiomas | Paquete Localization para la UI (ES) | Las propuestas solo en castellano en v1: traducirlas duplica la verificación |

Scripts principales:

- `ContentService`: descarga, valida y cachea los JSON; filtra por `status = verified`.
- `QuizSession`: arma la partida de Clásico o Por tema (12 aleatorias), puntuación, racha y matriz de confusión.
- `AffinitySession`: monta las preguntas con una propuesta por partido y cuenta las elecciones en local.
- `HexRadarChart`: gráfico hexagonal de 6 ejes en UI Toolkit (dibujado con `generateVisualContent` / Painter2D).
- `PromiseSession`: rondas de Hipocresía con veredicto y fuente.
- `PartyButtonView`: un botón genérico configurado con un `PartyDefinition`.
- `RevealCard`: animación de volteo, extracto y enlace a la fuente (`Application.OpenURL`).
- `ResultsScreen`: resumen por modo y tarjeta para compartir.
- `PartyOrderShuffler`: orden de botones aleatorio por sesión.

- Decisión (26 oct): el juego tiene sintonía propia, original y generada por código (`Tools/generate_theme_music.py`, en `Resources/Audio/Music`). El motivo hace la pregunta del juego («¿De quién es la propuesta?»), se queda en el aire y se resuelve en un arpegio do-mi-sol. Hay cuatro piezas, y cada pantalla pide la suya (`MusicCue`):
  - Al abrir la app suena el tema completo una vez y después el bucle de menú, más bajo, en inicio, elección de tema e información.
  - Al empezar una partida suena la ráfaga corta y la partida va en silencio, para leer tranquilo.
  - El resumen de Clásico, Por tema e Hipocresía tiene una fanfarria que es la misma con cualquier puntuación.
  - El resumen de Afinidad no tiene música: una fanfarria sobre el partido más afín podría sonar a celebrarlo.
  - La música se desactiva con el interruptor «Música», que se guarda solo en el dispositivo. En WebGL el navegador no deja sonar nada hasta el primer toque.

## Legal, marcas y neutralidad

Puntos a validar con un abogado antes de publicar (esto es orientación, no asesoramiento legal):

- Logos y colores: son marcas registradas. Usarlos solo para identificar al partido, sin alterarlos, desde el kit de prensa oficial, con un aviso visible de "juego independiente, sin afiliación con ningún partido". Valorar escribir a cada partido para pedir permiso; si alguno lo niega, debe quedar fuera el logo de todos para no romper la igualdad.
- Textos de los programas: extractos breves con cita de la fuente (derecho de cita); nunca el programa completo dentro del juego.
- Sondeos: la LOREG prohíbe difundir encuestas electorales en los 5 días previos a la votación. Las estadísticas agregadas del juego no deben presentarse como intención de voto; durante esos días no publicar ningún ranking ni dato agregado por partido. Los resultados de Afinidad nunca se agregan ni se publican, en ninguna fecha: funcionarían como una encuesta de intención de voto. Hipocresía: calificar como incumplida la promesa de un candidato concreto exige fuente sólida y metodología publicada, y el veredicto siempre enlaza a su fuente.
- Jornada de reflexión (28 de noviembre): el juego puede seguir online, pero sin campañas de difusión ese día.
- Datos personales: sin cuentas ni datos identificables. Las opiniones políticas son categoría especial en el RGPD; por eso el resultado de Afinidad se calcula y guarda solo en el dispositivo, nunca se envía, y las estadísticas solo guardan aciertos por propuesta de Clásico y Por tema. En la pantalla principal debe de haber un botón de información legal que deje claro a los jugadores que no se recopilan datos del uso de la aplicación y que las estadísticas mostradas no quedan registradas.
- Tiendas: revisar las políticas de Apple y Google sobre contenido político antes de enviar las builds móviles.

Garantías de neutralidad visibles para el jugador:

- Página de metodología: cómo se eligen y redactan las propuestas y cuántas hay por partido.
- Botón "Reportar propuesta" en cada revelación (texto infiel, fuente errónea).
- Registro público de correcciones con fecha.

## Roadmap hasta el 29N

> *[Contenido embebido en el doc original: roadmap hasta el 29N · 8 hitos]*

El prototipo se construye esta semana con propuestas de ejemplo, y el contenido real entra en cuanto cada partido publica su programa. Las apps de Android e iOS se envían a revisión pronto, sin esperar al contenido, porque las propuestas se descargan del servidor. Si algún programa llega tarde, se lanza igualmente con los partidos disponibles solo si todos tienen el mismo número de propuestas; si no, se espera.

- [ ] Prototipo Unity: pantalla de partida con 6 botones y datos de prueba
- [ ] Conseguir logos y colores oficiales de los 6 kits de prensa
- [ ] Plantilla de redacción a ciegas y hoja de revisión
- [ ] Cuentas de Google Play Console y Apple Developer activas, fichas de tienda y capturas
- [ ] Builds Android e iOS enviadas a revisión antes del 5 de noviembre, con contenido remoto
- [ ] Beta en TestFlight y pista de prueba interna de Google Play
- [ ] Banco mínimo de lanzamiento: 10 propuestas verificadas por partido
- [ ] Revisión legal de logos, avisos y estadísticas
- [ ] Build WebGL publicada y probada en navegadores móviles
- [ ] Desactivar datos agregados del 24 al 28 de noviembre

