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
            Job? currentJob = billDoer.jobs?.curDriver?.job;
            StatDef? efficiencyStat = currentJob?.RecipeDef?.efficiencyStat;
            float efficiencyFactor = efficiencyStat == null ? 1f : billDoer.GetStatValue(efficiencyStat);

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
                        studyAmount = EntityDissectionCalculations.StudyAmount(entity.def.defName) * efficiencyFactor;
                        studyType = studiable.KnowledgeCategory.LabelCap;
                        Find.StudyManager.StudyAnomaly(billDoer, billDoer, studyAmount, studiable.KnowledgeCategory);
                    }

                    int bioferriteCount = EntityDissectionCalculations.BioferriteCount(
                        entity.def.defName,
                        efficiencyFactor: efficiencyFactor);
                    SpawnOutput(ThingDefOf.Bioferrite, bioferriteCount, billDoer);

                    if (OMWAnomalyPostMortemMod.Instance?.Settings.debugLogging == true)
                    {
                        Log.Message("OMW_DissectDebugLog".Translate(
                            entity.def.LabelCap,
                            efficiencyFactor.ToString("0.##"),                            
                            studyType,
                            studyAmount.ToString("0.##"),                            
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
