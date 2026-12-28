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

            Rect logging = new Rect(inRect.x, inRect.y + 8f, inRect.width - 2f, 104f);
            DrawBlock(logging, BlockOutline, "OMW_DebugLoggingLabel".Translate(), "OMW_DebugLoggingDescription".Translate());
            Rect checkbox = new Rect(logging.xMax - 40f, logging.y + 40f, 24f, 24f);
            Widgets.DrawBoxSolidWithOutline(checkbox, CheckboxFill, CheckboxOutline);
            Widgets.Checkbox(checkbox.x + 2f, checkbox.y + 2f, ref debugLogging, 20f);

            Rect analysis = new Rect(logging.x, logging.yMax + 12f, logging.width, logging.height);
            DrawBlock(analysis, BlockOutline, "OMW_AnalysisHeading".Translate(), "OMW_ExportAnalysisDescription".Translate());
            if (Widgets.ButtonText(BlockButton(analysis), "OMW_ExportAnalysisButton".Translate()))
                ExportAnalysisToMarkdown();

            Rect removal = new Rect(logging.x, analysis.yMax + 12f, logging.width, logging.height);
            DrawBlock(removal, DangerOutline, "OMW_RemovalHeading".Translate(), "OMW_RemovalDescription".Translate());
            if (DangerButton(BlockButton(removal), "OMW_PrepareRemovalButton".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "OMW_PrepareRemovalConfirm".Translate(),
                    PrepareForRemoval,
                    destructive: true,
                    title: "OMW_PrepareRemovalButton".Translate()));
            }

            if (oldLogging != debugLogging)
                Mod.WriteSettings();
        }

        private static void DrawBlock(Rect rect, Color outline, string heading, string description)
        {
            Widgets.DrawBoxSolidWithOutline(rect, BlockFill, outline);
            Widgets.Label(new Rect(rect.x + 16f, rect.y + 10f, 520f, 28f), $"<size=17><b>{heading}</b></size>");
            GUI.color = DescriptionColor;
            Widgets.Label(new Rect(rect.x + 16f, rect.y + 44f, 520f, rect.height - 48f), description);
            GUI.color = Color.white;
        }

        private static Rect BlockButton(Rect block)
        {
            return new Rect(block.xMax - 276f, block.y + 33f, 260f, 38f);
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

            StringBuilder markdown = new StringBuilder();
            markdown.AppendLine("# Entity Dissection");
            markdown.AppendLine();
            markdown.AppendLine("This table shows the calculated values for each entity that can be dissected.");
            AppendBenchEfficiencies(markdown);
            markdown.AppendLine();            
            markdown.AppendLine($"- Body size is taken from the entity's race baseBodySize.");
            markdown.AppendLine($"- Bioferrite density is taken from the entity's CompProperties");
            markdown.AppendLine(
                $"- Bioferrite per day is calculated as body size * bioferrite density (matches Bioferrite extractor).");
            markdown.AppendLine($"- Total anomaly study is taken from the entity's CompProperties.");
            markdown.AppendLine($"- Study per day is the amount of dark knowledge gained per day of holding -- which is just total anomaly study / 5.");
            foreach (ThingDef entity in entities)
            {
                float bodySize = entity.race?.baseBodySize ?? 1f;
                CompProperties_ProducesBioferrite? bioferriteComp = entity.GetCompProperties<CompProperties_ProducesBioferrite>();
                float bioferriteDensity = bioferriteComp?.bioferriteDensity ?? 1f;
                float totalStudy = EntityDissectionCalculations.TotalStudyAmount(entity.defName);
                KnowledgeCategoryDef? studyCategory = EntityKnowledgeCategory(entity);

                markdown.AppendLine();
                markdown.AppendLine($"## {entity.LabelCap}");
                markdown.AppendLine();
                markdown.AppendLine($"- Body size: {MarkdownNumber(bodySize)}");
                markdown.AppendLine($"- Bioferrite density: {MarkdownNumber(bioferriteDensity)}");
                markdown.AppendLine($"- Bioferrite per day: {MarkdownNumber(bioferriteDensity * bodySize)}");
                markdown.AppendLine($"- Study type: {studyCategory?.LabelCap.ToString() ?? "-"}");
                markdown.AppendLine($"- Total anomaly study: {MarkdownNumber(totalStudy)}");
                markdown.AppendLine();
                markdown.AppendLine("| Efficiency | Dark Study | Bioferrite |");
                markdown.AppendLine("| ---: | ---: | ---: |");

                for (float efficiencyFactor = 0.2f; efficiencyFactor <= 2.0f; efficiencyFactor += 0.2f)
                {
                    float study = EntityDissectionCalculations.StudyAmount(entity.defName);
                    int bioferrite = EntityDissectionCalculations.BioferriteCount(entity.defName, efficiencyFactor);
                    markdown.AppendLine($"{MarkdownNumber(efficiencyFactor)} | {MarkdownNumber(study)} | {bioferrite} |");
                }
            }

            string path = Path.Combine(GenFilePaths.SaveDataFolderPath, "EntityDissection.md");
            try
            {
                File.WriteAllText(path, markdown.ToString(), new UTF8Encoding(false));
                Messages.Message("OMW_ExportAnalysisComplete".Translate(path), MessageTypeDefOf.PositiveEvent, historical: false);
            }
            catch (System.Exception ex)
            {
                Log.Error($"[OMW Anomaly: Post Mortem] Failed to export entity analysis Markdown to '{path}': {ex}");
                Messages.Message("OMW_ExportAnalysisFailed".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            }
        }

        private static void AppendBenchEfficiencies(StringBuilder markdown)
        {
            StatDef stat = DefDatabase<StatDef>.GetNamed("OMW_DissectionEfficiency");
            foreach (ThingDef bench in DefDatabase<RecipeDef>.GetNamed("OMW_DissectEntityCorpse").AllRecipeUsers)
            {
                if (!bench.MadeFromStuff)
                {
                    markdown.AppendLine($"- {bench.LabelCap} has an efficiency factor of {MarkdownNumber(bench.GetStatValueAbstract(stat))}.");
                    continue;
                }

                markdown.AppendLine($"- {bench.LabelCap} has an efficiency factor set by its material:");
                foreach (ThingDef stuff in GenStuff.AllowedStuffsFor(bench).OrderByDescending(stuff => bench.GetStatValueAbstract(stat, stuff)))
                    markdown.AppendLine($"  - {stuff.LabelCap}: {MarkdownNumber(bench.GetStatValueAbstract(stat, stuff))}");
            }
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
                .Where(def => def.category == ThingCategory.Pawn && def.race?.FleshType?.corpseCategory == category)
                .OrderBy(def => def.LabelCap.ToString())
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
