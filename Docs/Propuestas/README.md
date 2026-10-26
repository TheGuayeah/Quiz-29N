# Borrador de propuestas reales

`propuestas_borrador.json` es un `ProposalBank` con 144 propuestas reales redactadas a ciegas para Clásico, Por tema y Afinidad: 3 por partido y tema, 6 partidos × 8 temas. **Todas están en `status: draft`**: no han pasado la doble revisión y no van a `StreamingAssets` hasta que la pasen.

Mientras no haya programas del 29N, salen de los últimos programas publicados:

| Partido | Programa | Fuente (`sourceUrl`) |
|---|---|---|
| PP | Generales 2023 | `program2023Url` del asset `pp` |
| PSOE | Generales 2023 | `program2023Url` del asset `psoe` |
| VOX | Generales 2023 | `program2023Url` del asset `vox`: copia del Web Archive (marzo de 2025), porque VOX retiró el PDF de su web. Es idéntica byte a byte a la que se usó para las citas |
| Frente Amplio | Europeas 2024 (Sumar) | `europeanProgramUrl` del asset `fa` |
| Podemos | Europeas 2024 | `europeanProgramUrl` del asset `podemos` |
| SALF | Declaraciones públicas (2024-2026) | Publicación original en el canal oficial de Telegram de Alvise Pérez (`https://t.me/Alviseperez/<id>`). No ha publicado programa general ni europeo. Revisado también en el Web Archive (26 oct): en 2024 su web solo tenía el protocolo de recogida de firmas para las europeas. Lo único archivado son documentos autonómicos de 2026: los contratos electorales de [Aragón](https://web.archive.org/web/20260123195857/https://www.seacabolafiesta.com/images/Contrato%20Electoral%20Aragon%20SALF%202026.pdf) y de [Castilla y León](https://web.archive.org/web/20260228195438/https://www.seacabolafiesta.com/images/Contrato_Electoral_SALF_CyL_2026.pdf), y una página de programa para Andalucía |

- **Frente Amplio y Podemos** compartieron programa en 2023 (Sumar). Para que no aparezca el mismo texto con dos respuestas, cada uno usa su propio programa europeo de 2024.
- **SALF juega con declaraciones públicas** (`sourceType: statement`), porque no tiene programa estatal ni europeo y el diseño excluye los autonómicos (decisión del 26 oct en `Docs/Diseno.md`). Son medidas concretas que Alvise Pérez publicó en su canal oficial de Telegram, con `candidate`, `madeOn` (fecha de la publicación) y el enlace a la publicación. Al revelar se muestra «Declaración pública · autor · fecha» en lugar del programa y la página. Cuando SALF publique programa para el 29N, sus propuestas salen de él como las de los demás.

## Campos

- `blindText`: reescritura a ciegas de 120–220 caracteres, en infinitivo, sin nombres, eslóganes ni pistas y sin adjetivos que no estén en el original.
- `sourceExcerpt`: cita literal del programa, tal como sale del PDF, o de la publicación, en las declaraciones (mayúsculas, erratas y comillas incluidas). `[…]` une dos fragmentos de la misma página y `…` marca un corte a mitad de frase.
- `sourcePage`: página del PDF, empezando en 1. Puede no coincidir con el número impreso en la página. Las declaraciones no la llevan: usan `sourceType: statement`, `candidate` y `madeOn` (aaaa-mm-dd).
- `difficulty`: 1 (fácil) a 3 (difícil), estimada a mano. Se recalibrará con los aciertos reales.

Antes de escribir el JSON, un script comprobó que cada extracto está literalmente en la página indicada del texto extraído del PDF (sin contar espacios, guiones de corte de línea ni comillas), o en el texto de la publicación de Telegram para las declaraciones, y que cada `blindText` mide 120–220 caracteres.

## Sesgos conocidos (revisarlos en la doble revisión)

- **Ámbito europeo.** Frente Amplio y Podemos vienen de programas europeos, así que muchas medidas son europeas. Cuando el ámbito era solo el instrumento ("impulsar una directiva que…"), el texto a ciegas lo omite y deja el fondo de la medida. Cuando es el fondo de la medida (cuotas de reubicación, lenguas oficiales de la UE, fondos de cohesión, Comité de las Regiones…), se mantiene. Siguen mencionando la UE o Europa 6 textos de FA, 4 de Podemos, 2 del PP, 1 del PSOE y 1 de VOX, y eso puede delatarlos.
- **Gobierno frente a oposición.** Las fórmulas del tipo "seguiremos…" o "continuaremos…" (partidos de gobierno) se reescriben como medidas nuevas para que no delaten al partido.
- **Parecidos entre partidos.** Hay medidas parecidas a propósito (salud bucodental: VOX y Podemos; financiación autonómica: PP y PSOE; vida útil de las nucleares: PP y VOX). Son buenas preguntas difíciles, pero hay que revisar que el texto a ciegas no exagere ni suavice ninguna de las dos.
- **Declaraciones de SALF.** Un mensaje de redes no es un programa: el tono original es mucho más duro que el de los programas, y el texto a ciegas solo deja la medida. Puntos para la revisión:
  - `ter-salf-01` interpreta «Un español, un voto» como que todos los votos valgan lo mismo en cualquier provincia; la publicación no lo desarrolla.
  - Varias medidas se dijeron en campañas autonómicas de 2026 (`ter-salf-02` Andalucía, `ter-salf-03` Aragón, `inm-salf-02` Castilla y León). Son declaraciones del líder nacional, no programas autonómicos, pero `ter-salf-02` nombra Andalucía y eso da una pista.
  - Las tres de sanidad salen de la misma publicación (agosto de 2024) y tratan de la gestión de la pandemia, porque SALF no ha concretado otras medidas sanitarias. Pueden resultar fáciles de identificar.
  - En empleo hay poco material: `emp-salf-02` es una petición en el Parlamento Europeo y `emp-salf-03` se refiere a los cargos políticos.

## Cómo probarlo

En `Assets/_Project/Settings/QuizConfig.asset`, activa **Pruebas (solo Editor) → previewDraftProposals**. El Editor (nunca una build) carga este archivo en lugar de `proposals.json`, avisa en el banner de inicio y marca cada ronda como BORRADOR.

## Para publicar

1. Doble revisión de cada propuesta: la cita y la página contra el PDF; que el texto a ciegas sea fiel, neutral y no delate al partido.
2. Cambiar `status` a `verified` solo en las que pasen las dos revisiones.
3. Sustituirlas por las de los programas del 29N cuando se publiquen. La campaña va del 13 al 27 de noviembre.
