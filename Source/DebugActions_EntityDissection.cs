using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace OMWAnomalyPostMortem
{
    public static class DebugActions_EntityDissection
    {
        [DebugAction("OMW", "Spawn minified dissection circles in every stone/metal", requiresAnomaly = true,
            actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SpawnMinifiedDissectionCircles()
        {
            Map map = Find.CurrentMap;
            if (map == null)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection circles: there is no current map.");
                return;
            }

            ThingDef circleDef = DefDatabase<ThingDef>.GetNamedSilentFail("OMW_EntityDissectionCircle");
            if (circleDef == null)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection circles: OMW_EntityDissectionCircle was not found.");
                return;
            }
            if (!circleDef.Minifiable)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection circles: OMW_EntityDissectionCircle has no minifiedDef.");
                return;
            }

            List<ThingDef> stuffDefs = DefDatabase<ThingDef>.AllDefs.Where(IsStoneOrMetalStuff).ToList();
            int spawned = 0;
            int failed = 0;
            if (stuffDefs.Count == 0)
                Log.Warning("[OMW Anomaly: Post Mortem] No Metallic or Stony stuff defs were found.");

            IntVec3 targetCell = UI.MouseCell();
            if (!targetCell.InBounds(map))
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection circles: clicked cell is outside the current map.");
                return;
            }

            foreach (ThingDef stuff in stuffDefs)
            {
                Thing? circle = null;
                MinifiedThing? minified = null;
                try
                {
                    if (!circleDef.stuffCategories.NullOrEmpty() && !circleDef.stuffCategories.Any(category => stuff.stuffProps?.categories?.Contains(category) == true))
                    {
                        failed++;
                        Log.Warning($"[OMW Anomaly: Post Mortem] Skipping {stuff.defName}: it is not allowed by the circle's stuffCategories.");
                        continue;
                    }

                    circle = ThingMaker.MakeThing(circleDef, stuff);
                    if (circle == null || circle.Stuff != stuff)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Failed to create a dissection circle using {stuff.defName}; created thing was null or had unexpected stuff.");
                        circle?.Destroy();
                        continue;
                    }

                    minified = circle.MakeMinified();
                    if (minified == null || minified.InnerThing != circle)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Failed to minify the {stuff.defName} dissection circle.");
                        minified?.Destroy();
                        if (!circle.Destroyed)
                            circle.Destroy();
                        continue;
                    }

                    if (!GenPlace.TryPlaceThing(minified, targetCell, map, ThingPlaceMode.Near) || !minified.Spawned)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Could not place the minified {stuff.defName} dissection circle near the clicked cell.");
                        if (!minified.Destroyed)
                            minified.Destroy();
                        continue;
                    }

                    spawned++;
                }
                catch (System.Exception ex)
                {
                    failed++;
                    Log.Error($"[OMW Anomaly: Post Mortem] Exception while spawning a minified circle using {stuff.defName}: {ex}");
                    if (minified != null && !minified.Destroyed)
                        minified.Destroy();
                    else if (circle != null && !circle.Destroyed && !circle.Spawned)
                        circle.Destroy();
                }
            }

            Log.Message($"[OMW Anomaly: Post Mortem] Minified dissection circle spawn finished: {spawned} spawned, {failed} failed, {stuffDefs.Count} stone/metal stuff defs checked.");
        }

        private static bool IsStoneOrMetalStuff(ThingDef def)
        {
            return def.IsStuff && def.stuffProps?.categories != null && def.stuffProps.categories.Any(category =>
                category.defName == "Metallic" || category.defName == "Stony");
        }

        [DebugAction("OMW", "Spawn stone/metal and entity corpse stockpiles", requiresAnomaly = true,
            actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SpawnDissectionTestStockpiles()
        {
            Map map = Find.CurrentMap;
            if (map == null)
                return;

            Zone_Stockpile? zone = CreateZone(map, 30, "Corpses and materials", UI.MouseCell());
            if (zone == null)
            {
                Log.Warning("Could not find clear map space for the dissection test stockpile.");
                return;
            }

            FillWithEntityCorpses(zone, map);
            FillWithStoneAndMetal(zone, map);            
        }

        private static Zone_Stockpile? CreateZone(Map map, int size, string label, IntVec3 center)
        {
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
                if (!def.IsStuff || def.stuffProps?.categories == null)
                    continue;

                bool isMetalOrStone = def.stuffProps.categories.Any(category =>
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
