# Fisher Game - hoe het werkt

## Starten
1. Open het project in Unity 6. Bij het openen wordt `Assets/Scenes/FisherGame.unity` automatisch gemaakt (eilanden, colliders en het spel).
2. Open die scene en druk op Play. Menu **Fisher Game > Bouw wereld** doet hetzelfde met de hand.

## Besturing
WASD lopen, Shift rennen, Spatie springen, E praten/gebruiken (NPC, pomp, boot), linkermuisklik hengel uitwerpen en vis binnenhalen (vasthouden), Q lijn binnenhalen, J journaal, Esc pauze.
In de boot: W/S gas, A/D sturen.

Testtoetsen (alleen in de Editor): F9 = 10.000 munten, F11 = alle vissen in het journaal, F12 = nacht.

## Het spel
- Je begint met de Bamboe Hengel, een roeiboot en 150 munten.
- Vis, verkoop de vis bij Ruben (vuurtoren), koop betere hengels bij Mark (hengelwinkel) en betere boten bij Emre (botenshowroom).
- Teun (grot-eiland) verkoopt de Trident Hengel voor 100.000 munten.
- Tanken kan bij de pompen op de steigers (0,5 munten per liter).
- 30 vissen, 6 zeldzaamheden. Welke vis bijt hangt af van de zone, de kracht van je hengel en of het nacht is (de Lightfish bijt alleen 's nachts).

## Scripts (`Assets/Scripts`)
| Script | Wat het doet |
|---|---|
| `Invoer` | Alle toetsen en muis op een plek |
| `SpelData` | Munten, vissen, hengels, boten. Opslaan met JSON |
| `Uitrusting` | De 5 hengels en 5 boten als data |
| `VisCatalogus` | Leest `Resources/vissen.csv` (30 vissen) en kiest welke vis bijt |
| `Zones` | In welke viszone ligt een punt |
| `Wereld` | Objecten zoeken, steiger vinden |
| `ModelBouwer` | Bouwt boten, hengels, vissen en speler uit kubussen, cilinders en bollen |
| `WaterBouwer` | Water-raster dat de camera volgt (met `WaterManager`) |
| `BootController` | Gas, sturen, brandstof, drijvers (`Floater`) |
| `SpelerController` | Lopen, zwemmen, springen, camera, in en uit de boot |
| `Vissen` | Werpen, wachten, beet, minigame, vangst |
| `Interactie` | Dichtstbijzijnde punt plus E |
| `Panelen` | Schermen van Teun, Mark, Ruben, Emre, journaal en pauze |
| `Ui` | HUD, meldingen, paneel-systeem en minigame-balk |
| `DagNacht` | Zon draait, nacht na 20:00 |
| `SpelStarter` | Zet alles in elkaar bij het starten |
| `Roteren` | Laat de gevangen vis draaien |
| `Editor/WereldBouwer` | Maakt de scene en zet de FBX's erin |

De oude scripts (`WaterManagement`, `WaterManager`, `Floater`, `Draaien`, `vishengel`, `draaien-ruben`) zijn niet aangepast.
