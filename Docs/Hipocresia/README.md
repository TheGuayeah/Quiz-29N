# Borrador de promesas reales para Hipocresía

`promesas_borrador.json` reúne candidatas sacadas de los programas de las generales de 2023 y de declaraciones públicas con hemeroteca verificable (`sourceType: statement`). Las reglas de las declaraciones están en `Docs/Diseno.md`. Todas están en `status: draft`. Nada de este archivo entra en el juego hasta que pase la doble revisión de `Docs/Diseno.md`. Al aprobarse, cada promesa se copia a `Assets/StreamingAssets/content/promises.json` sin los campos de revisión (`programPage`, `excerpt`, `review`) y con `status: verified`.

**Probarlas en el juego.** Con `QuizConfig.previewDraftPromises` activado (lo está ahora), el Editor de Unity juega Hipocresía con este borrador en lugar de `promises.json`. Acepta las entradas sin verificar y las que aún no tienen alguna fuente, y avisa en la consola. Cada ronda indica que es un borrador. Las builds lo ignoran siempre. Desactívalo para volver a los datos de ejemplo.

Las promesas salen del texto de los programas oficiales. Los veredictos de las rondas de voto proceden de crónicas de prensa y aún hay que enlazarlos al registro oficial de votaciones del Congreso (`voteUrl`). Cada entrada tiene un campo `review` que dice qué falta comprobar. Las «a medias» llevan además `verdictNote`, la aclaración que se ve bajo el veredicto (qué se cumplió y qué no); es provisional, como el veredicto.

## Balance actual

| Partido | Programa | Declaraciones | Total | Cumplidas | A medias | No cumplidas | Honestidad provisional |
| --- | --- | --- | --- | --- | --- | --- | --- |
| PP | 3 | 3 | 6 | 4 | 1 | 1 | 75 % |
| PSOE | 3 | 3 | 6 | 3 | 1 | 2 | 58 % |
| VOX | 3 | 3 | 6 | 4 | 0 | 2 | 67 % |
| Frente Amplio | 2 | 3 | 5 | 2 | 0 | 3 | 40 % |
| Podemos | 2 | 3 | 5 | 4 | 1 | 0 | 90 % |
| SALF | 0 | 3 | 3 | 1 | 1 | 1 | 50 % |

«Cumplidas» incluye los votos coherentes y «No cumplidas» los incoherentes. La honestidad se calcula como en el juego (las «a medias» cuentan la mitad), sobre todo el banco y con veredictos provisionales.

- **Declaraciones iguales.** Todos los partidos tienen 3. Las terceras de PSOE y Frente Amplio son cumplidas: Sánchez, en la investidura del 15-11-2023, «vamos a seguir revalorizando las pensiones conforme al IPC» (cita de la transcripción oficial de La Moncloa), y Díaz, el 26-11-2024, que el SMI de 2025 subiría al menos como el IPC (el Real Decreto 87/2025 lo subió un 4,41 %, con una inflación media del 2,8 %).
- **Sigue habiendo sesgo.** Frente Amplio acumula incumplimientos (sobre todo, la jornada de 37,5 horas y sus derivadas) y Podemos no tiene ninguno. Se ha buscado a fondo un incumplimiento de Podemos y no hay ninguno comprobable: anunció el voto y votó así en el subsidio, el decreto antiapagones, los decretos de vivienda de octubre de 2026 y el decreto fiscal por la guerra de Irán (abstención); en el embargo de armas a Israel criticó el decreto, pero no llegó a anunciar un no; en la senda de déficit de 2024 solo amenazó de forma condicional; y su postura de julio de 2025 fue votar lo que considerara positivo. Antes de publicar, el equipo tiene que decidir: quitar alguna cumplida de Podemos y alguna no cumplida del Frente Amplio, o aceptar el desequilibrio y explicarlo en la nota del gráfico.

Las declaraciones llevan `quote`, la cita literal. Cuando pone «PENDIENTE», la prensa solo da la paráfrasis y hay que sacar la frase del registro original (vídeo, Diario de Sesiones o nota del partido) antes de verificar.

## Huecos y riesgos de neutralidad

- **Declaraciones.** Cada una lleva autor (`candidate`), fecha y cita literal o registro original. Se han añadido incumplimientos de la oposición para compensar el sesgo de quien gobierna: el voto de PP y VOX a la reforma que beneficiaba a presos de ETA (luego lo llamaron error), la exigencia de VOX de entrar en el Gobierno en 2023, la negativa del PP a negociar con Junts, la de Podemos a integrarse en el Frente Amplio y los audios que Alvise no ha publicado.
- **SALF.** No publicó programa ni en 2023 (no existía) ni en las europeas de 2024: se presentó como agrupación de electores, y el único PDF de su web en esa campaña es el protocolo de recogida de firmas. Solo puede tener declaraciones: el sorteo del sueldo de eurodiputado y presentarse a las generales. La mayoría de sus otras propuestas (megacárcel, referéndum sobre la UE) no dependen de un eurodiputado y no sirven.
- **Europeas de 2024.** Ya están localizados los programas de PP, PSOE, VOX, Sumar y Podemos, pero aún no hay candidatas. Las rondas de voto del Parlamento Europeo necesitan el voto de cada delegación española, no el del grupo europeo. Un punto de partida es HowTheyVote.eu, que hay que contrastar con las actas del Parlamento.
- **Sesgo de veredictos.** Solo quien ha gobernado (PSOE y los partidos de Sumar) tiene rondas de promesa cumplida o no. Los demás solo tienen rondas de voto, que casi siempre salen coherentes. Si no se compensa, el gráfico de honestidad castigará a los partidos de gobierno por haber gobernado. Hay que buscar votos incoherentes en todos los partidos, igualar el número de rondas de promesa y de voto por partido o revisar la decisión del gráfico.
- **Votaciones repetidas.** La toma en consideración de la ley nuclear del PP (17 de junio de 2025) sirve para cinco partidos. Conviene usarla para uno o dos, o impedir que salga más de una vez por partida.
- **Promesa compartida.** El Frente Amplio y Podemos comparten el programa de Sumar de 2023, así que la jornada de 37,5 horas aparece dos veces, como promesa y como voto.

## Candidatas descartadas por ahora

- **PP, «Derogaremos la ley de vivienda» (p. 34).** Solo se ha encontrado una proposición no de ley, que no es votación de texto final ni de totalidad.
- **VOX, «Derogaremos la Ley de Memoria Democrática» (p. 17).** No hay votación estatal. Las leyes de concordia autonómicas quedan fuera porque el juego no usa programas autonómicos.

## Programas usados

Son los enlaces de cada `PartyDefinition` (`program2023Url`, `europeanProgramUrl`). Las páginas citadas son las del PDF, no la numeración impresa.
