using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace OMWAnomalyPostMortem
{
    public static class DebugActions_EntityDissection
    {
        [DebugAction("OMW", "Spawn stone/metal and entity corpse stockpiles", requiresAnomaly = true,
            actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SpawnDissectionTestStockpiles()
        {
            Map map = Find.CurrentMap;
            if (map == null)
                return;

            Zone_Stockpile? zone = CreateZone(map, 30, "Corpses and materials");
            if (zone == null)
            {
                Log.Warning("Could not find clear map space for the dissection test stockpile.");
                return;
            }

            FillWithEntityCorpses(zone, map);
            FillWithStoneAndMetal(zone, map);            
        }

        private static Zone_Stockpile? CreateZone(Map map, int size, string label)
        {
            IntVec3 center = map.Center;
            int half = size / 2;
            for (int radius = 0; radius < map.Size.x && radius < map.Size.z; radius += 5)
            {
                for (int dz = -radius; dz <= radius; dz += 5)
                {
                    for (int dx = -radius; dx <= radius; dx += 5)
                    {
                        if (radius > 0 && dx != -radius && dx != radius && dz != -radius && dz != radius)
                            continue;

                        IntVec3 candidate = new IntVec3(center.x + dx, 0, center.z + dz);
                        CellRect rect = CellRect.CenteredOn(candidate, size, size);
                        if (!rect.InBounds(map) || !CanCreateZoneAt(rect, map))
                            continue;

                        Zone_Stockpile zone = new Zone_Stockpile(StorageSettingsPreset.DefaultStockpile, map.zoneManager);
                        zone.label = map.zoneManager.NewZoneName(label);
                        map.zoneManager.RegisterZone(zone);
                        foreach (IntVec3 cell in rect)
                            zone.AddCell(cell);
                        return zone;
                    }
                }
            }

            return null;
        }

        private static bool CanCreateZoneAt(CellRect rect, Map map)
        {
            foreach (IntVec3 cell in rect)
            {
                if (!cell.InBounds(map) || map.zoneManager.ZoneAt(cell) != null)
                    return false;

                List<Thing> things = cell.GetThingList(map);
                for (int i = 0; i < things.Count; i++)
                {
                    if (!things[i].def.CanOverlapZones)
                        return false;
                }
            }
            return true;
        }

        private static void FillWithStoneAndMetal(Zone_Stockpile zone, Map map)
        {
            List<IntVec3> cells = new List<IntVec3>(zone.Cells);
            int cellIndex = 0;
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                if (!def.IsStuff || def.stuffCategories == null)
                    continue;

                bool isMetalOrStone = def.stuffCategories.Any(category =>
                    category.defName == "Metallic" || category.defName == "Stony");
                if (!isMetalOrStone)
                    continue;

                int remaining = 100;
                while (remaining > 0)
                {
                    Thing stack = ThingMaker.MakeThing(def);
                    int count = System.Math.Min(remaining, def.stackLimit);
                    stack.stackCount = count;
                    IntVec3 cell = cells[cellIndex++ % cells.Count];
                    if (!GenPlace.TryPlaceThing(stack, cell, map, ThingPlaceMode.Near))
                    {
                        stack.Destroy();
                        break;
                    }
                    remaining -= count;
                }
            }
        }

        private static void FillWithEntityCorpses(Zone_Stockpile zone, Map map)
        {
            ThingCategoryDef entityCorpseCategory = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("CorpsesEntity");
            if (entityCorpseCategory == null)
                return;

            List<ThingDef> entityRaces = DefDatabase<ThingDef>.AllDefs
                .Where(def => def.category == ThingCategory.Pawn && def.race?.FleshType?.corpseCategory == entityCorpseCategory)
                .ToList();
            List<IntVec3> cells = new List<IntVec3>(zone.Cells);
            int cellIndex = 0;

            foreach (ThingDef raceDef in entityRaces)
            {
                PawnKindDef? kind = DefDatabase<PawnKindDef>.AllDefs.FirstOrDefault(candidate => candidate.race == raceDef);
                if (kind == null)
                    continue;

                for (int i = 0; i < 3 && cellIndex < cells.Count; i++)
                {
                    Pawn pawn = PawnGenerator.GeneratePawn(kind);
                    IntVec3 cell = cells[cellIndex++];
                    GenSpawn.Spawn(pawn, cell, map);
                    pawn.Kill(null);
                }
            }
        }
    }
}
