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

namespace OMWAnomalyPostMortem
{
    public class OMWAutopsySettings : ModSettings
    {
        public bool debugLogging;
        public string selectedEntityDef = "";
        private int selectedTab;
        private Vector2 analysisScrollPosition;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref debugLogging, "debugLogging", false);
            Scribe_Values.Look(ref selectedEntityDef, "selectedEntityDef", "");
        }

        public void DoWindowContents(Rect inRect, OMWAnomalyPostMortemMod mod)
        {
            Rect tabRow = new Rect(inRect.x, inRect.y, inRect.width, 34f);
            float tabWidth = (tabRow.width - 8f) / 2f;
            if (Widgets.ButtonText(new Rect(tabRow.x, tabRow.y, tabWidth, tabRow.height), "OMW_ControlsTab".Translate(), selectedTab == 0))
                selectedTab = 0;
            if (Widgets.ButtonText(new Rect(tabRow.x + tabWidth + 8f, tabRow.y, tabWidth, tabRow.height), "OMW_AnalysisTab".Translate(), selectedTab == 1))
                selectedTab = 1;

            Rect content = new Rect(inRect.x, tabRow.yMax + 12f, inRect.width, inRect.height - tabRow.height - 12f);
            if (selectedTab == 0)
                DrawControls(content);
            else
                DrawAnalysis(content);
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
            foreach (ThingDef entity in entities)
            {
                float bodySize = entity.race?.baseBodySize ?? 1f;
                CompProperties_ProducesBioferrite? bioferriteComp = entity.GetCompProperties<CompProperties_ProducesBioferrite>();
                float bioferriteDensity = bioferriteComp?.bioferriteDensity ?? 1f;
                float totalStudy = EntityDissectionCalculations.TotalStudyAmount(entity.defName);
                KnowledgeCategoryDef? studyCategory = EntityKnowledgeCategory(entity);
                float studyPerDay = StudyPerDay(entity, totalStudy);

                markdown.AppendLine();
                markdown.AppendLine($"## {entity.LabelCap}");
                markdown.AppendLine();
                markdown.AppendLine($"- Body size: {MarkdownNumber(bodySize)}");
                markdown.AppendLine($"- Bioferrite density: {MarkdownNumber(bioferriteDensity)}");
                markdown.AppendLine($"- Bioferrite per day: {MarkdownNumber(bioferriteDensity * bodySize)}");
                markdown.AppendLine($"- Study type: {studyCategory?.LabelCap.ToString() ?? "-"}");
                markdown.AppendLine($"- Total anomaly study: {MarkdownNumber(totalStudy)}");
                markdown.AppendLine($"- Study per day: {MarkdownNumber(studyPerDay)}");
                markdown.AppendLine();
                markdown.AppendLine("| Skill | Converted | Dark Study | Bioferrite | Twisted meat | Butchering |");
                markdown.AppendLine("| ---: | ---: | ---: | ---: | ---: | ---: |");

                for (int skill = 0; skill <= 25; skill++)
                {
                    float skillFactor = EntityDissectionCalculations.SkillFactor(skill);
                    float study = EntityDissectionCalculations.StudyAmount(entity.defName, skillFactor);
                    int bioferrite = EntityDissectionCalculations.BioferriteCount(entity.defName, skillFactor);
                    int twistedMeat = EntityDissectionCalculations.TwistedMeatCount(entity.defName, skillFactor);
                    float butcherMeat = ButcheredTwistedMeat(entity, skill);
                    markdown.AppendLine($"| {skill} | {MarkdownNumber(skillFactor)} | {MarkdownNumber(study)} | {bioferrite} | {twistedMeat} | {MarkdownNumber(butcherMeat)} |");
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

        private void DrawAnalysis(Rect rect)
        {
            List<ThingDef> entities = EntityDefs();
            if (entities.Count == 0)
            {
                Widgets.Label(rect, "OMW_NoEntityDefs".Translate());
                return;
            }

            ThingDef selected = entities.FirstOrDefault(def => def.defName == selectedEntityDef) ?? entities[0];
            selectedEntityDef = selected.defName;
            Widgets.Label(new Rect(rect.x, rect.y, 90f, 30f), "OMW_EntityLabel".Translate());
            Rect dropdownRect = new Rect(rect.x + 96f, rect.y, Mathf.Min(360f, rect.width - 96f), 30f);
            Widgets.Dropdown<string, string>(
                dropdownRect,
                selected.defName,
                defName => defName,
                _ => EntityMenu(entities),
                selected.LabelCap.ToString());

            float bodySize = selected.race?.baseBodySize ?? 1f;
            CompProperties_ProducesBioferrite? bioferriteComp = selected.GetCompProperties<CompProperties_ProducesBioferrite>();
            float bioferriteDensity = bioferriteComp?.bioferriteDensity ?? 1f;
            float totalStudy = EntityDissectionCalculations.TotalStudyAmount(selected.defName);
            KnowledgeCategoryDef? studyCategory = EntityKnowledgeCategory(selected);
            string studyType = studyCategory?.LabelCap.ToString() ?? "-";
            float studyPerDay = StudyPerDay(selected, totalStudy);
            float infoY = rect.y + 42f;
            Widgets.Label(new Rect(rect.x, infoY, rect.width, 22f), "OMW_AnalysisEntityFacts".Translate(
                bodySize.ToString("0.##"), bioferriteDensity.ToString("0.##"), studyType, totalStudy.ToString("0.##"), studyPerDay.ToString("0.##")));
            infoY += 24f;

            Rect tableRect = new Rect(rect.x, infoY + 32f, rect.width, rect.yMax - infoY - 32f);
            float rowHeight = 20f;
            // 21f
            Rect viewRect = new Rect(0f, 0f, tableRect.width - 16f, 40f + rowHeight * 60f);
            Widgets.BeginScrollView(tableRect, ref analysisScrollPosition, viewRect);
            float[] widths = ColumnWidths(viewRect.width);
            float y = 0f;
            DrawTableRow(new Rect(0f, y, viewRect.width, 40f), widths, new[]
            {
                "OMW_SkillLevelColumn".Translate().ToString(),
                "OMW_SkillFactorColumn".Translate().ToString(),
                "OMW_StudyAmountColumn".Translate().ToString(),
                "OMW_BioferriteColumn".Translate().ToString(),
                "OMW_TwistedMeatColumn".Translate().ToString(),
                "OMW_ButcherMeatColumn".Translate().ToString()
            }, header: true);
            y += 40f;

            for (int skill = -20; skill <= 40; skill++)
            {
                float skillFactor = EntityDissectionCalculations.SkillFactor(skill);
                float study = EntityDissectionCalculations.StudyAmount(selected.defName, skillFactor);
                int twistedMeat = EntityDissectionCalculations.TwistedMeatCount(selected.defName, skillFactor);
                float butcherMeat = ButcheredTwistedMeat(selected, skill);
                int bioferrite = EntityDissectionCalculations.BioferriteCount(selected.defName, skillFactor);
                string[] values =
                {
                    skill.ToString(),
                    skillFactor.ToString("0.##"),
                    study.ToString("0.##"),
                    bioferrite.ToString("0"),
                    twistedMeat.ToString("0"),
                    butcherMeat.ToString("0"),
                };
                DrawTableRow(new Rect(0f, y, viewRect.width, rowHeight), widths, values, header: false);
                y += rowHeight;
            }

            Widgets.EndScrollView();
        }

        private static List<Widgets.DropdownMenuElement<string>> EntityMenu(List<ThingDef> entities)
        {
            List<Widgets.DropdownMenuElement<string>> elements = new List<Widgets.DropdownMenuElement<string>>();
            foreach (ThingDef def in entities)
            {
                string defName = def.defName;
                elements.Add(new Widgets.DropdownMenuElement<string>
                {
                    payload = defName,
                    option = new FloatMenuOption(def.LabelCap, () =>
                    {
                        if (OMWAnomalyPostMortemMod.Instance?.GetSettings<OMWAutopsySettings>() is OMWAutopsySettings settings)
                            settings.selectedEntityDef = defName;
                    })
                });
            }
            return elements;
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

        private static float StudyPerDay(ThingDef entity, float totalStudy)
        {
            CompProperties_Studiable comp = entity.GetCompProperties<CompProperties_Studiable>();
            if (comp == null || comp.frequencyTicks <= 0)
                return 0f;
            return (totalStudy / 5f) * 60000f / comp.frequencyTicks;
        }

        private static float HarbingerDigestDays(ThingDef entity)
        {
            BodyDef? body = entity.race?.body;
            if (body == null)
                return 0f;

            int bodyPartsConsumed = 1; // the core is consumed after the outer parts
            foreach (BodyPartRecord part in body.AllParts)
            {
                if (part.depth == BodyPartDepth.Outside && !part.def.conceptual && part != body.corePart)
                    bodyPartsConsumed++;
            }
            return bodyPartsConsumed * 5000f / 60000f;
        }

        private static float ButcheredTwistedMeat(ThingDef entity, int cookingSkill)
        {
            float meatAmount = entity.GetStatValueAbstract(StatDefOf.MeatAmount);
            float efficiency = Mathf.Min(1.5f, 0.75f + 0.025f * Mathf.Clamp(cookingSkill, 0, 20));
            return Mathf.RoundToInt(meatAmount * efficiency);
        }

        private static float[] ColumnWidths(float totalWidth)
        {
            return new[] { 0.13f, 0.19f, 0.17f, 0.31f, 0.20f }
                .Select(fraction => totalWidth * fraction)
                .ToArray();
        }

        private static void DrawTableRow(Rect rect, float[] widths, string[] values, bool header)
        {
            TextAnchor oldAnchor = Text.Anchor;
            GameFont oldFont = Text.Font;
            Text.Anchor = TextAnchor.MiddleCenter;
            Text.Font = GameFont.Tiny;
            float x = rect.x;
            for (int i = 0; i < widths.Length; i++)
            {
                Rect cell = new Rect(x + 2f, rect.y + 1f, widths[i] - 4f, rect.height - 2f);
                if (header)
                    Widgets.DrawMenuSection(cell);
                Widgets.Label(cell, values[i]);
                x += widths[i];
            }
            Text.Anchor = oldAnchor;
            Text.Font = oldFont;
        }

        private static void PrepareForRemoval()
        {
            ThingDef circleDef = DefDatabase<ThingDef>.GetNamedSilentFail("OMW_EntityDissectionCircle");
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
