# Entity Dissection: the maths

One dissection destroys the corpse and gives anomaly study, bioferrite and meat.

## 1. Bench factor

| Bench or altar material | Factor |
| :--- | ---: |
| Altar, bioferrite | 1.5 |
| Dissection table | 1.5 |
| Altar, obsidian | 1.35 |
| Altar, plasteel | 1.3 |
| Altar, silver | 1.2 |
| Altar, gold | 1.15 |
| Altar, jade | 1.1 |
| Altar, steel | 1 |
| Altar, symbiotic plasteel (Black) | 1 |
| Altar, symbiotic plasteel (Red) | 1 |
| Altar, uranium | 0.9 |
| Altar, granite | 0.85 |
| Altar, slate | 0.8 |
| Altar, vacstone | 0.75 |
| Altar, marble | 0.7 |
| Altar, limestone | 0.65 |
| Altar, sandstone | 0.6 |
| Dissection spot | 0.5 |

## 2. Skill bonus

    skill bonus = (Intellectual level - 5) / 25

| Intellectual | 0 | 5 | 10 | 15 | 20 | 30 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| Skill bonus | -0.2 | 0 | +0.2 | +0.4 | +0.6 | +1 |

Levels above 30 count as 30.

## 3. Multiplier for study and bioferrite

    multiplier = (study efficiency + skill bonus) x bench factor

Study efficiency is the pawn's own stat (100% = 1). If the part in brackets falls below 0, it counts as 0.

## 4. Anomaly study

    study = entity's total anomaly study / 4 x multiplier

The study goes to the entity's study type (basic or advanced). An entity with no study type gives none.

## 5. Bioferrite

    bioferrite = body size x bioferrite density x multiplier

The result is rounded to the nearest whole number. An exact half goes to the even number (10.5 gives 10, 11.5 gives 12).

`body size x bioferrite density` is also what the entity gives a bioferrite extractor per day.

## 6. Meat

    meat = the corpse's meat amount x study efficiency x bench factor

Intellectual does not change meat. The fraction left over is the chance of one more.

The meat amount is the game's own butchering value. It starts at 140 x body size and drops for missing body parts, malnutrition, harder difficulties and unhealed wounds (x 0.66). The game also raises amounts below 40.

## Worked example

A pawn with 100% study efficiency and Intellectual 10 dissects a chimera on the table.

    skill bonus = (10 - 5) / 25          = 0.2
    multiplier  = (1 + 0.2) x 1.5        = 1.8
    study       = 1 / 4 x 1.8            = 0.45 advanced
    bioferrite  = 2.15 x 1.5 x 1.8 = 5.81      = 6

## Entity values

### Anomalies Expected

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Broken statue | 2 | 1 | 0 | none |

### Anomaly

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Fingerspike | 0.6 | 2 | 1 | basic |
| Sightstealer | 0.8 | 2 | 1.5 | basic |
| Gorehulk | 2 | 1.5 | 2 | basic |
| Toughspike | 1 | 2 | 2 | basic |
| Trispike | 1 | 2 | 2 | basic |
| Chimera | 2.15 | 1.5 | 1 | advanced |
| Noctol | 1 | 3 | 1 | advanced |
| Devourer | 4 | 1 | 2 | advanced |
| Bulbfreak | 3.5 | 2 | 2.5 | advanced |
| Dreadmeld | 5 | 1 | 0 | none |

### Anomaly Portal

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Metalstorm | 4 | 12 | 4 | advanced |

### Anomaly: Symbiotes

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Symbiote (black) | 1 | 2 | 2 | advanced |
| Symbiote (red) | 1 | 2 | 2 | advanced |
| Grendel symbiote | 6 | 10 | 5 | advanced |
| Symbiote dragon | 4 | 10 | 5 | advanced |

### Anomaly: Void Archive

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Red worm | 0.55 | 0.5 | 1 | basic |
| Red worm larva | 0.2 | 0.5 | 1 | basic |
| Debtor | 1 | 1.5 | 1.5 | basic |
| Hopeless debtor | 2.2 | 1.5 | 1.5 | basic |
| Scribe of debts | 0.9 | 1.5 | 1.5 | basic |
| Mimic | 0.9 | 1 | 2 | basic |
| Draught | 1.4 | 2 | 2.5 | basic |
| Bloater | 1.3 | 1 | 1.5 | advanced |
| Drowned | 1 | 1 | 1.5 | advanced |
| Drowned diver | 1 | 1 | 1.5 | advanced |
| Siren | 1 | 1.2 | 2 | advanced |
| Hushwalker | 3.2 | 3 | 4 | advanced |

### Cybranian - Anomaly Lord of the Flies

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Lord of the Flies | 2 | 1.5 | 2 | advanced |

### Dee's Anomalies

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Fungal husk | 1 | 0.65 | 1 | basic |
| Hulking shambler | 3 | 4.65 | 1 | basic |
| Heavy chimera | 6.15 | 4 | 3.5 | advanced |

