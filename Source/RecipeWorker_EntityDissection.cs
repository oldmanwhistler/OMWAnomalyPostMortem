using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OMWAnomalyPostMortem
{
    public class RecipeWorker_EntityDissection : RecipeWorker
    {
        public override void ConsumeIngredient(Thing ingredient, RecipeDef recipe, Map map)
        {
            // The bill driver calls Notify_IterationCompleted after all ingredients are consumed.
            // Keep the corpse intact until then so we can read its study data and destroy it once.
        }

        public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
        {
            int intellectualLevel = billDoer.skills?.GetSkill(SkillDefOf.Intellectual).Level ?? 0;
            Thing? workbench = billDoer.jobs?.curDriver?.job?.GetTarget(TargetIndex.A).Thing;
            ThingDef? workbenchStuff = workbench?.Stuff;
            
            int workbenchBonus = EntityDissectionCalculations.SkillBonusFromWorkbench(workbenchStuff);
            intellectualLevel += workbenchBonus;
            float skillFactor = EntityDissectionCalculations.SkillFactor(intellectualLevel);
            

            foreach (Thing ingredient in GenList.ListFullCopy<Thing>(ingredients))
            {
                if (ingredient is Corpse corpse && corpse.InnerPawn != null)
                {
                    Pawn entity = corpse.InnerPawn;
                    CompStudiable studiable = entity.TryGetComp<CompStudiable>();
                    float studyAmount = 0f;
                    string studyType = "None";
                    if (studiable != null && studiable.KnowledgeCategory != null)
                    {
                        studyAmount = EntityDissectionCalculations.StudyAmount(entity.def.defName, skillFactor);
                        studyType = studiable.KnowledgeCategory.LabelCap;
                        Find.StudyManager.StudyAnomaly(billDoer, billDoer, studyAmount, studiable.KnowledgeCategory);
                    }

                    int twistedMeatCount = EntityDissectionCalculations.TwistedMeatCount(entity.def.defName, skillFactor);
                    int bioferriteCount = EntityDissectionCalculations.BioferriteCount(entity.def.defName, skillFactor);
                    SpawnOutput(ThingDefOf.Meat_Twisted, twistedMeatCount, billDoer);
                    SpawnOutput(ThingDefOf.Bioferrite, bioferriteCount, billDoer);

                    if (OMWAnomalyPostMortemMod.Instance?.Settings.debugLogging == true)
                    {
                        Log.Message("OMW_DissectDebugLog".Translate(
                            intellectualLevel,
                            entity.def.LabelCap,
                            studyType,
                            studyAmount.ToString("0.##"),
                            twistedMeatCount,
                            bioferriteCount));
                    }
                }

                if (!ingredient.Destroyed)
                    ingredient.Destroy(DestroyMode.Vanish);
            }

            base.Notify_IterationCompleted(billDoer, ingredients);
        }

        private static void SpawnOutput(ThingDef def, int count, Pawn billDoer)
        {
            if (count <= 0 || billDoer.Map == null)
                return;

            Thing product = ThingMaker.MakeThing(def);
            product.stackCount = count;
            if (!GenPlace.TryPlaceThing(product, billDoer.Position, billDoer.Map, ThingPlaceMode.Near))
                product.Destroy(DestroyMode.Vanish);
        }
    }
}
