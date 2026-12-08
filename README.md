# Arkanoid – Joviat 26/27

Pràctica: completar el joc Arkanoid treballat a classe (fork de
[donkikochan/Arkanoid_Joviat_26_27](https://github.com/donkikochan/Arkanoid_Joviat_26_27)).

- **Unity:** 6000.3.25f1 (Universal 2D)
- **Escenes:** `Assets/Scenes/MainMenu.unity` (escena inicial) i `Assets/Scenes/GameScene.unity`
- **Vídeo de demostració:** _(afegir l'enllaç de YouTube)_

> Per jugar des de l'editor, obre `MainMenu` i prem Play. Si l'escena `MainMenu` no existeix,
> l'script d'editor `MainMenuSceneBuilder` la crea automàticament en compilar
> (també es pot fer des del menú **Arkanoid > Crear escena MainMenu**), i la posa la primera al Build Profiles.

## Controls

| Tecla | Acció |
|---|---|
| `A` / `D` o `←` / `→` | Moure la pala |
| `Espai` | Llançar la pilota (a l'inici i després de perdre una vida) |
| `Espai` / `Enter` | Continuar al panell de nivell superat · tornar al menú des del Game Over · començar partida al menú |

### Dreceres de prova (només a l'editor o en una *development build*)

Útils per gravar el vídeo de demostració (`DebugCheats.cs`):

| Tecla | Acció |
|---|---|
| `1` / `2` / `3` / `4` | Deixa caure damunt la pala: multibola / vida extra / pala ampliada / pilota perforant |
| `N` | Destrueix tots els bricks (completa el nivell) |

## Menú principal i rècord

- El menú mostra el **rècord** i els botons **Jugar** i **Sortir**.
- El rècord es guarda a `PlayerPrefs` (clau `Arkanoid.BestScore`) en el moment en què se supera,
  de manera que es conserva encara que es tanqui el joc.
- **Jugar** comença sempre una partida nova: 0 punts, 3 vides i nivell 1 (`GameSession.StartNewGame`).
- Durant la partida, el marcador de dalt a la dreta mostra el rècord actual; al Game Over s'indica si s'ha fet un nou rècord.

## Puntuació

Les regles són a `ScoreRules.cs`:

| Acció | Punts |
|---|---|
| Impacte en un brick resistent que **no** es trenca | 10 |
| Destruir un brick | 50 × resistència × nivell |
| Recollir un power-up | 25 |
| Completar un nivell | 500 × nivell |

Exemples: al nivell 1 un brick d'1 impacte dona 50 punts i un de 3 impactes 150 (+10 +10 dels dos impactes previs);
al nivell 3 el mateix brick de 3 impactes dona 450.
Un brick destruït per la pilota perforant dona els punts de destrucció complets (sense punts d'impacte).
Cada brick només pot puntuar la seva destrucció una vegada (`Brick.broken`), encara que dues pilotes el toquin en el mateix frame.

## Pilota

- En començar el nivell i després de perdre una vida, la pilota es col·loca al centre i surt **cap avall**
  amb una inclinació aleatòria d'entre 8° i 18° respecte de la vertical (cap a l'esquerra o la dreta).
- La velocitat és **constant** (7 u/s al nivell 1, +0,4 u/s per nivell, màxim 10 u/s): es reaplica a cada pas de física, així no hi ha canvis de velocitat descontrolats.
- **Rebot amb la pala:** es parteix del rebot físic i s'hi suma
  - 1,5° per cada unitat/segon de velocitat de la pala en el moment de l'impacte (la pala va a 10 u/s → fins a ±15°),
  - fins a ±15° segons si toca a prop de l'extrem de la pala.
  L'angle final es limita a ±60° respecte de la vertical.
- Mai no es permet una trajectòria de menys de 20° respecte de l'horitzontal (evita pilotes gairebé horitzontals).

## Bricks

| Tipus | Resistència | Color |
|---|---|---|
| Fràgil | 1 impacte | blau cel |
| Resistent | 2 impactes | taronja |
| Molt resistent | 3 impactes | lila |

Quan un brick resistent rep un impacte, el color s'enfosqueix i hi apareixen **esquerdes** (sprite generat per codi a `CrackSprites.cs`);
amb el segon impacte d'un brick de 3, les esquerdes augmenten.

## Power-ups

Quan es destrueix un brick hi ha un **20 %** de probabilitat que caigui un power-up (pesos: multibola 3, vida 1, pala 3, perforant 3).
Es recullen tocant-los amb la pala; si cauen a la DeathZone desapareixen sense aplicar l'efecte.

| Lletra / color | Power-up | Efecte | Durada | Si es torna a recollir |
|---|---|---|---|---|
| **M** blau | Multibola | Afegeix 2 pilotes que surten en angles de ±30° des d'una pilota en joc. Màxim 6 pilotes. Només es perd vida quan cau l'última. | Fins que cauen | Afegeix 2 pilotes més (fins al màxim) |
| **+1** verd | Vida extra | +1 vida, el marcador s'actualitza | Immediat | Una vida més cada vegada |
| **W** groc | Pala ampliada | La pala (i el seu col·lisionador) passa a fer 1,5× d'amplada | 10 s | El temporitzador torna a 10 s (no s'acumula la mida) |
| **P** vermell | Pilota perforant | Les pilotes travessen i destrueixen els bricks sense rebotar-hi; continuen rebotant amb la pala i les parets. La pilota es torna vermella. | 8 s | El temporitzador torna a 8 s |

Els efectes temporals actius i el temps que els queda es mostren a dalt a la dreta.
En perdre una vida o completar el nivell, els efectes temporals s'acaben i la pala torna a la mida original.

## Nivells i dificultat

- En destruir tots els bricks apareix el panell **Nivell superat** amb el bonus; amb el botó o `Espai` es passa al següent.
- Es conserven punts i vides entre nivells (`GameSession`).
- La dificultat augmenta a cada nivell:
  - **Més bricks:** 4 files al nivell 1, una més per nivell, fins a 7 (9 columnes).
  - **Més resistents:** probabilitat de bricks de 2 impactes = 15 % + 8 % per nivell; de 3 impactes = 8 % per nivell a partir del nivell 2 (cada tipus amb un màxim del 40 %). Les files superiors tenen més probabilitat de ser resistents.
  - La pilota va una mica més ràpida.
- Quan s'acaba el nivell o la partida s'aturen totes les pilotes, s'eliminen les pilotes extra i els power-ups que estaven caient.
- Sense vides: panell **Game Over** amb la puntuació i el rècord, i botó **Menú** per tornar al menú principal.

## Sons

Els efectes es generen per codi a `AudioManager.cs` (ones quadrada/triangular/soroll, estil arcade) amb volums equilibrats:
rebot amb la pala, rebot a les parets, impacte en brick, brick destruït, llançament, power-up, vida extra, vida perduda,
nivell superat, game over i clic de botó. Per fer servir un so propi, posa un clip a `Assets/Resources/Sounds/` amb el nom del so
(p. ex. `BrickBreak.wav`) i substituirà el generat.

## Organització del codi

| Script | Responsabilitat |
|---|---|
| `GameSession` | Estat entre escenes (punts, vides, nivell) i rècord persistent |
| `ScoreRules` | Regles de puntuació |
| `GameManager` | Flux d'una partida a l'escena: llançament, pèrdua de pilotes, final de nivell/partida, marcador |
| `Ball` | Moviment, sortida i rebot de la pilota; llista de pilotes actives |
| `Player` | Moviment de la pala, velocitat i amplada |
| `Brick` / `CrackSprites` | Resistència, dany visual i esquerdes |
| `BrickManager` | Generació de cada nivell i progressió de dificultat |
| `PowerUp` / `PowerUpController` | Càpsula que cau i aplicació/durada dels efectes |
| `AudioManager` | Efectes sonors |
| `MainMenu` | Menú principal |
| `DeathZone` | Detecta les pilotes que cauen |
| `DebugCheats` | Dreceres de prova (només editor / development build) |
| `Editor/MainMenuSceneBuilder` | Crea l'escena del menú i configura les escenes del build |
