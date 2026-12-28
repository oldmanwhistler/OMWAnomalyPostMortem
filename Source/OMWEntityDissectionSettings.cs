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
        private int selectedTab;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref debugLogging, "debugLogging", false);
        }

        public void DoWindowContents(Rect inRect, OMWEntityDissectionMod mod)
        {
            Rect tabRow = new Rect(inRect.x, inRect.y, inRect.width, 34f);
            float tabWidth = (tabRow.width - 8f) / 2f;
            if (Widgets.ButtonText(new Rect(tabRow.x, tabRow.y, tabWidth, tabRow.height), "OMW_ControlsTab".Translate(), selectedTab == 0))
                selectedTab = 0;  
            Rect content = new Rect(inRect.x, tabRow.yMax + 12f, inRect.width, inRect.height - tabRow.height - 12f);
            if (selectedTab == 0)
                DrawControls(content);
        }

        private void DrawControls(Rect rect)
        {
            bool oldLogging = debugLogging;
            Widgets.CheckboxLabeled(new Rect(rect.x, rect.y, rect.width, 30f), "OMW_DebugLoggingLabel".Translate(), ref debugLogging);
            TooltipHandler.TipRegion(new Rect(rect.x, rect.y, rect.width, 30f), "OMW_DebugLoggingDescription".Translate());

            Rect buttonRect = new Rect(rect.x, rect.y + 48f, Mathf.Min(300f, rect.width), 36f);
            if (Widgets.ButtonText(buttonRect, "OMW_PrepareRemovalButton".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "OMW_PrepareRemovalConfirm".Translate(),
                    PrepareForRemoval,
                    destructive: true,
                    title: "OMW_PrepareRemovalButton".Translate()));
            }

            Rect exportButtonRect = new Rect(rect.x, buttonRect.yMax + 12f, Mathf.Min(300f, rect.width), 36f);
            if (Widgets.ButtonText(exportButtonRect, "OMW_ExportAnalysisButton".Translate()))
                ExportAnalysisToMarkdown();

            if (oldLogging != debugLogging)
                Mod.WriteSettings();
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
            markdown.AppendLine("This table shows the calculated values for each entity that can be dissected at the Entity Dissection Spot / Circle / Table.");
            markdown.AppendLine("- Entity Dissection Spot has an efficiency factor of 0.7.");
            markdown.AppendLine("- Entity Dissection Circle has an efficiency factor of 1.0.");
            markdown.AppendLine("- Entity Dissection Table has an efficiency factor of 1.3.");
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
            ThingDef circleDef = DefDatabase<ThingDef>.GetNamedSilentFail("OMW_EntityDissectionAltar");
            if (circleDef == null)
                return;

            foreach (Map map in Find.Maps.ToList())
            {
                List<Thing> circles = new List<Thing>(map.listerThings.ThingsOfDef(circleDef));
                foreach (Thing circle in circles)
                {
                    foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned.ToList())
                    {
                        Pawn_JobTracker? jobs = pawn.jobs;
                        Job? job = jobs?.curJob;
                        if (jobs != null && job?.def == JobDefOf.DoBill && job.GetTarget(TargetIndex.B).Thing == circle)
                        {
                            jobs.ClearQueuedJobs();
                            jobs.EndCurrentJob(JobCondition.InterruptForced, startNewJob: false);
                        }
                    }
                    circle.Destroy(DestroyMode.Vanish);
                }
            }
            Messages.Message("OMW_PrepareRemovalDone".Translate(), MessageTypeDefOf.PositiveEvent);
        }
    }
}
