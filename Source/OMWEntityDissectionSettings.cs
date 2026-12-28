using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OMWEntityDissection
{
    public class OMWEntityDissectionSettings : ModSettings
    {
        public bool debugLogging;

        private const float ButtonWidth = 230f;

        private Vector2 scrollPosition;
        private float contentHeight;

        private static readonly Color BlockFill = new ColorInt(42, 43, 44).ToColor;
        private static readonly Color BlockOutline = new ColorInt(110, 110, 110).ToColor;
        private static readonly Color DangerOutline = new ColorInt(140, 74, 67).ToColor;
        private static readonly Color DangerTint = new Color(1f, 0.45f, 0.45f);
        private static readonly Color DescriptionColor = new ColorInt(180, 183, 186).ToColor;
        private static readonly Color CheckboxFill = new ColorInt(27, 29, 31).ToColor;
        private static readonly Color CheckboxOutline = new ColorInt(138, 138, 138).ToColor;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref debugLogging, "debugLogging", false);
        }

        public void DoWindowContents(Rect inRect)
        {
            bool oldLogging = debugLogging;

            // Four blocks are taller than the 1.7 options window.
            float width = inRect.width - 18f;
            Widgets.BeginScrollView(inRect, ref scrollPosition, new Rect(0f, 0f, width, contentHeight));
            Rect logging = DrawBlock(0f, 8f, width, 24f, BlockOutline, "OMW_DebugLoggingLabel".Translate(), "OMW_DebugLoggingDescription".Translate());
            Rect checkbox = BlockControl(logging, 24f, 24f);
            Widgets.DrawBoxSolidWithOutline(checkbox, CheckboxFill, CheckboxOutline);
            Widgets.Checkbox(checkbox.x + 2f, checkbox.y + 2f, ref debugLogging, 20f);

            Rect analysis = DrawBlock(0f, logging.yMax + 12f, width, ButtonWidth, BlockOutline, "OMW_AnalysisHeading".Translate(), "OMW_ExportAnalysisDescription".Translate());
            if (Widgets.ButtonText(BlockControl(analysis, ButtonWidth, 38f), "OMW_ExportAnalysisButton".Translate()))
                ExportAnalysisToMarkdown();

            Rect reveal = DrawBlock(0f, analysis.yMax + 12f, width, ButtonWidth, BlockOutline, "OMW_RevealHeading".Translate(), "OMW_RevealDescription".Translate());
            if (Widgets.ButtonText(BlockControl(reveal, ButtonWidth, 38f), "OMW_RevealButton".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "OMW_RevealConfirm".Translate(),
                    AnomalyReveal.Apply,
                    title: "OMW_RevealButton".Translate()));
            }

            Rect removal = DrawBlock(0f, reveal.yMax + 12f, width, ButtonWidth, DangerOutline, "OMW_RemovalHeading".Translate(), "OMW_RemovalDescription".Translate());
            if (DangerButton(BlockControl(removal, ButtonWidth, 38f), "OMW_PrepareRemovalButton".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "OMW_PrepareRemovalConfirm".Translate(),
                    PrepareForRemoval,
                    destructive: true,
                    title: "OMW_PrepareRemovalButton".Translate()));
            }
            contentHeight = removal.yMax + 2f;
            Widgets.EndScrollView();

            if (oldLogging != debugLogging)
                Mod.WriteSettings();
        }

        // The block grows with its text: the 1.7 options window leaves little width beside the control.
        private static Rect DrawBlock(float x, float y, float width, float controlWidth, Color outline, string heading, string description)
        {
            float textWidth = width - controlWidth - 48f;
            Rect rect = new Rect(x, y, width, Mathf.Max(104f, Text.CalcHeight(description, textWidth) + 56f));
            Widgets.DrawBoxSolidWithOutline(rect, BlockFill, outline);
            Widgets.Label(new Rect(rect.x + 16f, rect.y + 10f, rect.width - 32f, 28f), $"<size=17><b>{heading}</b></size>");
            GUI.color = DescriptionColor;
            Widgets.Label(new Rect(rect.x + 16f, rect.y + 44f, textWidth, rect.height - 48f), description);
            GUI.color = Color.white;
            return rect;
        }

        // Centred on the area below the heading, so it never covers the heading.
        private static Rect BlockControl(Rect block, float width, float height)
        {
            return new Rect(block.xMax - width - 16f, block.y + (40f + block.height - height) / 2f, width, height);
        }

        private static bool DangerButton(Rect rect, string label)
        {
            // Tinting a labelled button would tint the label too.
            GUI.color = DangerTint;
            bool clicked = Widgets.ButtonText(rect, "");
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(rect, label);
            Text.Anchor = TextAnchor.UpperLeft;
            return clicked;
        }

        private void ExportAnalysisToMarkdown()
        {
            List<ThingDef> entities = EntityDefs();
            if (entities.Count == 0)
            {
                Messages.Message("OMW_NoEntityDefs".Translate(), MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            string markdown = BuildAnalysisMarkdown(entities);

            string path = Path.Combine(GenFilePaths.SaveDataFolderPath, "EntityDissection.md");
            try
            {
                File.WriteAllText(path, markdown, new UTF8Encoding(false));
                Messages.Message("OMW_ExportAnalysisComplete".Translate(path), MessageTypeDefOf.PositiveEvent, historical: false);
            }
            catch (System.Exception ex)
            {
                Log.Error($"[OMW Anomaly: Post Mortem] Failed to export entity analysis Markdown to '{path}': {ex}");
                Messages.Message("OMW_ExportAnalysisFailed".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            }
        }

        private static string BuildAnalysisMarkdown(List<ThingDef> entities)
        {
            StringBuilder markdown = new StringBuilder();
            StatDef stat = DefDatabase<StatDef>.GetNamed("OMW_DissectionEfficiency");
            ThingDef spot = DefDatabase<ThingDef>.GetNamed("OMW_EntityDissectionSpot");
            ThingDef altar = DefDatabase<ThingDef>.GetNamed("OMW_EntityDissectionAltar");
            ThingDef table = DefDatabase<ThingDef>.GetNamed("OMW_EntityDissectionTable");
            float spotFactor = spot.GetStatValueAbstract(stat);
            float altarFactor = altar.GetStatValueAbstract(stat, ThingDefOf.Steel);
            float tableFactor = table.GetStatValueAbstract(stat);

            markdown.AppendLine("# Entity Dissection: the maths");
            markdown.AppendLine();
            markdown.AppendLine("One dissection destroys the corpse and gives anomaly study, bioferrite and meat.");
            markdown.AppendLine();

            markdown.AppendLine("## 1. Bench factor");
            markdown.AppendLine();
            markdown.AppendLine("| Bench or altar material | Factor |");
            markdown.AppendLine("| :--- | ---: |");
            List<(string name, float factor)> benches = new List<(string, float)>
            {
                ("Dissection spot", spotFactor),
                ("Dissection table", tableFactor)
            };
            foreach (ThingDef stuff in GenStuff.AllowedStuffsFor(altar))
                benches.Add(($"Altar, {(stuff.stuffProps.categories.Contains(StuffCategoryDefOf.Stony) ? stuff.LabelAsStuff : stuff.label)}", altar.GetStatValueAbstract(stat, stuff)));
            foreach ((string name, float factor) in benches.OrderByDescending(bench => bench.factor).ThenBy(bench => bench.name))
                markdown.AppendLine($"| {name} | {MarkdownNumber(factor)} |");
            markdown.AppendLine();

            AppendFormulas(markdown);
            AppendWorkedExample(markdown, tableFactor);

            // Basic, then advanced, then other study types, then entities with none.
            List<IGrouping<string, ThingDef>> mods = entities
                .OrderBy(entity => StudyRank(EntityKnowledgeCategory(entity)))
                .ThenBy(entity => EntityDissectionCalculations.TotalStudyAmount(entity.defName))
                .ThenBy(entity => entity.label)
                .GroupBy(entity => entity.modContentPack?.Name ?? "Unknown mod")
                .OrderBy(mod => mod.Key)
                .ToList();

            markdown.AppendLine("## Entity values");
            foreach (IGrouping<string, ThingDef> mod in mods)
            {
                markdown.AppendLine();
                markdown.AppendLine($"### {mod.Key}");
                markdown.AppendLine();
                markdown.AppendLine("| Entity | Body size | Bioferrite density | Total study | Study type |");
                markdown.AppendLine("| :--- | ---: | ---: | ---: | :--- |");
                foreach (ThingDef entity in mod)
                {
                    float bodySize = entity.race?.baseBodySize ?? 1f;
                    float density = entity.GetCompProperties<CompProperties_ProducesBioferrite>()?.bioferriteDensity ?? 1f;
                    float totalStudy = EntityDissectionCalculations.TotalStudyAmount(entity.defName);
                    string studyType = EntityKnowledgeCategory(entity)?.label ?? "none";
                    markdown.AppendLine($"| {entity.LabelCap} | {MarkdownNumber(bodySize)} | {MarkdownNumber(density)} | {MarkdownNumber(totalStudy)} | {studyType} |");
                }
            }
            markdown.AppendLine();

            markdown.AppendLine("## Results at Intellectual 5 and 100% study efficiency");
            markdown.AppendLine();
            markdown.AppendLine("Here the multiplier equals the bench factor. The altar column is a steel altar.");
            foreach (IGrouping<string, ThingDef> mod in mods)
            {
                markdown.AppendLine();
                markdown.AppendLine($"### {mod.Key}");
                markdown.AppendLine();
                markdown.AppendLine("| Entity | Spot: Study / Bioferrite | Altar: Study / Bioferrite | Table: Study / Bioferrite |");
                markdown.AppendLine("| :--- | ---: | ---: | ---: |");
                foreach (ThingDef entity in mod)
                    markdown.AppendLine($"| {entity.LabelCap} | {ResultCell(entity, spotFactor)} | {ResultCell(entity, altarFactor)} | {ResultCell(entity, tableFactor)} |");
            }

            return markdown.ToString();
        }

        private static void AppendFormulas(StringBuilder markdown)
        {
            string[] lines =
            {
                "## 2. Skill bonus",
                "",
                "    skill bonus = (Intellectual level - 5) / 25",
                "",
                "| Intellectual | 0 | 5 | 10 | 15 | 20 | 30 |",
                "| :--- | ---: | ---: | ---: | ---: | ---: | ---: |",
                "| Skill bonus | -0.2 | 0 | +0.2 | +0.4 | +0.6 | +1 |",
                "",
                "Levels above 30 count as 30.",
                "",
                "## 3. Multiplier for study and bioferrite",
                "",
                "    multiplier = (study efficiency + skill bonus) x bench factor",
                "",
                "Study efficiency is the pawn's own stat (100% = 1). If the part in brackets falls below 0, it counts as 0.",
                "",
                "## 4. Anomaly study",
                "",
                "    study = entity's total anomaly study / 4 x multiplier",
                "",
                "The study goes to the entity's study type (basic or advanced). An entity with no study type gives none.",
                "",
                "## 5. Bioferrite",
                "",
                "    bioferrite = body size x bioferrite density x multiplier",
                "",
                "The result is rounded to the nearest whole number. An exact half goes to the even number (10.5 gives 10, 11.5 gives 12).",
                "",
                "`body size x bioferrite density` is also what the entity gives a bioferrite extractor per day.",
                "",
                "## 6. Meat",
                "",
                "    meat = the corpse's meat amount x study efficiency x bench factor",
                "",
                "Intellectual does not change meat. The fraction left over is the chance of one more.",
                "",
                "The meat amount is the game's own butchering value. It starts at 140 x body size and drops for missing body parts, malnutrition, harder difficulties and unhealed wounds (x 0.66). The game also raises amounts below 40.",
                ""
            };
            foreach (string line in lines)
                markdown.AppendLine(line);
        }

        private static void AppendWorkedExample(StringBuilder markdown, float tableFactor)
        {
            ThingDef? chimera = DefDatabase<ThingDef>.GetNamedSilentFail("Chimera");
            if (chimera == null)
                return;

            float bodySize = chimera.race?.baseBodySize ?? 1f;
            float density = chimera.GetCompProperties<CompProperties_ProducesBioferrite>()?.bioferriteDensity ?? 1f;
            float totalStudy = EntityDissectionCalculations.TotalStudyAmount(chimera.defName);
            float multiplier = 1.2f * tableFactor;
            string studyType = EntityKnowledgeCategory(chimera)?.label ?? "none";

            markdown.AppendLine("## Worked example");
            markdown.AppendLine();
            markdown.AppendLine("A pawn with 100% study efficiency and Intellectual 10 dissects a chimera on the table.");
            markdown.AppendLine();
            markdown.AppendLine("    skill bonus = (10 - 5) / 25          = 0.2");
            markdown.AppendLine($"    multiplier  = (1 + 0.2) x {MarkdownNumber(tableFactor)}        = {MarkdownNumber(multiplier)}");
            markdown.AppendLine($"    study       = {MarkdownNumber(totalStudy)} / 4 x {MarkdownNumber(multiplier)}            = {MarkdownNumber(totalStudy / 4f * multiplier)} {studyType}");
            markdown.AppendLine($"    bioferrite  = {MarkdownNumber(bodySize)} x {MarkdownNumber(density)} x {MarkdownNumber(multiplier)} = {MarkdownNumber(bodySize * density * multiplier)}      = {EntityDissectionCalculations.BioferriteCount(chimera.defName, multiplier)}");
            markdown.AppendLine();
        }

        private static int StudyRank(KnowledgeCategoryDef? category)
        {
            return category?.defName switch
            {
                "Basic" => 0,
                "Advanced" => 1,
                null => 3,
                _ => 2
            };
        }

        private static string ResultCell(ThingDef entity, float factor)
        {
            float study = EntityKnowledgeCategory(entity) == null
                ? 0f
                : EntityDissectionCalculations.StudyAmount(entity.defName) * factor;
            return $"{MarkdownNumber(study)} / {EntityDissectionCalculations.BioferriteCount(entity.defName, factor)}";
        }

        private static string MarkdownNumber(float value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }
       
        private static List<ThingDef> EntityDefs()
        {
            ThingCategoryDef category = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("CorpsesEntity");
            if (category == null)
                return new List<ThingDef>();

            return DefDatabase<ThingDef>.AllDefs
                .Where(def => def.category == ThingCategory.Pawn && def.race?.FleshType?.corpseCategory == category && def.race.hasCorpse)
                .ToList();
        }

        private static bool IsDissectionBench(Thing thing)
        {
            // A packed up bench goes with the minified thing around it.
            if (thing.ParentHolder is MinifiedThing)
                return false;

            // Blueprints and frames name the bench in entityDefToBuild.
            string defName = thing.def.entityDefToBuild?.defName ?? thing.GetInnerIfMinified().def.defName;
            return defName == "OMW_EntityDissectionSpot"
                || defName == "OMW_EntityDissectionAltar"
                || defName == "OMW_EntityDissectionTable";
        }

        private static KnowledgeCategoryDef? EntityKnowledgeCategory(ThingDef entity)
        {
            CompProperties_Studiable comp = entity.GetCompProperties<CompProperties_Studiable>();
            object? configuredCategory = comp == null
                ? null
                : typeof(CompProperties_Studiable).GetField("knowledgeCategory", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(comp);
            return configuredCategory as KnowledgeCategoryDef ?? entity.race?.knowledgeCategory;
        }


        private static void PrepareForRemoval()
        {
            // The settings window also opens from the main menu, where there are no maps.
            if (Current.Game == null)
                return;

            foreach (Map map in Find.Maps.ToList())
            {
                List<Thing> things = new List<Thing>();
                ThingOwnerUtility.GetAllThingsRecursively(map, ThingRequest.ForGroup(ThingRequestGroup.Everything), things);
                foreach (Thing thing in things.Where(IsDissectionBench).ToList())
                {
                    foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned.ToList())
                    {
                        Pawn_JobTracker? jobs = pawn.jobs;
                        Job? job = jobs?.curJob;
                        if (jobs != null && job?.def == JobDefOf.DoBill && job.GetTarget(TargetIndex.A).Thing == thing)
                        {
                            jobs.ClearQueuedJobs();
                            jobs.EndCurrentJob(JobCondition.InterruptForced, startNewJob: false);
                        }
                    }
                    if (!thing.Destroyed)
                        thing.Destroy(DestroyMode.Vanish);
                }
            }
            Messages.Message("OMW_PrepareRemovalDone".Translate(), MessageTypeDefOf.PositiveEvent);
        }
    }
}
