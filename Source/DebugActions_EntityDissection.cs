using System;
using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace OMWEntityDissection
{
    public static class DebugActions_EntityDissection
    {
        // The label stays English so pinned palette entries survive a change of language.
        [DebugActionYielder]
        public static IEnumerable<DebugActionNode> Actions()
        {
            yield return Node("T: OMWEntityDissection: Spawn minified dissection altars in every stone/metal",
                "OMW_DebugSpawnAltars", DebugActionType.ToolMap, SpawnMinifiedDissectionAltars);
            yield return Node("T: OMWEntityDissection: Spawn entity corpse stockpiles",
                "OMW_DebugSpawnStockpiles", DebugActionType.ToolMap, SpawnDissectionTestStockpiles);
            yield return Node("OMWEntityDissection: Kill all entities",
                "OMW_DebugKillAll", DebugActionType.Action, KillAllEntities);
        }

        private static DebugActionNode Node(string label, string key, DebugActionType actionType, Action action)
        {
            return new DebugActionNode(label, actionType, action)
            {
                category = "OMW",
                labelGetter = () => key.Translate(),
                sourceAttribute = new DebugActionAttribute(requiresAnomaly: true) { allowedGameStates = AllowedGameStates.PlayingOnMap }
            };
        }

        public static void SpawnMinifiedDissectionAltars()
        {
            Map map = Find.CurrentMap;
            if (map == null)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection Altars: there is no current map.");
                return;
            }

            ThingDef AltarDef = DefDatabase<ThingDef>.GetNamedSilentFail("OMW_EntityDissectionAltar");
            if (AltarDef == null)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection Altars: OMW_EntityDissectionAltar was not found.");
                return;
            }
            if (!AltarDef.Minifiable)
            {
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection Altars: OMW_EntityDissectionAltar has no minifiedDef.");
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
                Log.Error("[OMW Anomaly: Post Mortem] Cannot spawn minified dissection Altars: clicked cell is outside the current map.");
                return;
            }

            foreach (ThingDef stuff in stuffDefs)
            {
                Thing? Altar = null;
                MinifiedThing? minified = null;
                try
                {
                    if (!AltarDef.stuffCategories.NullOrEmpty() && !AltarDef.stuffCategories.Any(category => stuff.stuffProps?.categories?.Contains(category) == true))
                    {
                        failed++;
                        Log.Warning($"[OMW Anomaly: Post Mortem] Skipping {stuff.defName}: it is not allowed by the Altar's stuffCategories.");
                        continue;
                    }

                    Altar = ThingMaker.MakeThing(AltarDef, stuff);
                    if (Altar == null || Altar.Stuff != stuff)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Failed to create a dissection Altar using {stuff.defName}; created thing was null or had unexpected stuff.");
                        Altar?.Destroy();
                        continue;
                    }

                    minified = Altar.MakeMinified();
                    if (minified == null || minified.InnerThing != Altar)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Failed to minify the {stuff.defName} dissection Altar.");
                        minified?.Destroy();
                        if (!Altar.Destroyed)
                            Altar.Destroy();
                        continue;
                    }

                    if (!GenPlace.TryPlaceThing(minified, targetCell, map, ThingPlaceMode.Near) || !minified.Spawned)
                    {
                        failed++;
                        Log.Error($"[OMW Anomaly: Post Mortem] Could not place the minified {stuff.defName} dissection Altar near the clicked cell.");
                        if (!minified.Destroyed)
                            minified.Destroy();
                        continue;
                    }

                    spawned++;
                }
                catch (System.Exception ex)
                {
                    failed++;
                    Log.Error($"[OMW Anomaly: Post Mortem] Exception while spawning a minified Altar using {stuff.defName}: {ex}");
                    if (minified != null && !minified.Destroyed)
                        minified.Destroy();
                    else if (Altar != null && !Altar.Destroyed && !Altar.Spawned)
                        Altar.Destroy();
                }
            }

            Log.Message($"[OMW Anomaly: Post Mortem] Minified dissection Altar spawn finished: {spawned} spawned, {failed} failed, {stuffDefs.Count} stone/metal stuff defs checked.");
        }

        private static bool IsStoneOrMetalStuff(ThingDef def)
        {
            return def.IsStuff && def.stuffProps?.categories != null && def.stuffProps.categories.Any(category =>
                category.defName == "Metallic" || category.defName == "Stony");
        }

        public static void SpawnDissectionTestStockpiles()
        {
            Map map = Find.CurrentMap;
            if (map == null)
                return;

            Zone_Stockpile? zone = CreateZone(map, 30, "OMW_DebugStockpileName".Translate(), UI.MouseCell());
            if (zone == null)
            {
                Log.Warning("Could not find clear map space for the dissection test stockpile.");
                return;
            }

            FillWithEntityCorpses(zone, map);
            FillWithStoneAndMetal(zone, map);
        }

        public static void KillAllEntities()
        {
            KillEntities(Find.CurrentMap);
        }

        private static void KillEntities(Map map)
        {
            ThingCategoryDef? entityCorpseCategory = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("CorpsesEntity");

            // AllPawns includes those held on platforms. Some entities leave others behind when they die.
            int killed = 0;
            for (int pass = 0; pass < 5; pass++)
            {
                List<Pawn> entities = map.mapPawns.AllPawns
                    .Where(pawn => !pawn.Dead && (pawn.RaceProps.IsAnomalyEntity || pawn.RaceProps.FleshType?.corpseCategory == entityCorpseCategory && entityCorpseCategory != null))
                    .ToList();
                if (entities.Count == 0)
                    break;

                foreach (Pawn pawn in entities)
                {
                    if (pawn.Dead || pawn.Destroyed)
                        continue;

                    // A skyfaller emptied of its pawn can error every tick, so it goes with the pawn.
                    if (pawn.SpawnedParentOrMe is Skyfaller skyfaller)
                    {
                        skyfaller.Destroy();
                        killed++;
                        continue;
                    }

                    // Modded death effects expect a cell, which a pawn hidden off the map does not have.
                    if (pawn.Spawned || pawn.ParentHolder is Building_HoldingPlatform)
                        pawn.Kill(null);
                    // Some modded bosses also refuse to die, so those are removed too.
                    if (!pawn.Dead && !pawn.Destroyed)
                        pawn.Destroy();
                    killed++;
                }
            }

            // A flyer whose pawn was killed in mid air has nothing to draw and errors every frame.
            foreach (PawnFlyer flyer in map.listerThings.AllThings.OfType<PawnFlyer>().Where(flyer => flyer.FlyingPawn == null).ToList())
            {
                flyer.GetDirectlyHeldThings().TryDropAll(flyer.Position, map, ThingPlaceMode.Near);
                flyer.Destroy();
            }

            Log.Message($"[OMW Anomaly: Post Mortem] Killed {killed} entities.");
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
                }
            }

            KillEntities(map);
            DestroyAllFire(map);
            EntityCleanupMapComponent.Schedule(map);
        }

        private static void DestroyAllFire(Map map)
        {
            foreach (Thing fire in map.listerThings.ThingsInGroup(ThingRequestGroup.Fire).ToList())
            {
                if (!fire.Destroyed)
                    fire.Destroy();
            }
        }

        private sealed class EntityCleanupMapComponent : MapComponent
        {
            private int repeatTick = -1;

            public EntityCleanupMapComponent(Map map) : base(map)
            {
            }

            public void Schedule()
            {
                repeatTick = Find.TickManager.TicksGame + 60;
            }

            public override void MapComponentTick()
            {
                if (repeatTick < 0 || Find.TickManager.TicksGame < repeatTick)
                    return;

                repeatTick = -1;
                KillEntities(map);
                DestroyAllFire(map);
            }

            public override void ExposeData()
            {
                Scribe_Values.Look(ref repeatTick, "omwEntityCleanupRepeatTick", -1);
            }

            public static void Schedule(Map map)
            {
                EntityCleanupMapComponent? component = map.GetComponent<EntityCleanupMapComponent>();
                if (component == null)
                {
                    component = new EntityCleanupMapComponent(map);
                    map.components.Add(component);
                }
                component.Schedule();
            }
        }
    }
}