### New Anomaly Threats

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Bile serpent | 1 | 1.7 | 1.7 | basic |
| Collector | 1.2 | 2 | 3 | advanced |

### Old Passenger's Anomaly Expand

| Entity | Body size | Bioferrite density | Total study | Study type |
| :--- | ---: | ---: | ---: | :--- |
| Fomorian | 3.5 | 1.71 | 2 | advanced |
| Mind flayer | 1.3 | 4.62 | 2 | advanced |
| Partygoer | 1.6 | 6 | 2 | advanced |
| Skin stealer | 1.2 | 5 | 2 | advanced |
| Slender man | 1.8 | 3.33 | 2 | advanced |
| Vengeful ghost | 1 | 6 | 2 | advanced |

## Results at Intellectual 5 and 100% study efficiency

Here the multiplier equals the bench factor. The altar column is a steel altar.

### Anomalies Expected

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Broken statue | 0 / 1 | 0 / 2 | 0 / 3 |

### Anomaly

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Fingerspike | 0.13 / 1 | 0.25 / 1 | 0.38 / 2 |
| Sightstealer | 0.19 / 1 | 0.38 / 2 | 0.56 / 2 |
| Gorehulk | 0.25 / 2 | 0.5 / 3 | 0.75 / 4 |
| Toughspike | 0.25 / 1 | 0.5 / 2 | 0.75 / 3 |
| Trispike | 0.25 / 1 | 0.5 / 2 | 0.75 / 3 |
| Chimera | 0.13 / 2 | 0.25 / 3 | 0.38 / 5 |
| Noctol | 0.13 / 2 | 0.25 / 3 | 0.38 / 4 |
| Devourer | 0.25 / 2 | 0.5 / 4 | 0.75 / 6 |
| Bulbfreak | 0.31 / 4 | 0.63 / 7 | 0.94 / 10 |
| Dreadmeld | 0 / 2 | 0 / 5 | 0 / 8 |

### Anomaly Portal

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Metalstorm | 0.5 / 24 | 1 / 48 | 1.5 / 72 |

### Anomaly: Symbiotes

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Symbiote (black) | 0.25 / 1 | 0.5 / 2 | 0.75 / 3 |
| Symbiote (red) | 0.25 / 1 | 0.5 / 2 | 0.75 / 3 |
| Grendel symbiote | 0.63 / 30 | 1.25 / 60 | 1.88 / 90 |
| Symbiote dragon | 0.63 / 20 | 1.25 / 40 | 1.88 / 60 |

### Anomaly: Void Archive

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Red worm | 0.13 / 0 | 0.25 / 0 | 0.38 / 0 |
| Red worm larva | 0.13 / 0 | 0.25 / 0 | 0.38 / 0 |
| Debtor | 0.19 / 1 | 0.38 / 2 | 0.56 / 2 |
| Hopeless debtor | 0.19 / 2 | 0.38 / 3 | 0.56 / 5 |
| Scribe of debts | 0.19 / 1 | 0.38 / 1 | 0.56 / 2 |
| Mimic | 0.25 / 0 | 0.5 / 1 | 0.75 / 1 |
| Draught | 0.31 / 1 | 0.63 / 3 | 0.94 / 4 |
| Bloater | 0.19 / 1 | 0.38 / 1 | 0.56 / 2 |
| Drowned | 0.19 / 0 | 0.38 / 1 | 0.56 / 2 |
| Drowned diver | 0.19 / 0 | 0.38 / 1 | 0.56 / 2 |
| Siren | 0.25 / 1 | 0.5 / 1 | 0.75 / 2 |
| Hushwalker | 0.5 / 5 | 1 / 10 | 1.5 / 14 |

### Cybranian - Anomaly Lord of the Flies

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Lord of the Flies | 0.25 / 2 | 0.5 / 3 | 0.75 / 4 |

### Dee's Anomalies

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Fungal husk | 0.13 / 0 | 0.25 / 1 | 0.38 / 1 |
| Hulking shambler | 0.13 / 7 | 0.25 / 14 | 0.38 / 21 |
| Heavy chimera | 0.44 / 12 | 0.88 / 25 | 1.31 / 37 |

### New Anomaly Threats

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Bile serpent | 0.21 / 1 | 0.43 / 2 | 0.64 / 3 |
| Collector | 0.38 / 1 | 0.75 / 2 | 1.13 / 4 |

### Old Passenger's Anomaly Expand

| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |
| :--- | ---: | ---: | ---: |
| Fomorian | 0.25 / 3 | 0.5 / 6 | 0.75 / 9 |
| Mind flayer | 0.25 / 3 | 0.5 / 6 | 0.75 / 9 |
| Partygoer | 0.25 / 5 | 0.5 / 10 | 0.75 / 14 |
| Skin stealer | 0.25 / 3 | 0.5 / 6 | 0.75 / 9 |
| Slender man | 0.25 / 3 | 0.5 / 6 | 0.75 / 9 |
| Vengeful ghost | 0.25 / 3 | 0.5 / 6 | 0.75 / 9 |
