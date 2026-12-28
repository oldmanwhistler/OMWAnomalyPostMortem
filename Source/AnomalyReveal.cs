using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace OMWEntityDissection
{
    public static class AnomalyReveal
    {
        public static void Apply()
        {
            // The settings window also opens from the main menu, where there is no save to change.
            if (Current.Game == null)
            {
                Messages.Message("OMW_RevealNoGame".Translate(), MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            DiscoverEntities();
            CompleteResearchAnalysis();
            RaiseHighestMonolithLevel();
            Messages.Message("OMW_RevealDone".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
        }

        // EntityCodex.SetDiscovered sends a letter for every entry, so the fields are written directly.
        private static void DiscoverEntities()
        {
            EntityCodex codex = Find.EntityCodex;
            var categories = CodexField<Dictionary<EntityCategoryDef, bool>>(codex, "hiddenCategories");
            foreach (EntityCategoryDef category in DefDatabase<EntityCategoryDef>.AllDefs.Where(Included))
                categories[category] = false;

            var entries = CodexField<Dictionary<EntityCodexEntryDef, bool>>(codex, "hiddenEntries");
            foreach (EntityCodexEntryDef entry in DefDatabase<EntityCodexEntryDef>.AllDefs.Where(Included))
                entries[entry] = false;

            var entities = CodexField<HashSet<ThingDef>>(codex, "discoveredEntities");
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs.Where(Included))
            {
                if (def.entityCodexEntry != null)
                    entities.Add(def);
                Find.HiddenItemsManager.SetDiscovered(def);
            }
        }

        // Mods such as Anomalies Expected also hide an anomaly project until its research notes have been analysed.
        private static void CompleteResearchAnalysis()
        {
            foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefs.Where(Included))
            {
                if (project.knowledgeCategory == null || project.requiredAnalyzed.NullOrEmpty())
                    continue;

                foreach (ThingDef analyzed in project.requiredAnalyzed)
                {
                    var comp = analyzed.GetCompProperties<CompProperties_CompAnalyzableUnlockResearch>();
                    if (comp != null)
                        Find.AnalysisManager.ForceCompleteAnalysisProgress(comp.analysisID);
                }
            }
        }

        // Buildings, research and study check the highest level ever reached; the monolith itself stays as it is.
        private static void RaiseHighestMonolithLevel()
        {
            int level = DefDatabase<DesignationCategoryDef>.AllDefs.Select(def => def.minMonolithLevel)
                .Concat(DefDatabase<ThingDef>.AllDefs.Select(def => def.minMonolithLevel))
                .Concat(DefDatabase<TerrainDef>.AllDefs.Select(def => def.minMonolithLevel))
                .Concat(DefDatabase<ResearchTabDef>.AllDefs.Select(def => def.minMonolithLevelVisible))
                .Concat(DefDatabase<ThingDef>.AllDefs.Select(def => def.GetCompProperties<CompProperties_Studiable>()?.minMonolithLevelForStudy ?? 0))
                .Concat(new[] { 1 })
                .Max();

            FieldInfo highest = typeof(GameComponent_Anomaly).GetField("highestLevelReached", BindingFlags.Instance | BindingFlags.NonPublic)!;
            if (level > Find.Anomaly.HighestLevelReached)
                highest.SetValue(Find.Anomaly, level);
            Find.ResearchManager.Notify_MonolithLevelChanged(Find.Anomaly.HighestLevelReached);
        }

        // Cthulhu - Anomaly Expansion sends its ending once its codex is full, so its content is left to its story.
        private static bool Included(Def def) => def.modContentPack?.PackageId != "yexiaoyang.cthulhuanomalyexpansion";

        private static T CodexField<T>(EntityCodex codex, string name)
        {
            return (T)typeof(EntityCodex).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(codex)!;
        }
    }
}
