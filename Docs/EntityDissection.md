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

A pawn with 100% study efficiency and Intellectual 10 dissects a revenant on the table.

    skill bonus = (10 - 5) / 25          = 0.2
    multiplier  = (1 + 0.2) x 1.5        = 1.8
    study       = 3 / 4 x 1.8            = 1.35 advanced
    bioferrite  = 1 x 4 x 1.8 = 7.2      = 7

## Entity values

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
| Nociosphere | 3.6 | 2 | 2.5 | advanced |
| Fleshmass nucleus | 1 | 3 | 3 | advanced |
| Revenant | 1 | 4 | 3 | advanced |
| Metalhorror | 1 | 4 | 4 | advanced |
| Dreadmeld | 5 | 1 | 0 | none |

## Results at Intellectual 5 and 100% study efficiency

Here the multiplier equals the bench factor. The altar column is a steel altar.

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
| Nociosphere | 0.31 / 4 | 0.63 / 7 | 0.94 / 11 |
| Fleshmass nucleus | 0.38 / 2 | 0.75 / 3 | 1.13 / 4 |
| Revenant | 0.38 / 2 | 0.75 / 4 | 1.13 / 6 |
| Metalhorror | 0.5 / 2 | 1 / 4 | 1.5 / 6 |
| Dreadmeld | 0 / 2 | 0 / 5 | 0 / 8 |
