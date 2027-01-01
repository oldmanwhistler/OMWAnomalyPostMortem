# [OMW] Entity Dissection

Adds entity dissection spot, altar and table that dissects entities giving dark study research, twisted meat and bioferrite. An alternative to "anomaly containment" to make interacting with Anomaly content take less focus than the rest of the game.

The main reason was to reduce the space for interacting with Anomaly DLC to a 1x1 foot print on my gravship.

[See it in action on YouTube](https://www.youtube.com/watch?v=ZTJuT-FCxbQ)

## What You Get

- `Entity dissection spot` that unlocks without any anomalous research that can be used to perform dissection. Takes bills like the butcher spot. Least efficient.
- `Entity dissection altar` that unlocks with stonecutting that can be used to perform dissection. Takes bills like the butcher station. Material used [changes efficiency](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/EntityDissection.md).
- `Entity dissection table` that unlocks with machining that can be used to perform dissection. Takes bills like the butcher station. Most efficient.
- Mod settings menu that unlocks all entities for the current save.

![workbenches](https://raw.githubusercontent.com/oldmanwhistler/OMWEntityDissection/refs/heads/main/Docs/images/dissection.png)

![settings](https://raw.githubusercontent.com/oldmanwhistler/OMWEntityDissection/refs/heads/main/Docs/images/settings.png)

### How Does It Work?

It adds a butchering recipe that scales off of dark study. For twisted meat it follows vanilla rules. The dark study and bioferrite scales off of the workbench efficiency and the pawn's intellect skill. [Maths explained here](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/EntityDissection.md).

A pawn with 100% study efficiency and Intellectual 10 dissects a chimera on the table.

    skill bonus = (10 - 5) / 25          = 0.2
    table efficiency                     = 1.5
    multiplier  = (1 + 0.2) x 1.5        = 1.8
    study       = 1 / 4 x 1.8            = 0.45 advanced
    bioferrite  = 2.15 x 1.5 x 1.8       = 5.81 = 6 (rounded up)

## Inspiration

Inspired by the "entity autopsy table" from [Dlc collaboration - Void universe](https://steamcommunity.com/sharedfiles/filedetails/?id=3587277884) mod. I *highly* recommend that mod if you are every playing with Anomaly and Odyssey DLC.

Switching entity study from *capture and study* to *dissection* is an elegant solution for playing with ambient horror and avoiding the trap where Anomaly DLC requires too much attention.

I enjoy the cosmic horror genre, but if I have to build another holding platform then I'm going to go mad. If you also like cosmic horror then check out [The Laundry Files by Charles Stross](https://www.goodreads.com/series/50764-laundry-files).

### How is this different than Void Universe Entity Autopsy Table?

- Does not require Odyssey.
- Workbenches for Neolithic and Medieval playthroughs.
  - [A bioferrite altar is as efficiency as the industrial table](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/EntityDissection.md).
- Workbenches don't require any anomalous research. You can play without holding spots.
- Workbenches advance dark study and also give bioferrite/twisted meat.

## Requirements

- Anomaly DLC

## Technical Details

- Safe to add to save. There's a button in the mod settings that will remove all the workbenches/jobs so you can uninstall.
- Tested with [every mod I could find that adds new entities](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/CHANGELOG.md).
- Tested with [FIXME mods](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/tests/Modlist.md).

### Patches

- [Dlc collaboration - Void universe](https://steamcommunity.com/sharedfiles/filedetails/?id=3587277884) - Their entity autopsy table will be removed from the Architect menu to prevent confusion.

## Language Support

- English and Russian. Prepared for keyed translations. I will add support for any languages requested in comments.

## Links

- [Changelog](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/CHANGELOG.md)
- [Steam](https://steamcommunity.com/sharedfiles/filedetails/?id=3865439336)
- [GitHub](https://github.com/oldmanwhistler/OMWEntityDissection)
- [AI Disclosure](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/Docs/AI.md)
- [MIT License](https://github.com/oldmanwhistler/OMWEntityDissection/blob/main/LICENSE)

![Splash](https://raw.githubusercontent.com/oldmanwhistler/OMWEntityDissection/refs/heads/main/Docs/images/splash-big.png)

keywords: Anomaly DLC, dark study alternative, off with their heads
